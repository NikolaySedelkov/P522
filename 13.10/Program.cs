using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace _13._10
{
    internal class Program
    {

        const int BROADCAST_PORT = 5051;
        const int LISTEN_POST = 5150;

        static async Task FindUsers()
        {
            DateTime lastBroadcast = DateTime.MinValue;
            UdpClient receiver = new UdpClient(BROADCAST_PORT);

            IPEndPoint broadcast = new IPEndPoint(IPAddress.Broadcast, BROADCAST_PORT);

            while (true)
            {
                if ((DateTime.Now - lastBroadcast).TotalSeconds >= 1)
                {
                    
                    UdpReceiveResult result = await receiver.ReceiveAsync();

                    string message = Encoding.UTF8.GetString(result.Buffer);

                    if (message.Contains("Hi"))
                    {
                        string ip = result.RemoteEndPoint.Address.ToString();

                        Console.WriteLine($"Найден: {ip}");
                        lastBroadcast = DateTime.Now;
                    }
                }
            }
            
        }

        static void Main(string[] args)
        {
            FindUsers().Wait();
        }
    }
}
