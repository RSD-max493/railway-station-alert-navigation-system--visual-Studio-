using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OfflineRailwayAlertSystem.forms
{
    public partial class AIAssistantForm : Form
    {
        public AIAssistantForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            rtbChat.ReadOnly = true;

            AddMessage("OFFLINE AI",
                "Hello! Welcome to Railway Offline AI Assistant.");
        }

        private void AIAssistantForm_Load(object sender, EventArgs e)
        {

        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            string question = txtQuestion.Text.Trim();

            if (question == "")
            {
                MessageBox.Show("Please enter a question.");
                return;
            }

            AddMessage("YOU", question);

            string answer = GetAnswer(question);

            AddMessage("OFFLINE AI", answer);

            txtQuestion.Clear();
            txtQuestion.Focus();
        }
        private string GetAnswer(string question)
        {
            string q = question.ToLower();

            // Current time
            if (q.Contains("time"))
            {
                return "Current time is " +
                    DateTime.Now.ToString("hh:mm:ss tt");
            }

            // Current date
            if (q.Contains("date"))
            {
                return "Today's date is " +
                    DateTime.Now.ToString("dd MMMM yyyy");
            }

            // Greetings
            if (q.Contains("hello") || q.Contains("hi"))
            {
                return "Hello! How can I help you?";
            }

            // Railway questions
            if (q.Contains("railway") || q.Contains("train"))
            {
                return "This application helps passengers " +
                    "navigate their railway journey.";
            }

            // Help
            if (q.Contains("help"))
            {
                return "You can ask me about the current time, " +
                    "date, railway journey and other supported topics.";
            }

            return "Sorry, I don't know the answer to that question. " +
                   "Please try another question.";
        }

        private void AddMessage(string sender, string message)
        {
            rtbChat.SelectionStart = rtbChat.TextLength;

            rtbChat.SelectionColor =
                sender == "YOU" ? Color.Blue : Color.DarkGreen;

            rtbChat.SelectionFont =
                new Font("Segoe UI", 10, FontStyle.Bold);

            rtbChat.AppendText(sender + Environment.NewLine);

            rtbChat.SelectionColor = Color.Black;
            rtbChat.SelectionFont =
                new Font("Segoe UI", 10, FontStyle.Regular);

            rtbChat.AppendText(message +
                Environment.NewLine + Environment.NewLine);

            rtbChat.ScrollToCaret();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            rtbChat.Clear();
            txtQuestion.Clear();

            AddMessage("OFFLINE AI",
                "Chat cleared. How can I help you?");
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
