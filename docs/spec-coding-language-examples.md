# Spec Coding: programming-language examples

## Scope

Add native anonymous Web HTTP examples for Python, Go, Java/Gson and C#, plus documentation for reusing the existing Node CLI for WBI endpoints. Keep Web and APK static catalogs separate. Do not add a new generic SDK, credentials, write operations or live-verification claims.

## Contract

Use the reviewed home.popular route, pn=1 and ps=3. Check transport status, numeric business code and data.list shape. Emit only a count. No redirects, cookies or retries. Keep synthetic stdin validation separate from real HTTP calls. A 4 MiB input limit applies; Java checks its buffered HTTP body after download.

## Acceptance

Compile/run each language in CI; verify synthetic positive, empty, business-error, malformed and oversized responses. Check documentation links, generated navigation and publication privacy. Preserve existing public clients and the Android package/version layout. No new online API validation is claimed.
