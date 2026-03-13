# DnsRobot — .NET Client for DNS Robot

Official .NET client for [DNS Robot](https://dnsrobot.net) — 53 free online DNS and network tools.

Zero external dependencies. Targets .NET Standard 2.0 (works with .NET Framework 4.6.1+, .NET Core 2.0+, .NET 5+).

## Install

```
dotnet add package DnsRobot
```

## Usage

```csharp
using DnsRobot;

var client = new DnsRobotClient();

// DNS lookup
var dns = client.DnsLookup("example.com", "A");

// WHOIS lookup
var whois = client.WhoisLookup("example.com");

// SSL certificate check
var ssl = client.SslCheck("example.com");

// SPF record check
var spf = client.SpfCheck("example.com");

// MX records
var mx = client.MxLookup("example.com");

// Nameservers
var ns = client.NsLookup("example.com");

// IP geolocation
var ip = client.IpLookup("8.8.8.8");

// HTTP headers
var headers = client.HttpHeaders("https://example.com");
```

## Available Methods

| Method | Description | Tool Page |
|--------|-------------|-----------|
| `DnsLookup` | DNS record lookup | [dnsrobot.net/dns-lookup](https://dnsrobot.net/dns-lookup) |
| `WhoisLookup` | Domain registration data | [dnsrobot.net/whois-lookup](https://dnsrobot.net/whois-lookup) |
| `SslCheck` | SSL/TLS certificate check | [dnsrobot.net/ssl-checker](https://dnsrobot.net/ssl-checker) |
| `SpfCheck` | SPF record validation | [dnsrobot.net/spf-checker](https://dnsrobot.net/spf-checker) |
| `DkimCheck` | DKIM record check | [dnsrobot.net/dkim-checker](https://dnsrobot.net/dkim-checker) |
| `DmarcCheck` | DMARC record check | [dnsrobot.net/dmarc-checker](https://dnsrobot.net/dmarc-checker) |
| `MxLookup` | MX record lookup | [dnsrobot.net/mx-lookup](https://dnsrobot.net/mx-lookup) |
| `NsLookup` | Nameserver lookup | [dnsrobot.net/ns-lookup](https://dnsrobot.net/ns-lookup) |
| `IpLookup` | IP geolocation | [dnsrobot.net/ip-lookup](https://dnsrobot.net/ip-lookup) |
| `HttpHeaders` | HTTP response headers | [dnsrobot.net/http-headers-checker](https://dnsrobot.net/http-headers-checker) |
| `PortCheck` | Port availability check | [dnsrobot.net/port-checker](https://dnsrobot.net/port-checker) |

## Links

- [DNS Robot](https://dnsrobot.net) — 53 free online DNS and network tools
- [All Tools](https://dnsrobot.net/all-tools)
- [GitHub](https://github.com/dnsrobot/dnsrobot-dotnet)

## License

MIT
