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
                button1.Enabled = false;
                Chat.Invoke(new Action(() =>
                {
                    Chat.AppendText("Connecting..." + Environment.NewLine);
                }));

                TcpClient? client = null;
                int[] backoffMs = { 250, 500, 1000 };
                const int maxAttempts = 5;

                for (int attempt = 1; attempt <= maxAttempts; attempt++)
                {
                    try
                    {
                        client = new TcpClient();
                        using (var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2)))
                        {
                            await client.ConnectAsync("127.0.0.1", 8080, cts.Token);
                        }
                        break;
                    }
                    catch (Exception)
                    {
                        client?.Close();
                        client = null;
                        if (attempt == maxAttempts)
                        {
                            break;
                        }
                        int delayMs = backoffMs[Math.Min(attempt - 1, backoffMs.Length - 1)];
                        int failedAttempt = attempt;
                        Chat.Invoke(new Action(() =>
                        {
                            Chat.AppendText("Cannot reach the server (attempt " + failedAttempt + " of " + maxAttempts + "). Retrying..." + Environment.NewLine);
                        }));
                        await Task.Delay(delayMs);
                    }
                }

                if (client == null)
                {
                    Chat.Invoke(new Action(() =>
                    {
                        Chat.AppendText("Server is not available. Make sure it is running and press Connect again." + Environment.NewLine);
                    }));
                    button1.Enabled = true;
                    return;
                }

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
