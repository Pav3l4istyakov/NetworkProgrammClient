using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace NetworkProgrammClient
{
    public class TcpClient
    {
        private string serverIp = "127.0.0.1";
        private int tcpPort = 8080;
        private int udpPort = 8081;
        private string username = "Пользователь";

        public void Connect()
        {
            Console.Write("Введите имя: ");
            string input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                username = input.Trim();
            }

            var client = new System.Net.Sockets.TcpClient();
            try
            {
                client.Connect(serverIp, tcpPort);
                var stream = client.GetStream();

                
                var udpClientOnline = new UdpClient();
                SendUdpNotification(udpClientOnline, "ONLINE");
                Console.WriteLine($"\n {username}, вы подключены. Пишите сообщение (или 'выход'):\n");

               
                Task.Run(() =>
                {
                    while (client.Connected)
                    {
                        string Message = ReceiveMessage(stream);
                        if (string.IsNullOrEmpty(Message))
                        {
                            break;
                        }
                        Console.WriteLine($"\n {Message}");
                    }
                });

                
                string text;
                while ((text = Console.ReadLine()) != null)
                {
                    if (text.ToLower() == "Выход")
                    {
                       
                        var udpClientOffline = new UdpClient();
                        SendUdpNotification(udpClientOffline, "OFFLINE");
                        
                        break;
                    }

                    SendMessage(stream, text);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Ошибка подключения: {ex.Message}");
            }
            finally
            {
                
                try
                {
                    var udpClientFinal = new UdpClient();
                    SendUdpNotification(udpClientFinal, "OFFLINE");
                }
                catch { }
                client.Close();
                Console.WriteLine("Соединение закрыто.");
            }
        }

        private void SendUdpNotification(UdpClient udp, string status)
        {
            string msg = $"{username}: {status}";
            byte[] data = Encoding.UTF8.GetBytes(msg);
            udp.Send(data, data.Length, serverIp, udpPort);
            udp.Dispose();
        }

        private void SendMessage(NetworkStream stream, string message)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);
            byte[] len = BitConverter.GetBytes(data.Length);
            stream.Write(len, 0, 4);
            stream.Write(data, 0, data.Length);
        }

        private string ReceiveMessage(NetworkStream stream)
        {
            byte[] lenBytes = new byte[4];
            try
            {
                stream.ReadExactly(lenBytes, 0, 4);
                int length = BitConverter.ToInt32(lenBytes, 0);

                byte[] msgBytes = new byte[length];
                stream.ReadExactly(msgBytes, 0, length);

                return Encoding.UTF8.GetString(msgBytes);
            }
            catch
            {
                return null;
            }
        }
    }
}
