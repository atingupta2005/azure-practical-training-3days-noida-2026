"""Shared OrderDesk synthetic test-data contract. No cloud access."""
EXPECTED = {101: "Ready", 102: "Pending"}

def valid_orders(rows):
    if not isinstance(rows, list) or len(rows) != len(EXPECTED):
        return False
    if any(not isinstance(row, dict) or type(row.get("id")) is not int or not isinstance(row.get("status"), str) for row in rows):
        return False
    return {row["id"]: row["status"] for row in rows} == EXPECTED
