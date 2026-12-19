import unittest
from order_contract import valid_orders
from wait_readiness import wait

GOOD=[{"id":101,"status":"Ready"},{"id":102,"status":"Pending"}]
class ContractTests(unittest.TestCase):
    def test_correct(self): self.assertTrue(valid_orders(GOOD))
    def test_reversed(self): self.assertTrue(valid_orders(GOOD[::-1]))
    def test_wrong_status(self): self.assertFalse(valid_orders([dict(GOOD[0],status="Pending"),GOOD[1]]))
    def test_duplicate(self): self.assertFalse(valid_orders([GOOD[0],GOOD[0]]))
    def test_missing(self): self.assertFalse(valid_orders(GOOD[:1]))
    def test_extra(self): self.assertFalse(valid_orders(GOOD+[GOOD[0]]))
    def test_float_id(self): self.assertFalse(valid_orders([dict(GOOD[0],id=101.0),GOOD[1]]))
    def test_string_id(self): self.assertFalse(valid_orders([dict(GOOD[0],id="101"),GOOD[1]]))
    def test_missing_field(self): self.assertFalse(valid_orders([{"id":101},GOOD[1]]))
    def test_bad_shape(self): self.assertFalse(valid_orders({"orders":GOOD}))
    def test_null_row(self): self.assertFalse(valid_orders([None,GOOD[1]]))
    def test_ready(self):
        payloads={"/health":{"status":"ok","release":"v3"},"/api/orders":GOOD,"/api/document":{"document":"orderdesk-document-ok"},"/api/config":{"configured":True}}
        self.assertTrue(wait(payloads.__getitem__,"config",attempts=1,emit=lambda s:None))
    def test_not_ready(self):
        payloads={"/health":{"status":"ok","release":"v3"},"/api/orders":[dict(GOOD[0],id=101.0),GOOD[1]],"/api/document":{"document":"orderdesk-document-ok"}}
        self.assertFalse(wait(payloads.__getitem__,"data",attempts=1,emit=lambda s:None))
if __name__=="__main__": unittest.main(verbosity=2)
