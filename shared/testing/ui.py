"""Minimal assigned QA browser test. Reject redirects instead of following them."""
from target_policy import origin
from urllib.parse import urlsplit
from order_contract import valid_orders
import argparse, sys
from pathlib import Path
from playwright.sync_api import sync_playwright, expect

def same_origin(url, allowed):
    try:
        u=urlsplit(url)
        return u.scheme==allowed.scheme and u.hostname==allowed.hostname and u.username is None and u.password is None and (u.port or 443)==(allowed.port or 443)
    except ValueError:
        return False

def run(base, executable=None):
    allowed=urlsplit(base)
    with sync_playwright() as p:
        options={'executable_path':str(executable)} if executable else {}
        browser=p.chromium.launch(**options)
        try:
            # The training page has no service workers or external assets. Block service workers so route interception applies.
            ctx=browser.new_context(service_workers='block')
            page=ctx.new_page()
            def handle(route):
                if not same_origin(route.request.url,allowed):
                    route.abort();return
                # route.continue_ alone would let the browser follow HTTP redirects. Do not follow or fulfill 3xx.
                try:
                    response=route.fetch(max_redirects=0,timeout=12000)
                    if 300 <= response.status < 400:
                        route.abort();return
                    route.fulfill(response=response)
                except Exception:
                    route.abort()
            page.route('**/*',handle)
            response=page.goto(base,wait_until='domcontentloaded',timeout=15000)
            if not response or response.status!=200 or not same_origin(page.url,allowed):raise RuntimeError('Homepage did not return 200 at the assigned origin')
            expect(page.locator('h1')).to_have_text('OrderDesk')
            with page.expect_navigation(wait_until='domcontentloaded',timeout=15000) as nav:
                page.get_by_role('link',name='View orders').click()
            result=nav.value
            if not result or result.status!=200 or not same_origin(page.url,allowed) or urlsplit(page.url).path!='/api/orders':raise RuntimeError('Orders navigation failed')
            if not valid_orders(result.json()):raise RuntimeError('Unexpected order data')
        finally:browser.close()
    print('PASS browser navigation and order data')

def main():
    parser=argparse.ArgumentParser(description=__doc__);parser.add_argument('url');parser.add_argument('--chromium-executable',type=Path,help='Optional trainer-approved installed Chromium executable; default Playwright browser')
    a=parser.parse_args()
    try:
        if a.chromium_executable and not a.chromium_executable.is_file():raise ValueError('Approved Chromium executable does not exist')
        run(origin(a.url),a.chromium_executable)
    except Exception as exc:
        # No request URLs, settings, tokens or raw browser diagnostics in classroom log.
        print('FAIL browser check: '+(str(exc) if isinstance(exc,(RuntimeError,ValueError)) else type(exc).__name__),file=sys.stderr);return 1
    return 0
if __name__=='__main__':sys.exit(main())
