from target_policy import origin, open_direct
from order_contract import valid_orders
import argparse, json, urllib.request, sys

def require(condition, message):
    if not condition:
        raise RuntimeError(message)

def main():
    p=argparse.ArgumentParser(); p.add_argument('url'); p.add_argument('--release',default='v3'); p.add_argument('--stub',action='store_true'); p.add_argument('--force-fail',action='store_true'); a=p.parse_args()
    base = origin(a.url, stub=a.stub)
    def get(path):
        with open_direct(base+path,timeout=15) as r:
            require(r.status == 200, f'{path}: expected HTTP 200')
            return json.load(r)
    h=get('/health'); require(h.get('status')=='ok' and h.get('release')==a.release,'Health or release mismatch')
    orders=get('/api/orders'); require(valid_orders(orders),'Order data mismatch')
    if not a.stub:
        require(get('/api/config').get('configured') is True,'Configuration not resolved')
        require(get('/api/document').get('document','').strip()=='orderdesk-document-ok','Blob content mismatch')
    require(not a.force_fail,'Intentional quality gate failure')
    print('PASS health, version, orders'+('' if a.stub else ', config, document'))

if __name__=='__main__':
    try: main()
    except Exception as exc:
        print(f'FAIL: {exc if isinstance(exc, RuntimeError) else type(exc).__name__}',file=sys.stderr); sys.exit(1)
