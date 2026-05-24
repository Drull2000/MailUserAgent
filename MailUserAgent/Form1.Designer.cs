namespace MailUserAgent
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
            label1 = new Label();
            label2 = new Label();
            txtFrom = new TextBox();
            txtTo = new TextBox();
            label3 = new Label();
            txtPassword = new TextBox();
            label4 = new Label();
            txtSubject = new TextBox();
            label5 = new Label();
            txtMessage = new TextBox();
            textBox1 = new TextBox();
            btnSend = new Button();
            btnAttachments = new Button();
            txtAttachments = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 26);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 0;
            label1.Text = "From:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 102);
            label2.Name = "label2";
            label2.Size = new Size(22, 15);
            label2.TabIndex = 1;
            label2.Text = "To:";
            // 
            // txtFrom
            // 
            txtFrom.Location = new Point(28, 56);
            txtFrom.Name = "txtFrom";
            txtFrom.Size = new Size(296, 23);
            txtFrom.TabIndex = 2;
            // 
            // txtTo
            // 
            txtTo.Location = new Point(28, 132);
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(296, 23);
            txtTo.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(28, 173);
            label3.Name = "label3";
            label3.Size = new Size(60, 15);
            label3.TabIndex = 4;
            label3.Text = "Password:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(28, 204);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(296, 23);
            txtPassword.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(28, 250);
            label4.Name = "label4";
            label4.Size = new Size(49, 15);
            label4.TabIndex = 6;
            label4.Text = "Subject:";
            // 
            // txtSubject
            // 
            txtSubject.Location = new Point(28, 279);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(296, 23);
            txtSubject.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(330, 26);
            label5.Name = "label5";
            label5.Size = new Size(56, 15);
            label5.TabIndex = 8;
            label5.Text = "Message:";
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(330, 56);
            txtMessage.Multiline = true;
            txtMessage.Name = "txtMessage";
            txtMessage.ScrollBars = ScrollBars.Vertical;
            txtMessage.Size = new Size(445, 246);
            txtMessage.TabIndex = 9;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(595, 379);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 10;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(699, 314);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(76, 24);
            btnSend.TabIndex = 11;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // btnAttachments
            // 
            btnAttachments.Location = new Point(617, 314);
            btnAttachments.Name = "btnAttachments";
            btnAttachments.Size = new Size(76, 24);
            btnAttachments.TabIndex = 12;
            btnAttachments.Text = "Attach";
            btnAttachments.UseVisualStyleBackColor = true;
            btnAttachments.Click += btnAttach_Click;
            // 
            // txtAttachments
            // 
            txtAttachments.Location = new Point(28, 315);
            txtAttachments.Name = "txtAttachments";
            txtAttachments.Size = new Size(583, 23);
            txtAttachments.TabIndex = 13;
            txtAttachments.Text = " ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 346);
            Controls.Add(txtAttachments);
            Controls.Add(btnAttachments);
            Controls.Add(btnSend);
            Controls.Add(textBox1);
            Controls.Add(txtMessage);
            Controls.Add(label5);
            Controls.Add(txtSubject);
            Controls.Add(label4);
            Controls.Add(txtPassword);
            Controls.Add(label3);
            Controls.Add(txtTo);
            Controls.Add(txtFrom);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtFrom;
        private TextBox txtTo;
        private Label label3;
        private TextBox txtPassword;
        private Label label4;
        private TextBox txtSubject;
        private Label label5;
        private TextBox txtMessage;
        private TextBox textBox1;
        private Button btnSend;
        private Button btnAttachments;
        private TextBox txtAttachments;
    }
}
