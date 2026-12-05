// Native anonymous HTTP example; --check-json reads a synthetic response from stdin.
package main

import (
    "bytes"
    "encoding/json"
    "errors"
    "fmt"
    "io"
    "net/http"
    "net/url"
    "os"
    "time"
)
const limit = 4 * 1024 * 1024
func run() error {
    var reader io.Reader
    if len(os.Args) == 2 && os.Args[1] == "--check-json" {
        reader = os.Stdin
    } else if len(os.Args) == 1 {
        query := url.Values{"pn": {"1"}, "ps": {"3"}}
        request, err := http.NewRequest("GET", "https://api.bilibili.com/x/web-interface/popular?"+query.Encode(), nil)
        if err != nil { return errors.New("request-failed") }
        request.Header.Set("Accept", "application/json")
        request.Header.Set("User-Agent", "bili-apis-example/0.0.0")
        request.Header.Set("Referer", "https://www.bilibili.com/")
        client := &http.Client{Timeout: 15*time.Second, CheckRedirect: func(*http.Request, []*http.Request) error { return http.ErrUseLastResponse }}
        response, err := client.Do(request)
        if err != nil { return errors.New("request-failed") }
        defer response.Body.Close()
        if response.StatusCode != 200 { return fmt.Errorf("http-error: %d", response.StatusCode) }
        reader = response.Body
    } else { return errors.New("usage: popular [--check-json]") }
    raw, err := io.ReadAll(io.LimitReader(reader, limit+1))
    if err != nil { return errors.New("response-read-failed") }
    if len(raw)>limit { return errors.New("response-size-limit") }
    var value map[string]json.RawMessage
    decoder := json.NewDecoder(bytes.NewReader(raw))
    if err = decoder.Decode(&value); err != nil || value == nil { return errors.New("invalid-json") }
    var trailing any
    if decoder.Decode(&trailing) != io.EOF { return errors.New("invalid-json") }
    var code int
    if token, ok := value["code"]; !ok || string(token)=="null" || json.Unmarshal(token, &code)!=nil { return errors.New("invalid-business-code") }
    if code!=0 { return fmt.Errorf("business-error: %d", code) }
    var data map[string]json.RawMessage
    if json.Unmarshal(value["data"], &data)!=nil || data==nil { return errors.New("invalid-popular-list") }
    var items []json.RawMessage
    if token,ok:=data["list"]; !ok || string(token)=="null" || json.Unmarshal(token, &items)!=nil { return errors.New("invalid-popular-list") }
    return json.NewEncoder(os.Stdout).Encode(map[string]int{"count":len(items)})
}
func main(){ if err:=run();err!=nil {fmt.Fprintln(os.Stderr,err);os.Exit(1)} }
