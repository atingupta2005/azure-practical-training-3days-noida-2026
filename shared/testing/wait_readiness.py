"""Bounded read-only readiness check for M05/M06; no mutations or secret values."""
from order_contract import valid_orders
from target_policy import origin, open_direct
import argparse
import json
import sys
import time
import urllib.request
from urllib.parse import urlsplit


def check(get, phase):
    h = get('/health')
    if h.get('status') != 'ok' or h.get('release') != 'v3':
        raise ValueError('Health/version mismatch')
    rows = get('/api/orders')
    if not valid_orders(rows):
        raise ValueError('Order data mismatch')
    if get('/api/document').get('document','').strip() != 'orderdesk-document-ok':
        raise ValueError('Document mismatch')
    if phase == 'config' and get('/api/config').get('configured') is not True:
        raise ValueError('Configuration unresolved')


def wait(get, phase, attempts=8, delay=5, pause=time.sleep, emit=print):
    for i in range(1, attempts+1):
        try:
            check(get, phase)
            emit(f'PASS {phase}: readiness and expected content, attempt {i}')
            return True
        except Exception as exc:
            # No response bodies, connection strings or tokens in diagnostics.
            emit(f'Attempt {i}/{attempts} not ready ({type(exc).__name__})')
            if i < attempts:
                pause(delay)
    emit('HOLD: bounded readiness exhausted; consult trainer')
    return False


def main():
    p=argparse.ArgumentParser()
    p.add_argument('url')
    p.add_argument('--phase', choices=['data','config'], required=True)
    a=p.parse_args()
    try: base = origin(a.url)
    except ValueError: p.error('Use the exact assigned HTTPS origin')
    def get(path):
        with open_direct(base+path,timeout=8) as response:
            if response.status != 200: raise ValueError('HTTP status')
            return json.load(response)
    return 0 if wait(get,a.phase) else 1

if __name__=='__main__': sys.exit(main())
