using System.Linq;
using System.Net;
using System.Net.Sockets;

namespace QuanLyBenhNhan.App.Common
{
    internal static class NetworkHelper
    {
        public static string GetLocalIp()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());

            return host.AddressList
                .FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork)
                ?.ToString() ?? "127.0.0.1";
        }
    }
}
