using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Server
{
    public class Client
    {
        public int Id { get; } = Guid.NewGuid().GetHashCode();
        public string Name { get; private set; }
        public string GetInfo => $"ID: {Id}, Name: {Name}";
        bool FirstMessage = true;
        TcpClient tcpClient;
        StreamWriter writer;
        StreamReader reader;
        public event EventHandler<string> MessageReceived;
        public event EventHandler Disconnected;
        public Client(TcpClient tcpClient)
        {
            this.tcpClient = tcpClient;
            NetworkStream networkStream = tcpClient.GetStream();
            reader = new StreamReader(networkStream);
            writer = new StreamWriter(networkStream) { AutoFlush = true };
        }

        public void SendMessage(string message)
        {
            if (!string.IsNullOrEmpty(message))
            {
                writer.WriteLine(message);
            }
        }
        public void ReadMessages()
        {
            Task.Run(async () =>
            {
                try
                {
                    while (true)
                    {
                        string message = await reader.ReadLineAsync();
                        if (message == null)
                        {
                            Disconnected?.Invoke(this, EventArgs.Empty);
                            break;
                        }
                        
                        else
                        {
                            if (FirstMessage)
                            {
                                FirstMessage = false;
                                Name = message;
                            }
                            MessageReceived?.Invoke(this, message);
                        }
                    }
                }
                catch
                {
                    Disconnected?.Invoke(this, EventArgs.Empty);
                    tcpClient.Close();
                }
            });
        }


       
    }
}
