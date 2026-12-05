using System.Net;
using System.Text.Json;

const int Limit = 4 * 1024 * 1024;
try
{
    using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
    byte[] raw;
    if (args.SequenceEqual(new[] { "--check-json" }))
    {
        raw = await ReadBounded(Console.OpenStandardInput(), timeout.Token);
    }
    else if (args.Length == 0)
    {
        using var handler = new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false };
        using var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(15) };
        using var parameters = new FormUrlEncodedContent(new Dictionary<string, string> { ["pn"] = "1", ["ps"] = "3" });
        var query = await parameters.ReadAsStringAsync(timeout.Token);
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://api.bilibili.com/x/web-interface/popular?" + query);
        request.Headers.Add("Accept", "application/json");
        request.Headers.Add("User-Agent", "bili-apis-example/0.0.0");
        request.Headers.Referrer = new Uri("https://www.bilibili.com/");
        using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeout.Token);
        if (response.StatusCode != HttpStatusCode.OK) throw new SampleError("http-error: " + (int)response.StatusCode);
        await using var stream = await response.Content.ReadAsStreamAsync(timeout.Token);
        raw = await ReadBounded(stream, timeout.Token);
    }
    else throw new SampleError("usage: Popular [--check-json]");
    using var json = JsonDocument.Parse(raw);
    var root = json.RootElement;
    if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("code", out var code) || code.ValueKind != JsonValueKind.Number || !code.TryGetInt32(out var number)) throw new SampleError("invalid-business-code");
    if (number != 0) throw new SampleError("business-error: " + number);
    if (!root.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Object || !data.TryGetProperty("list", out var items) || items.ValueKind != JsonValueKind.Array) throw new SampleError("invalid-popular-list");
    Console.WriteLine(JsonSerializer.Serialize(new { count = items.GetArrayLength() }));
}
catch (SampleError error) { Console.Error.WriteLine(error.Message); Environment.ExitCode = 1; }
catch (Exception) { Console.Error.WriteLine("request-or-response-failed"); Environment.ExitCode = 1; }

static async Task<byte[]> ReadBounded(Stream stream, CancellationToken token)
{
    using var output = new MemoryStream();
    var buffer = new byte[16384];
    int count;
    while ((count = await stream.ReadAsync(buffer.AsMemory(), token)) > 0)
    {
        if (output.Length + count > Limit) throw new SampleError("response-size-limit");
        output.Write(buffer, 0, count);
    }
    return output.ToArray();
}
sealed class SampleError(string message) : Exception(message);
