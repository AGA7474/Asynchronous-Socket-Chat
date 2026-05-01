namespace Server
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            Chat = new RichTextBox();
            Message = new RichTextBox();
            button2 = new Button();
            button3 = new Button();
            checkedListBox1 = new CheckedListBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(35, 12);
            button1.Name = "button1";
            button1.Size = new Size(397, 85);
            button1.TabIndex = 0;
            button1.Text = "Start";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Chat
            // 
            Chat.Enabled = false;
            Chat.Location = new Point(35, 124);
            Chat.Name = "Chat";
            Chat.Size = new Size(257, 187);
            Chat.TabIndex = 1;
            Chat.Text = "";
            Chat.TextChanged += richTextBox1_TextChanged;
            // 
            // Message
            // 
            Message.Location = new Point(35, 317);
            Message.Name = "Message";
            Message.Size = new Size(257, 38);
            Message.TabIndex = 2;
            Message.Text = "";
            Message.TextChanged += Message_TextChanged;
            // 
            // button2
            // 
            button2.Location = new Point(322, 304);
            button2.Name = "button2";
            button2.Size = new Size(74, 27);
            button2.TabIndex = 3;
            button2.Text = "SendAll";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(322, 337);
            button3.Name = "button3";
            button3.Size = new Size(74, 27);
            button3.TabIndex = 4;
            button3.Text = "Send";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // checkedListBox1
            // 
            checkedListBox1.FormattingEnabled = true;
            checkedListBox1.Location = new Point(555, 48);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(188, 166);
            checkedListBox1.TabIndex = 5;
            checkedListBox1.SelectedIndexChanged += checkedListBox1_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(555, 30);
            label1.Name = "label1";
            label1.Size = new Size(81, 15);
            label1.TabIndex = 6;
            label1.Text = "Online Clients";
            label1.Click += label1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(checkedListBox1);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(Message);
            Controls.Add(Chat);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Server";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private RichTextBox Chat;
        private RichTextBox Message;
        private Button button2;
        private Button button3;
        private CheckedListBox checkedListBox1;
        private Label label1;
    }
}
