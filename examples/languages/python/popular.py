"""Anonymous native HTTP example. --check-json validates synthetic stdin offline."""
import json
import sys
from urllib.parse import urlencode
from urllib.request import Request, build_opener, HTTPRedirectHandler

LIMIT = 4 * 1024 * 1024

class NoRedirect(HTTPRedirectHandler):
    def redirect_request(self, req, fp, code, msg, headers, newurl):
        return None

def summarize(raw):
    try:
        value = json.loads(raw)
    except (ValueError, UnicodeError):
        raise ValueError("invalid-json") from None
    if not isinstance(value, dict) or type(value.get("code")) is not int:
        raise ValueError("invalid-business-code")
    if value["code"] != 0:
        raise ValueError(f"business-error: {value['code']}")
    data = value.get("data")
    if not isinstance(data, dict) or not isinstance(data.get("list"), list):
        raise ValueError("invalid-popular-list")
    return {"count": len(data["list"])}

def main():
    if sys.argv[1:] == ["--check-json"]:
        raw = sys.stdin.buffer.read(LIMIT + 1)
    elif not sys.argv[1:]:
        url = "https://api.bilibili.com/x/web-interface/popular?" + urlencode({"pn": 1, "ps": 3})
        request = Request(url, headers={"Accept": "application/json", "User-Agent": "bili-apis-example/0.0.0", "Referer": "https://www.bilibili.com/"})
        with build_opener(NoRedirect()).open(request, timeout=15) as response:
            if response.status != 200:
                raise ValueError(f"http-error: {response.status}")
            raw = response.read(LIMIT + 1)
    else:
        raise ValueError("usage: popular.py [--check-json]")
    if len(raw) > LIMIT:
        raise ValueError("response-size-limit")
    print(json.dumps(summarize(raw)))

if __name__ == "__main__":
    try:
        main()
    except ValueError as error:
        print(str(error), file=sys.stderr)
        sys.exit(1)
    except Exception:
        print("request-failed", file=sys.stderr)
        sys.exit(1)
