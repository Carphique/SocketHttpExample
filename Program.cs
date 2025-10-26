using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace SocketHttpExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.Write("Введіть URL (наприклад, http://example.com): ");
            string input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("URL не введено.");
                return;
            }

            Uri uri;
            if (!Uri.TryCreate(input, UriKind.Absolute, out uri))
            {
                Console.WriteLine("Невірний формат URL.");
                return;
            }

            int port = uri.Scheme == Uri.UriSchemeHttps ? 443 : 80;

            try
            {
                SendHttpRequest(uri, port);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка: " + ex.Message);
            }
        }

        private static void SendHttpRequest(Uri uri, int port)
        {
            string requestString = "GET " + uri.PathAndQuery + " HTTP/1.0\r\nHost: " + uri.Host + "\r\nConnection: Close\r\n\r\n";
            byte[] requestBytes = Encoding.ASCII.GetBytes(requestString);

            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            try
            {
                socket.Connect(uri.Host, port);
                Console.WriteLine("Підключено до " + uri.Host + ":" + port);

                int bytesSent = 0;
                while (bytesSent < requestBytes.Length)
                {
                    bytesSent += socket.Send(requestBytes, bytesSent, requestBytes.Length - bytesSent, SocketFlags.None);
                }

                byte[] responseBytes = new byte[1024];
                char[] responseChars = new char[1024];
                Console.WriteLine("Отримано відповідь:");

                while (true)
                {
                    int bytesReceived = socket.Receive(responseBytes);
                    if (bytesReceived == 0)
                        break;

                    int charCount = Encoding.ASCII.GetChars(responseBytes, 0, bytesReceived, responseChars, 0);
                    Console.Out.Write(responseChars, 0, charCount);
                }

                Console.WriteLine("\nКінець відповіді");
            }
            finally
            {
                socket.Close();
            }
        }
    }
}
