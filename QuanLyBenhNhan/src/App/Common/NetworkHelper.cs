using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace QuanLyBenhNhan.src.App.Common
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
