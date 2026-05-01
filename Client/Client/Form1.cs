using System.Net.Http;
using System.Net.Sockets;
using System.Windows.Forms;

namespace Client
{
    public partial class Form1 : Form
    {
        StreamWriter writer;
        StreamReader reader;
        public Form1()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            await Connect();
        }

        private async Task Connect()
        {

           

            if (!string.IsNullOrEmpty(textBox1.Text))
            {
                TcpClient client = new TcpClient();
                await client.ConnectAsync("127.0.0.1", 8080);
                button2.Enabled = true;
                NetworkStream networkStream = client.GetStream();
                reader = new StreamReader(networkStream);
                writer = new StreamWriter(networkStream) { AutoFlush = true };

                writer.WriteLine(textBox1.Text);
                Chat.Invoke(new Action(() =>
                {
                    Chat.AppendText("Connected to server as: " + textBox1.Text + Environment.NewLine);
                }));

            }
            else
            {
                MessageBox.Show("Please enter a username before connecting.");
                return;
            }





            _ = Task.Run(async () =>
            {
                while (true)
                {
                    string response = await reader.ReadLineAsync();
                    if (response != null)
                    {

                        Chat.Invoke(new Action(() =>
                        {
                            Chat.AppendText("Server: " + response + Environment.NewLine);
                        }));
                    }
                    else
                    {
                        break;
                    }
                }

            });



        }

        private void Message_TextChanged(object sender, EventArgs e)
        {

        }

        private void Chat_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

            string message = Message.Text;
            if (!string.IsNullOrEmpty(message) && writer != null)
            {

                writer.WriteLine(message);
                Message.Clear();
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
