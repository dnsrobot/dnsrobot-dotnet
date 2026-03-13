using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;

namespace DnsRobot
{
    /// <summary>
    /// Official .NET client for DNS Robot (https://dnsrobot.net).
    /// Provides DNS lookups, WHOIS, SSL checks, and network tools.
    /// </summary>
    public class DnsRobotClient
    {
        private readonly string _baseUrl;
        private readonly string _userAgent;

        /// <summary>
        /// Creates a new DNS Robot client.
        /// </summary>
        /// <param name="baseUrl">API base URL (default: https://dnsrobot.net/api)</param>
        public DnsRobotClient(string baseUrl = "https://dnsrobot.net/api")
        {
            _baseUrl = baseUrl.TrimEnd('/');
            _userAgent = "dnsrobot-dotnet/0.1.0";
        }

        /// <summary>
        /// DNS record lookup. See https://dnsrobot.net/dns-lookup
        /// </summary>
        /// <param name="domain">Domain name to look up</param>
        /// <param name="recordType">DNS record type (default: A)</param>
        /// <param name="dnsServer">DNS server to query (default: 8.8.8.8)</param>
        public string DnsLookup(string domain, string recordType = "A", string dnsServer = "8.8.8.8")
        {
            if (string.IsNullOrWhiteSpace(domain))
                throw new ArgumentException("domain is required", nameof(domain));

            return Post("dns-query", new Dictionary<string, string>
            {
                { "domain", domain },
                { "recordType", recordType },
                { "dnsServer", dnsServer }
            });
        }

        /// <summary>
        /// WHOIS domain registration lookup. See https://dnsrobot.net/whois-lookup
        /// </summary>
        /// <param name="domain">Domain name to look up</param>
        public string WhoisLookup(string domain)
        {
            if (string.IsNullOrWhiteSpace(domain))
                throw new ArgumentException("domain is required", nameof(domain));

            return Post("whois", new Dictionary<string, string> { { "domain", domain } });
        }

        /// <summary>
        /// SSL/TLS certificate check. See https://dnsrobot.net/ssl-checker
        /// </summary>
        /// <param name="domain">Domain name to check</param>
        public string SslCheck(string domain)
        {
            if (string.IsNullOrWhiteSpace(domain))
                throw new ArgumentException("domain is required", nameof(domain));

            return Post("ssl-certificate", new Dictionary<string, string> { { "domain", domain } });
        }

        /// <summary>
        /// SPF record validation. See https://dnsrobot.net/spf-checker
        /// </summary>
        /// <param name="domain">Domain name to check</param>
        public string SpfCheck(string domain)
        {
            if (string.IsNullOrWhiteSpace(domain))
                throw new ArgumentException("domain is required", nameof(domain));

            return Post("spf-checker", new Dictionary<string, string> { { "domain", domain } });
        }

        /// <summary>
        /// DKIM record check. See https://dnsrobot.net/dkim-checker
        /// </summary>
        /// <param name="domain">Domain name to check</param>
        /// <param name="selector">DKIM selector (optional)</param>
        public string DkimCheck(string domain, string selector = null)
        {
            if (string.IsNullOrWhiteSpace(domain))
                throw new ArgumentException("domain is required", nameof(domain));

            var body = new Dictionary<string, string> { { "domain", domain } };
            if (!string.IsNullOrWhiteSpace(selector))
                body["selector"] = selector;

            return Post("dkim-checker", body);
        }

        /// <summary>
        /// DMARC record check. See https://dnsrobot.net/dmarc-checker
        /// </summary>
        /// <param name="domain">Domain name to check</param>
        public string DmarcCheck(string domain)
        {
            if (string.IsNullOrWhiteSpace(domain))
                throw new ArgumentException("domain is required", nameof(domain));

            return Post("dmarc-checker", new Dictionary<string, string> { { "domain", domain } });
        }

        /// <summary>
        /// MX record lookup. See https://dnsrobot.net/mx-lookup
        /// </summary>
        /// <param name="domain">Domain name to look up</param>
        public string MxLookup(string domain)
        {
            if (string.IsNullOrWhiteSpace(domain))
                throw new ArgumentException("domain is required", nameof(domain));

            return Post("mx-lookup", new Dictionary<string, string> { { "domain", domain } });
        }

        /// <summary>
        /// Nameserver lookup. See https://dnsrobot.net/ns-lookup
        /// </summary>
        /// <param name="domain">Domain name to look up</param>
        public string NsLookup(string domain)
        {
            if (string.IsNullOrWhiteSpace(domain))
                throw new ArgumentException("domain is required", nameof(domain));

            return Post("ns-lookup", new Dictionary<string, string> { { "domain", domain } });
        }

        /// <summary>
        /// IP geolocation lookup. See https://dnsrobot.net/ip-lookup
        /// </summary>
        /// <param name="ip">IP address to look up</param>
        public string IpLookup(string ip)
        {
            if (string.IsNullOrWhiteSpace(ip))
                throw new ArgumentException("ip is required", nameof(ip));

            return Post("ip-info", new Dictionary<string, string> { { "ip", ip } });
        }

        /// <summary>
        /// HTTP response headers check. See https://dnsrobot.net/http-headers-checker
        /// </summary>
        /// <param name="url">URL to check</param>
        public string HttpHeaders(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                throw new ArgumentException("url is required", nameof(url));

            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
                url = "https://" + url;

            return Post("http-headers", new Dictionary<string, string> { { "url", url } });
        }

        /// <summary>
        /// Port availability check. See https://dnsrobot.net/port-checker
        /// </summary>
        /// <param name="host">Host to check</param>
        /// <param name="port">Port number</param>
        public string PortCheck(string host, int port)
        {
            if (string.IsNullOrWhiteSpace(host))
                throw new ArgumentException("host is required", nameof(host));

            var request = (HttpWebRequest)WebRequest.Create($"{_baseUrl}/port-check?host={Uri.EscapeDataString(host)}&port={port}");
            request.Method = "GET";
            request.UserAgent = _userAgent;

            using (var response = (HttpWebResponse)request.GetResponse())
            using (var reader = new StreamReader(response.GetResponseStream()))
            {
                return reader.ReadToEnd();
            }
        }

        private string Post(string endpoint, Dictionary<string, string> body)
        {
            var json = DictToJson(body);
            var data = Encoding.UTF8.GetBytes(json);

            var request = (HttpWebRequest)WebRequest.Create($"{_baseUrl}/{endpoint}");
            request.Method = "POST";
            request.ContentType = "application/json";
            request.ContentLength = data.Length;
            request.UserAgent = _userAgent;

            using (var stream = request.GetRequestStream())
            {
                stream.Write(data, 0, data.Length);
            }

            using (var response = (HttpWebResponse)request.GetResponse())
            using (var reader = new StreamReader(response.GetResponseStream()))
            {
                return reader.ReadToEnd();
            }
        }

        private static string DictToJson(Dictionary<string, string> dict)
        {
            var sb = new StringBuilder("{");
            var first = true;
            foreach (var kvp in dict)
            {
                if (!first) sb.Append(",");
                sb.Append("\"").Append(EscapeJson(kvp.Key)).Append("\":\"").Append(EscapeJson(kvp.Value)).Append("\"");
                first = false;
            }
            sb.Append("}");
            return sb.ToString();
        }

        private static string EscapeJson(string s)
        {
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r").Replace("\t", "\\t");
        }
    }
}
