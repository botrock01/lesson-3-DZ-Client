using System.Net;
using System.Net.Sockets;
using System.Text;

namespace lesson_3_DZ_Client
{
    internal class Program
    {
        static void Main()
        {
            UdpClient client = new UdpClient(12345);

            IPEndPoint endPoint = new IPEndPoint(IPAddress.Any, 12345);

            Console.WriteLine("Listening for broadcasts...");

            while (true)
            {
                byte[] data = client.Receive(ref endPoint);
                string message = Encoding.UTF8.GetString(data);

                Console.WriteLine($"Message: {message}");
            }
        }
    }
}
