using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using Shared;

namespace SocketClient
{
    class Program
    {
        static void Main()
        {
            try
            {
                //Connectonig to Client
                TcpClient client = new TcpClient("127.0.0.1", 5000);
                NetworkStream stream = client.GetStream();

                //Reading Available Subsets from server to Get Required output
                using (MemoryStream ms = new MemoryStream())
                {
                    byte[] buffer = new byte[1024];
                    int bytesRead;

                    while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        ms.Write(buffer, 0, bytesRead);
                        string current = Encoding.UTF8.GetString(ms.ToArray());

                        if (current.EndsWith("\n"))
                        {
                            string encryptedResponse = current.TrimEnd('\n');
                            string response = AesEncryption.Decrypt(encryptedResponse);
                            Console.WriteLine("All subsets from server:");
                            Console.WriteLine(response);
                            break;
                        }
                    }
                }

                Console.WriteLine("Connected to server. Enter message like 'SetA-One' or 'SetC-Five'");
                while (true)
                {
                    string input = Console.ReadLine();
                    if (input.ToLower() == "exit") break;

                    // Encrypting and adding newline as delimiter
                    string encryptedMessage = AesEncryption.Encrypt(input) + "\n";
                    byte[] sendBytes = Encoding.UTF8.GetBytes(encryptedMessage);
                    stream.Write(sendBytes, 0, sendBytes.Length);

                    // Reading response until newline
                    using (MemoryStream ms = new MemoryStream())
                    {
                        byte[] buffer = new byte[1024];
                        int bytesRead;

                        while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            ms.Write(buffer, 0, bytesRead);

                            string current = Encoding.UTF8.GetString(ms.ToArray());
                            if (current.EndsWith("\n"))
                            {
                                string encryptedResponse = current.TrimEnd('\n');
                                string response = AesEncryption.Decrypt(encryptedResponse);
                                Console.WriteLine($"Server says:\n{response}");
                                break;
                            }
                        }
                    }
                }

                client.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

}
