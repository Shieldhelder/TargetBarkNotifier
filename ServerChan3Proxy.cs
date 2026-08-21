using System;
using System.Net;
using System.Net.Http;

namespace TargetBarkNotifier;

internal sealed record ServerChan3ProxySettings(Uri Uri, string Username, string Password)
{
    public HttpClient CreateHttpClient()
    {
        var proxy = new WebProxy(Uri);
        if (Username.Length > 0)
            proxy.Credentials = new NetworkCredential(Username, Password);

        return new HttpClient(new HttpClientHandler
        {
            Proxy = proxy,
            UseProxy = true
        })
        {
            Timeout = TimeSpan.FromSeconds(30)
        };
    }
}

internal static class ServerChan3ProxySettingsParser
{
    public static (ServerChan3ProxySettings? Settings, string? Error) Parse(
        string? schemeValue,
        string? hostValue,
        int port,
        string? usernameValue,
        string? passwordValue)
    {
        var scheme = schemeValue?.Trim().ToLowerInvariant() ?? string.Empty;
        if (scheme is not ("http" or "https" or "socks5"))
            return (null, "Server酱3代理协议无效，请选择 HTTP、HTTPS 或 SOCKS5。");

        var host = hostValue?.Trim() ?? string.Empty;
        if (host.Length == 0)
            return (null, "Server酱3代理地址为空。");

        if (port is < 1 or > 65535)
            return (null, "Server酱3代理端口必须在 1 到 65535 之间。");

        var hostType = Uri.CheckHostName(host);
        if (hostType == UriHostNameType.Unknown)
            return (null, "Server酱3代理地址格式无效，请只填写域名或 IP。");

        var uriHost = hostType == UriHostNameType.IPv6 ? $"[{host}]" : host;
        if (!Uri.TryCreate($"{scheme}://{uriHost}:{port}", UriKind.Absolute, out var proxyUri))
            return (null, "Server酱3代理地址格式无效，请只填写域名或 IP。");

        var username = usernameValue?.Trim() ?? string.Empty;
        var password = passwordValue ?? string.Empty;
        return (new ServerChan3ProxySettings(proxyUri, username, password), null);
    }
}
