using System;
using System.Windows.Forms;
using System.Threading;

namespace CybersecurityAwarenessChatbot
{
    public partial class MainForm : Form
    {
        private ChatBotEngine bot = new ChatBotEngine();
        private RichTextBox txtChat;
        private TextBox txtInput;
        private Button btnSend;
        private AudioPlayer audio = new AudioPlayer();

        public MainForm()
        {
            InitializeComponent();

            audio.PlayGreeting();

            TypeEffect("========================================\n");
            TypeEffect(" CYBERSECURITY AWARENESS BOT (SA)\n");
            TypeEffect("========================================\n\n");
            TypeEffect("[🔒 STAY CYBER SAFE 🔒]\n\n");
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            string input = txtInput.Text;

            if (string.IsNullOrWhiteSpace(input))
                return;

            AppendChat("\n🧑 You: " + input);

            string response = bot.GetResponse(input);

            TypeEffect("\n🤖 Bot: " + response + "\n");

            txtInput.Clear();
        }

        private void AppendChat(string text)
        {
            txtChat.AppendText(text + Environment.NewLine);
        }

        private void InitializeComponent()
        {
            txtChat = new RichTextBox();
            txtInput = new TextBox();
            btnSend = new Button();
            SuspendLayout();
            // 
            // txtChat
            // 
            txtChat.BackColor = System.Drawing.SystemColors.ActiveCaption;
            txtChat.Location = new System.Drawing.Point(4, 12);
            txtChat.Name = "txtChat";
            txtChat.ReadOnly = true;
            txtChat.Size = new System.Drawing.Size(783, 471);
            txtChat.TabIndex = 0;
            txtChat.Text = "";
            // 
            // txtInput
            // 
            txtInput.BackColor = System.Drawing.SystemColors.ActiveBorder;
            txtInput.Location = new System.Drawing.Point(27, 490);
            txtInput.Name = "txtInput";
            txtInput.Size = new System.Drawing.Size(643, 23);
            txtInput.TabIndex = 1;
            // 
            // btnSend
            // 
            btnSend.Location = new System.Drawing.Point(689, 489);
            btnSend.Name = "btnSend";
            btnSend.Size = new System.Drawing.Size(75, 23);
            btnSend.TabIndex = 2;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click_1;
            // 
            // MainForm
            // 
            ClientSize = new System.Drawing.Size(791, 534);
            Controls.Add(btnSend);
            Controls.Add(txtInput);
            Controls.Add(txtChat);
            Name = "MainForm";
            ResumeLayout(false);
            PerformLayout();

        }

        private void TypeEffect(string text)
        {
            foreach (char c in text)
            {
                txtChat.AppendText(c.ToString());
                txtChat.Refresh();
                Thread.Sleep(10); // typing delay
            }
        }

        private void btnSend_Click_1(object sender, EventArgs e)
        {
          
            string input = txtInput.Text;

            if (string.IsNullOrWhiteSpace(input))
                return;

            AppendChat("\n🧑 You: " + input);

            string response = bot.GetResponse(input);

            TypeEffect("\n🤖 Bot: " + response + "\n");

            txtInput.Clear();
        }
    }
    
}
