import unittest
from http.server import BaseHTTPRequestHandler, HTTPServer
from threading import Thread
from urllib.error import HTTPError
from target_policy import origin, open_direct

class PolicyTests(unittest.TestCase):
    def test_qa(self): self.assertEqual(origin('https://qa.example/'),'https://qa.example')
    def test_stub(self): self.assertEqual(origin('http://127.0.0.1:5180', True),'http://127.0.0.1:5180')
    def test_bad_origins(self):
        for url in ['http://qa.example','https://qa.example/orders','https://u:p@qa.example','https://qa.example?x=1','https://qa.example#x','https://qa.example:8443','https://qa.example\\evil','https://qa.example\n','https://']:
            with self.subTest(url=url), self.assertRaises(ValueError): origin(url)
    def test_bad_stub(self):
        for url in ['http://localhost:5180','http://127.0.0.1:80','https://qa.example']:
            with self.subTest(url=url), self.assertRaises(ValueError): origin(url,True)
    def test_no_redirect(self):
        hits=[]
        class Handler(BaseHTTPRequestHandler):
            def log_message(self,*args): pass
            def do_GET(self):
                hits.append(self.path)
                self.send_response(302); self.send_header('Location','/other'); self.end_headers()
        server=HTTPServer(('127.0.0.1',0),Handler)
        thread=Thread(target=server.serve_forever,daemon=True);thread.start()
        try:
            with self.assertRaises(HTTPError) as ex: open_direct(f'http://127.0.0.1:{server.server_port}/start',2)
            self.assertEqual(ex.exception.code,302);self.assertEqual(hits,['/start'])
        finally: server.shutdown();server.server_close();thread.join()
if __name__=='__main__': unittest.main()
