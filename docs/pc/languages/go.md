# Go 网页接口调用示例

[多语言入口](README.md)

这些示例直接调用网页 HTTPS 接口，不操作浏览器 UI。运行位置为仓库根目录；默认匿名、不读取 Cookie、不自动重试、不跟随重定向。只打印结果数量，失败时返回非零退出码，不输出完整响应。

示例覆盖 `home.popular`：`GET https://api.bilibili.com/x/web-interface/popular`，参数 `pn=1`、`ps=3`。本例的 ps 覆盖 Node 客户端默认值 20；响应要求数字业务码 `code=0` 且 `data.list` 为数组。列表为空是有效结果，缺字段不是空列表。

[参数及返回字段](../feed.md) · [全部网页功能](../README.md) · [现有验证与缺口](../web-validation.md)。本次新增语言仅做离线检查，不表示已对这些语言重新完成线上验证。

## 环境与运行

使用当前受支持的 Go 工具链；仅使用标准库。

```sh
go run examples/languages/go/popular.go
```

[完整原生 HTTP 示例](../../../examples/languages/go/popular.go)。

示例将响应限制在 4 MiB；网络请求设有 15 秒超时，不保证这是整个业务流程的总时限。

## 其他接口与 WBI

原生文件只演示热门列表，未实现通用 SDK 或 WBI。详情可参考 [video.detail](../video.md) 的路径、bvid 参数和 data 结构；改用其他接口时必须同步调整必填参数及响应检查，不能继续假设有 data.list。

对搜索、评论和其他 WBI 别名，可从本语言调用已有 Node.js CLI。需另安装 Node.js 24.11+；调用参数用数组传递，不拼接 shell 命令，不增加 shell=true。下面是应用代码片段，不是独立程序。

```go
ctx, cancel := context.WithTimeout(context.Background(), 45*time.Second)
defer cancel()
command := exec.CommandContext(ctx, "node", "bin/bili-web.mjs", "call",
    "search.videos", "keyword=bilibili", "page=1")
raw, err := command.Output()
if err != nil { return err }
var response map[string]json.RawMessage
if err := json.Unmarshal(raw, &response); err != nil { return err }
```

Go 片段需要 context、encoding/json、os/exec 和 time 导入，放在返回 error 的函数中。



成功 stdout 是原始 JSON；非零退出码表示失败，stderr 是错误通道。CLI 的 call 会实际发送 GET 请求；这些 Node 调用片段本次未做线上验证。[客户端及 WBI 说明](../client.md)。

## 离线检查

可为本例增加 `--check-json` 参数，从标准输入读取合成响应，不发网络请求。统一检查器覆盖成功、空列表、非零业务码、缺失或错误类型的 code、错误列表类型、非 JSON 及超大输入；使用见[多语言入口](README.md#验证)。
