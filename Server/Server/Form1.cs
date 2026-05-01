using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;

namespace Server
{
    public partial class Form1 : Form
    {

        List<Client> clients = new List<Client>();
             public Form1()
        {
            InitializeComponent();
            checkedListBox1.DisplayMember = "GetInfo";
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Start();
            button1.Enabled = false;
        }

        private async Task Start()
        {
            IPAddress iPAddress = IPAddress.Parse("127.0.0.1");
            int port = 8080;
            TcpListener tcpListener = new TcpListener(iPAddress, port);
            tcpListener.Start();



            while (true)
            {
                bool flag=false;
                TcpClient tcpClient = await tcpListener.AcceptTcpClientAsync();
                Client client = new Client(tcpClient);
                clients.Add(client);

                client.MessageReceived += (s, message) =>
                {
                    if (flag)
                   {
                        Invoke((MethodInvoker)(() =>
                    {
                        Chat.AppendText($"ID: {client.Id}, Name: {client.Name}: " + message + Environment.NewLine);
                    }));
                    }

                    else
                    {
                        Invoke((MethodInvoker)(() =>
                        {
                            checkedListBox1.Items.Add(client);
                        }));
                        flag = true;
                    }
                    
                };
                client.ReadMessages();

                client.Disconnected += (s, e) =>
                {
                    clients.Remove(client);
                   
                    Invoke((MethodInvoker)(() => Chat.AppendText($"ID: {client.Id}, Name: {client.Name} disconnected." + Environment.NewLine)));
                    Invoke((MethodInvoker)(() => {
                        checkedListBox1.Items.Remove(client);
                    }));


                };


              
                  
                
            }







        }

        private void Message_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (Client selectedClient in checkedListBox1.CheckedItems)
            {
                selectedClient.SendMessage(Message.Text);
            }
            Message.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            foreach (var client in clients)
            {
                client.SendMessage(Message.Text);
            }
            Message.Clear();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }
    }



}
