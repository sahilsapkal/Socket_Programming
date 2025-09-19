using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Shared;
using System.Threading;
using System.Collections.Generic;
using System.IO;


namespace SocketServer
{

    class Program
    {
        // Subsets To show
        static Dictionary<string, Dictionary<string, int>> dataSets = new Dictionary<string, Dictionary<string, int>>()
        {
              { "SetA", new Dictionary<string,int>{{"One",1},{"Two",2},{"Three",3}} },
              { "SetB", new Dictionary<string,int>{{"Four",4},{"Five",5},{"Six",6}} },
              { "SetC", new Dictionary<string,int>{{"Seven",7},{"Eight",8},{"Nine",9}} }
        };
        static string GetAllSubsets()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var set in dataSets)
            {
                sb.Append($"Subsets {set.Key}:");
                foreach (var Key in set.Value)
                {
                    sb.AppendLine($" {Key.Key} => {Key.Value} ");
                }
                sb.AppendLine();

            }

            return sb.ToString();

        }

        static void Main()
        {
            //Connecting The Server
            TcpListener server = new TcpListener(IPAddress.Any, 5000);
            server.Start();
            Console.WriteLine("Server started on port 5000...");

            while (true)
            {
                TcpClient client = server.AcceptTcpClient();
                Console.WriteLine("Client connected...");
                Thread clientThread = new Thread(() => HandleClient(client));
                clientThread.Start();
            }
        }

        static void HandleClient(TcpClient client)
        {
            NetworkStream stream = client.GetStream();
            byte[] buffer = new byte[1024];
            int bytesRead;

            string Alldata = GetAllSubsets();
            string encryptedResponse = AesEncryption.Encrypt(Alldata) + "\n";
            byte[] sendBytes = Encoding.UTF8.GetBytes(encryptedResponse);
            stream.Write(sendBytes, 0, sendBytes.Length);



            try
            {
                using (var ms = new MemoryStream())
                {
                    while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        ms.Write(buffer, 0, bytesRead);
                        string current = Encoding.UTF8.GetString(ms.ToArray());

                        if (current.EndsWith("\n"))
                        {
                            // Remove the delimiter
                            string encryptedMessage = current.TrimEnd('\n');
                            ms.SetLength(0); // clear buffer for next message

                            // Decrypting the message
                            string message = AesEncryption.Decrypt(encryptedMessage);
                            Console.WriteLine($"Received from client: {message}");

                            // sending response
                            string response = ProcessMessage(message);
                            string Enc = AesEncryption.Encrypt(response) + "\n";
                            byte[] SendEnc = Encoding.UTF8.GetBytes(Enc);
                            stream.Write(SendEnc, 0, SendEnc.Length);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Client error: {ex.Message}");
            }
            finally
            {
                client.Close();
            }
        }

        static string ProcessMessage(string msg)
        {
            try
            {
                string[] parts = msg.Split('-');
                if (parts.Length != 2) return "EMPTY";

                string setName = parts[0];
                string key = parts[1];

                if (dataSets.ContainsKey(setName) && dataSets[setName].ContainsKey(key))
                {
                    int repeatCount = dataSets[setName][key];
                    StringBuilder sb = new StringBuilder();

                    for (int i = 0; i < repeatCount; i++)
                    {
                        sb.AppendLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        Thread.Sleep(1000);
                    }

                    return sb.ToString();
                }
            }
            catch { }
            return "EMPTY";
        }
    }

}


