"""Restrict test targets to an HTTPS origin or the explicit Jenkins loopback stub.
This is not an Azure identity/assignment check; use Test-QATarget.ps1 separately.
"""
from urllib.parse import urlsplit
from urllib.request import HTTPRedirectHandler, build_opener


def origin(url, stub=False):
    if not isinstance(url, str) or any(c.isspace() for c in url) or '\\' in url:
        raise ValueError('Invalid test origin')
    u = urlsplit(url)
    if u.username is not None or u.password is not None or u.path not in ('', '/') or u.query or u.fragment or not u.hostname:
        raise ValueError('Use a base origin without credentials, path, query or fragment')
    if stub:
        if u.scheme != 'http' or u.hostname != '127.0.0.1' or u.port != 5180:
            raise ValueError('Stub must be http://127.0.0.1:5180')
    elif u.scheme != 'https' or u.port not in (None, 443):
        raise ValueError('Use assigned HTTPS QA origin')
    return url.rstrip('/')


class NoRedirect(HTTPRedirectHandler):
    def redirect_request(self, req, fp, code, msg, headers, newurl):
        return None


def open_direct(url, timeout):
    return build_opener(NoRedirect()).open(url, timeout=timeout)
