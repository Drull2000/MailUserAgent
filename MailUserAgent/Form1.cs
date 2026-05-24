using System.Net;
using System.Net.Mail;

namespace MailUserAgent
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            var mailFrom = new MailAddress(txtFrom.Text);
            var mailTo = new MailAddress(txtTo.Text);

            var passwd = txtPassword.Text.Replace(" ", "");
            var subject = txtSubject.Text;
            var msg = txtMessage.Text;

            using var client = new SmtpClient("smtp.gmail.com", 587);

            var creds = new NetworkCredential(mailFrom.Address, passwd);
            client.Credentials = creds;
            client.EnableSsl = true;

            var mailMessage = new MailMessage(mailFrom, mailTo)
            {
                Subject = subject,
                Body = msg
            };

            if (!string.IsNullOrEmpty(txtAttachments.Text))
            {
                var files = txtAttachments.Text.Split(';');
                foreach (var file in files)
                {
                    if (string.IsNullOrEmpty(file)) continue;
                    mailMessage.Attachments.Add(new Attachment(file));
                }
            }

            try
            {
                await client.SendMailAsync(mailMessage);

                MessageBox.Show("Message sent!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAttachments_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog();
            ofd.Multiselect = true;
            ofd.Title = "Choose files to attach";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                foreach (var file in ofd.FileNames)
                {
                    txtAttachments.AppendText(file + ';');
                }
            }
        }
    }
}
