import com.google.gson.*;
import java.io.*;
import java.net.*;
import java.net.http.*;
import java.nio.charset.StandardCharsets;
import java.time.Duration;
import java.util.*;

public class Popular {
    private static final int LIMIT = 4 * 1024 * 1024;
    private static class SampleError extends Exception { SampleError(String message) { super(message); } }
    static int summarize(byte[] raw) throws Exception {
        JsonElement value = new GsonBuilder().setStrictness(Strictness.STRICT).create().fromJson(new String(raw, StandardCharsets.UTF_8), JsonElement.class);
        if (!value.isJsonObject()) throw new SampleError("invalid-json");
        JsonObject root = value.getAsJsonObject();
        JsonElement code = root.get("code");
        if (code == null || !code.isJsonPrimitive() || !code.getAsJsonPrimitive().isNumber()) throw new SampleError("invalid-business-code");
        int number;
        try { number = code.getAsBigDecimal().intValueExact(); } catch (ArithmeticException ex) { throw new SampleError("invalid-business-code"); }
        if (number != 0) throw new SampleError("business-error: " + number);
        JsonElement data = root.get("data");
        if (data == null || !data.isJsonObject() || !data.getAsJsonObject().has("list") || !data.getAsJsonObject().get("list").isJsonArray()) throw new SampleError("invalid-popular-list");
        return data.getAsJsonObject().getAsJsonArray("list").size();
    }
    public static void main(String[] args) {
        try {
            byte[] raw;
            if (Arrays.equals(args, new String[]{"--check-json"})) {
                raw = System.in.readNBytes(LIMIT + 1);
            } else if (args.length == 0) {
                String query = "pn=" + URLEncoder.encode("1", StandardCharsets.UTF_8) + "&ps=" + URLEncoder.encode("3", StandardCharsets.UTF_8);
                HttpClient client = HttpClient.newBuilder().connectTimeout(Duration.ofSeconds(15)).followRedirects(HttpClient.Redirect.NEVER).build();
                HttpRequest request = HttpRequest.newBuilder(URI.create("https://api.bilibili.com/x/web-interface/popular?" + query)).timeout(Duration.ofSeconds(15)).header("Accept", "application/json").header("User-Agent", "bili-apis-example/0.0.0").header("Referer", "https://www.bilibili.com/").GET().build();
                HttpResponse<byte[]> response = client.send(request, HttpResponse.BodyHandlers.ofByteArray());
                if (response.statusCode() != 200) throw new SampleError("http-error: " + response.statusCode());
                raw = response.body();
            } else { throw new SampleError("usage: Popular [--check-json]"); }
            if (raw.length > LIMIT) throw new SampleError("response-size-limit");
            System.out.println("{\"count\":" + summarize(raw) + "}");
        } catch (SampleError ex) { System.err.println(ex.getMessage()); System.exit(1); }
          catch (Exception ex) { System.err.println("request-or-response-failed"); System.exit(1); }
    }
}
