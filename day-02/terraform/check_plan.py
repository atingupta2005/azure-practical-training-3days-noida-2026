"""Validate a fresh lab plan from stdin; never print plan values or secrets."""
import argparse, json, sys

def check(plan, rg, app, region, subscription):
    # Guard 1: Verify the plan targets the learner's assigned Azure subscription only.
    actual = plan.get("variables", {}).get("subscription_id", {}).get("value")
    if not isinstance(actual, str) or actual.lower() != subscription.lower():
        raise ValueError("Saved plan subscription mismatch")

    # Guard 2: Reject errored, incomplete, or non-applyable Terraform plans.
    if plan.get('errored') or plan.get('complete') is False or plan.get('applyable') is False:
        raise ValueError('Plan is incomplete or not applyable')

    # Guard 3: Expect exactly 2 fresh resources (Service Plan + Linux Web App) and zero updates/deletes.
    expected = {'module.qa.azurerm_service_plan.qa': app+'-plan', 'module.qa.azurerm_linux_web_app.qa': app}
    seen = set()
    for resource in plan.get('resource_changes', []):
        if resource.get('mode') == 'data' and resource['change']['actions'] in (['read'], ['no-op']):
            continue
        address = resource['address']; change = resource['change']
        if address not in expected or address in seen or change['actions'] != ['create']:
            raise ValueError('Unexpected resource or operation; trainer review required')

        after = change.get('after') or {}
        # Guard 4: Confirm exact assigned Resource Group, resource name, region, and training-qa tag.
        if after.get('resource_group_name', '').lower() != rg.lower() or after.get('name') != expected[address]:
            raise ValueError('Resource name or group mismatch')
        if after.get('location', '').replace(' ', '').lower() != region.replace(' ', '').lower():
            raise ValueError('Unexpected region')
        if (after.get('tags') or {}).get('environment') != 'training-qa':
            raise ValueError('Missing training tag')

        # Guard 5: Enforce B1 Linux App Service Plan and HTTPS-Only + SystemAssigned identity on the Web App.
        if address.endswith('service_plan.qa'):
            if after.get('sku_name') != 'B1' or after.get('os_type') != 'Linux':
                raise ValueError('Unexpected plan SKU or OS')
        else:
            if after.get('https_only') is not True or not any(i.get('type') == 'SystemAssigned' for i in after.get('identity') or []):
                raise ValueError('HTTPS or identity missing')
        seen.add(address)

    if seen != set(expected):
        raise ValueError('Expected two fresh creates')

def main():
    p = argparse.ArgumentParser()
    p.add_argument('--rg', required=True)
    p.add_argument('--app', required=True)
    p.add_argument('--region', required=True)
    p.add_argument('--subscription', required=True)
    a = p.parse_args()
    try:
        check(json.load(sys.stdin), a.rg, a.app, a.region, a.subscription)
    except (ValueError, KeyError, TypeError, AttributeError):
        print('HOLD: fresh plan does not match assigned two-resource create contract', file=sys.stderr)
        return 1
    print('PASS: exact assigned plan and web app creates')
    return 0

if __name__ == '__main__':
    sys.exit(main())
