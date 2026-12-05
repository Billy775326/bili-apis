# Java 网页接口调用示例

[多语言入口](README.md)

这些示例直接调用网页 HTTPS 接口，不操作浏览器 UI。运行位置为仓库根目录；默认匿名、不读取 Cookie、不自动重试、不跟随重定向。只打印结果数量，失败时返回非零退出码，不输出完整响应。

示例覆盖 `home.popular`：`GET https://api.bilibili.com/x/web-interface/popular`，参数 `pn=1`、`ps=3`。本例的 ps 覆盖 Node 客户端默认值 20；响应要求数字业务码 `code=0` 且 `data.list` 为数组。列表为空是有效结果，缺字段不是空列表。

[参数及返回字段](../feed.md) · [全部网页功能](../README.md) · [现有验证与缺口](../web-validation.md)。本次新增语言仅做离线检查，不表示已对这些语言重新完成线上验证。

## 环境与运行

JDK 17+、Maven 3.9+；JSON 解析依赖 Gson 2.13.2，已在示例 pom.xml 中固定。

```sh
mvn -f examples/languages/java/pom.xml package dependency:copy-dependencies
# Linux / macOS
java -cp "examples/languages/java/target/classes:examples/languages/java/target/dependency/*" Popular
# Windows PowerShell: use a semicolon in the classpath
java -cp "examples/languages/java/target/classes;examples/languages/java/target/dependency/*" Popular
```

[完整原生 HTTP 示例](../../../examples/languages/java/Popular.java)。

Java 在下载完整响应后检查 4 MiB 上限，适合本页的小响应演示，不适合未经审阅的大响应接口。其他示例在读取时限制响应大小。Java 的 request timeout 不等同于应用完整工作流的总时限。

## 其他接口与 WBI

原生文件只演示热门列表，未实现通用 SDK 或 WBI。详情可参考 [video.detail](../video.md) 的路径、bvid 参数和 data 结构；改用其他接口时必须同步调整必填参数及响应检查，不能继续假设有 data.list。

对搜索、评论和其他 WBI 别名，可从本语言调用已有 Node.js CLI。需另安装 Node.js 24.11+；调用参数用数组传递，不拼接 shell 命令，不增加 shell=true。下面是应用代码片段，不是独立程序。

```java
Process process = new ProcessBuilder("node", "bin/bili-web.mjs", "call",
    "search.videos", "keyword=bilibili", "page=1")
    .redirectOutput(ProcessBuilder.Redirect.INHERIT)
    .redirectError(ProcessBuilder.Redirect.INHERIT).start();
if (!process.waitFor(45, java.util.concurrent.TimeUnit.SECONDS)) {
    process.destroyForcibly();
    throw new IllegalStateException("Node call timed out");
}
if (process.exitValue() != 0) throw new IllegalStateException("Node call failed");
```



Java 片段直接继承输出，避免等待时填满输出管道；接入应用时自行将 JSON 流消费到受控存储，不记录真实资源或账号内容。

成功 stdout 是原始 JSON；非零退出码表示失败，stderr 是错误通道。CLI 的 call 会实际发送 GET 请求；这些 Node 调用片段本次未做线上验证。[客户端及 WBI 说明](../client.md)。

## 离线检查

可为本例增加 `--check-json` 参数，从标准输入读取合成响应，不发网络请求。统一检查器覆盖成功、空列表、非零业务码、缺失或错误类型的 code、错误列表类型、非 JSON 及超大输入；使用见[多语言入口](README.md#验证)。
