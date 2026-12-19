from target_policy import origin, open_direct
from order_contract import valid_orders
import argparse, time, urllib.request, statistics, urllib.parse, json, sys

def main():
    p=argparse.ArgumentParser(); p.add_argument('url'); a=p.parse_args()
    base=origin(a.url)
    times=[]; errors=0; begin=time.monotonic()
    for i in range(20):
        start=time.monotonic()
        try:
            with open_direct(base+'/api/orders',timeout=5) as r:
                rows=json.load(r)
                if r.status!=200 or not valid_orders(rows): raise ValueError('Unexpected response')
        except Exception as exc:
            errors+=1; print(f'Request {i+1}: {type(exc).__name__}',file=sys.stderr)
        times.append((time.monotonic()-start)*1000); time.sleep(.25)
    elapsed=time.monotonic()-begin
    print(f'requests=20 errors={errors} error_pct={errors*5} mean_ms={statistics.mean(times):.1f} max_ms={max(times):.1f} observed_rps={20/elapsed:.2f}')
    return int(errors>0)
if __name__=='__main__': sys.exit(main())
