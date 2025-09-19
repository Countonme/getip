using System;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;

namespace getip
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            // 设置控制台输出为 UTF-8，避免中文乱码
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== 本机网络信息 ===");

            foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                // 只显示启用的网卡
                if (ni.OperationalStatus == OperationalStatus.Up &&
                    ni.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                {
                    // 网卡（蓝色）
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine($"网卡: {ni.Description}");
                    Console.ResetColor();

                    // MAC 地址（默认颜色）
                    string mac = BitConverter.ToString(ni.GetPhysicalAddress().GetAddressBytes());
                    Console.WriteLine($"MAC 地址: {mac}");

                    // IP 地址
                    IPInterfaceProperties ipProps = ni.GetIPProperties();
                    foreach (UnicastIPAddressInformation ip in ipProps.UnicastAddresses)
                    {
                        if (ip.Address.AddressFamily == AddressFamily.InterNetwork) // IPv4
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"IPv4 地址: {ip.Address}");
                            Console.ResetColor();
                        }
                        else if (ip.Address.AddressFamily == AddressFamily.InterNetworkV6)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"IPv6 地址: {ip.Address}");
                            Console.ResetColor();
                        }
                    }

                    Console.WriteLine(new string('-', 40));
                }
            }

            //Console.WriteLine("按任意键退出...");
            //Console.ReadKey();
        }
    }
}