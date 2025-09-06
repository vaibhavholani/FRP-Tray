namespace FRPTray
{
    internal static class UrlFormatter
    {
        public static string Format(string subdomain, int localPort)
        {
            string scheme = "";
            if (localPort == 80) scheme = "http://";
            else if (localPort == 443) scheme = "https://";
            else scheme = "http://"; // Default to http for other ports
            return scheme + subdomain + ".holanitunnel.net";
        }
    }
}
