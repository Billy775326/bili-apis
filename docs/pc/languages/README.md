# 多编程语言网页接口示例

为 Python、Go、Java 和 C# 开发者提供原生 HTTP 最小示例及 Node.js CLI 复用方式。现有 JavaScript 客户端仍是完整读取别名入口；新增文件是教学示例，不是四套通用 SDK。

| 语言 | 原生示例 | 依赖 | 文档 |
| --- | --- | --- | --- |
| Python | home.popular | 标准库 | [运行与调用](python.md) |
| Go | home.popular | 标准库 | [运行与调用](go.md) |
| Java | home.popular | Gson 2.13.2 | [运行与调用](java.md) |
| C# | home.popular | 标准库 | [运行与调用](csharp.md) |

[JavaScript 使用场景](../usage.md) · [39 个读取别名及参数](../client.md) · [网页验证记录](../web-validation.md) · [Android 包与版本目录](../../android/README.md)。Play 与官方 Android 的静态 HTTP/gRPC 声明不属于这些网页示例的可用性承诺。

## 请求与错误

四个文件直接请求相同的热门列表 GET，明确 pn=1、ps=3、Accept、User-Agent 和 Referer。均不读取登录配置、发送 Cookie、自动重试或跟随重定向。示例输出只含 count；这是教学输出，不是 Bilibili 的完整响应 schema。

HTTP 非 200、业务码非零、非法 JSON、code 类型错误、data.list 缺失或非数组均失败；不把 HTTP 200 或缺字段当作业务成功。业务码 -352、HTTP 412 等应停止并核对访问条件，不重复换身份试探。

## 签名与更多接口

WBI 路径与参数以 [现有客户端](../../../src/web-client.mjs) 和 [WBI 实现](../../../src/wbi.mjs) 为依据。各语言文档提供进程调用片段，复用既有签名逻辑；这需要 Node.js，并不等同于原生语言实现了 WBI。真实登录只通过受控本地配置传递，不把凭据放在进程参数、代码或提交中。

## 验证

本次验证采用合成 JSON，通过 --check-json 检查响应解析与失败行为，不向 Bilibili 发送请求。HTTP 传输、账号、WBI、地区和风控行为没有通过这些离线检查重新验证；已有 Node/浏览器证据见链接中的历史记录。

先按对应文档编译 Java/C#，或构建 Go 二进制，再运行以下命令。程序路径是示意，需替换为本地构建结果：

```sh
node scripts/check-language-examples.mjs python -- python examples/languages/python/popular.py
node scripts/check-language-examples.mjs go -- ./popular
node scripts/check-language-examples.mjs java -- java -cp "CLASSES_AND_GSON_CLASSPATH" Popular
node scripts/check-language-examples.mjs csharp -- dotnet PATH_TO_Popular.dll
```

CI 分别使用 Python、Go、JDK 17/Gson 和 .NET 10 执行这些合成用例；具体结果以对应提交的工作流为准。构建需要从官方包源下载工具链或 Gson，示例运行不会自动安装依赖。
