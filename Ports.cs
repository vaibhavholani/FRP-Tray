using System;
using System.Collections.Generic;

namespace FRPTray
{
    internal static class Ports
    {
        public static int[] ParseCsv(string csv)
        {
            if (string.IsNullOrWhiteSpace(csv)) return new int[0];
            var parts = csv.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            var list = new List<int>(parts.Length);
            for (int i = 0; i < parts.Length; i++)
            {
                var s = parts[i].Trim();
                int v;
                if (!int.TryParse(s, out v) || v < 1 || v > 65535)
                    throw new ArgumentException("Invalid port in list: " + s);
                list.Add(v);
            }
            return list.ToArray();
        }

        public static void GetFromSettings(out int localPort, out string subdomain)
        {
            string lc = Properties.Settings.Default.LocalPort ?? "";
            subdomain = Properties.Settings.Default.ApiKey ?? "";

            if (string.IsNullOrWhiteSpace(lc) || !int.TryParse(lc, out localPort) || localPort < 1 || localPort > 65535)
                throw new InvalidOperationException("Local port is not configured or invalid.");

            if (string.IsNullOrWhiteSpace(subdomain))
                throw new InvalidOperationException("Subdomain is not configured.");
        }
    }
}
