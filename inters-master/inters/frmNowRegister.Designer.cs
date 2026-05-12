namespace inters
{
    partial class frmNowRegister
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNowRegister));
            txtuser = new TextBox();
            txtpassword = new TextBox();
            btnlogin = new Button();
            checkBox1 = new CheckBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // txtuser
            // 
            txtuser.Location = new Point(155, 201);
            txtuser.Name = "txtuser";
            txtuser.PlaceholderText = "Username:";
            txtuser.Size = new Size(444, 23);
            txtuser.TabIndex = 0;
            txtuser.TextChanged += txtuser_TextChanged;
            // 
            // txtpassword
            // 
            txtpassword.Location = new Point(155, 249);
            txtpassword.Name = "txtpassword";
            txtpassword.PasswordChar = 'c';
            txtpassword.PlaceholderText = "Password:";
            txtpassword.Size = new Size(444, 23);
            txtpassword.TabIndex = 1;
            txtpassword.UseSystemPasswordChar = true;
            txtpassword.TextChanged += txtpassword_TextChanged;
            // 
            // btnlogin
            // 
            btnlogin.Location = new Point(263, 299);
            btnlogin.Name = "btnlogin";
            btnlogin.Size = new Size(210, 66);
            btnlogin.TabIndex = 2;
            btnlogin.Text = "LOG IN";
            btnlogin.UseVisualStyleBackColor = true;
            btnlogin.Click += btnlogin_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(524, 324);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(15, 14);
            checkBox1.TabIndex = 3;
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(545, 325);
            label1.Name = "label1";
            label1.Size = new Size(89, 15);
            label1.TabIndex = 4;
            label1.Text = "Show Password";
            // 
            // frmNowRegister
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(checkBox1);
            Controls.Add(btnlogin);
            Controls.Add(txtpassword);
            Controls.Add(txtuser);
            Name = "frmNowRegister";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtuser;
        private TextBox txtpassword;
        private Button btnlogin;
        private CheckBox checkBox1;
        private Label label1;
    }
}
