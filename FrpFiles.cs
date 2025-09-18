using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace FRPTray
{
    internal static class FrpFiles
    {
        private const string FrpcKeyB64 = "JRAOW+REtWwiNTxzZr8ydvyMZTV63NylFpeNDpZgvV4=";
        private const string FrpcIvB64 = "fycQQpgKPHYEgr/GBd+quw=="; 
        private const string FrpcResourceName = "FRPTray.frpc.enc";

        public static void Prepare(out string frpcPath, out string configPath, string server, string serverPort, string token, string apiKey, int localPort, string subdomain)
        {
            frpcPath = ExtractFrpc();
            _ = Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory() ,"FRP Files", "Custom Build"));
            configPath = Path.Combine(Path.Combine(Directory.GetCurrentDirectory(), "FRP Files", "Custom Build"), "frpc_CustomBuild.ini");
            File.WriteAllText(configPath, BuildConfig(server, serverPort, token, apiKey, localPort, subdomain));
        }

        public static void TryDeleteTemp(string frpcPath, string configPath)
        {
            try { if (!string.IsNullOrEmpty(configPath) && File.Exists(configPath)) File.Delete(configPath); } catch { }
            try { if (!string.IsNullOrEmpty(frpcPath) && File.Exists(frpcPath)) File.Delete(frpcPath); } catch { }
        }

        private static string ExtractFrpc()
        {
            _ = Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), "FRP Files", "Custom Build"));
            string tempPath = Path.Combine(Path.Combine(Directory.GetCurrentDirectory(), "FRP Files", "Custom Build"), "frpc_CustomBuild.exe");
            var asm = typeof(FrpFiles).Assembly;
            using (var resourceStream = asm.GetManifestResourceStream(FrpcResourceName))
            {
                if (resourceStream == null) throw new InvalidOperationException("Embedded resource not found: " + FrpcResourceName);
                byte[] key = Convert.FromBase64String(FrpcKeyB64);
                byte[] iv = Convert.FromBase64String(FrpcIvB64);
                using (var aes = Aes.Create())
                {
                    aes.Key = key; aes.IV = iv; aes.Mode = CipherMode.CBC; aes.Padding = PaddingMode.PKCS7;
                    using (var decryptor = aes.CreateDecryptor())
                    using (var crypto = new CryptoStream(resourceStream, decryptor, CryptoStreamMode.Read))
                    using (var outFile = File.Create(tempPath))
                        crypto.CopyTo(outFile);
                }
            }
            return tempPath;
        }

        private static string BuildConfig(string server, string serverPort, string token, string apiKey, int localPort, string subdomain)
        {
            var sb = new StringBuilder();
            sb.AppendLine("[common]");
            sb.AppendLine("# control channel (FRPS)");
            sb.AppendLine("server_addr = " + server);
            sb.AppendLine("server_port = " + serverPort);
            sb.AppendLine("token = " + token);
            sb.AppendLine();
            sb.AppendLine("# tenant's exposed service (HTTP)");
            sb.AppendLine("[" + subdomain + "-web]");
            sb.AppendLine("type = http");
            sb.AppendLine("local_ip = 127.0.0.1");
            sb.AppendLine("local_port = " + localPort);
            sb.AppendLine("subdomain = " + subdomain);
            sb.AppendLine();
            return sb.ToString();
        }
    }
}
