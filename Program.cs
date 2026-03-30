using System.Net.Sockets;

namespace NetworkProgrammClient
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var client = new TcpClient();
            client.Connect();
        }
    }
}
