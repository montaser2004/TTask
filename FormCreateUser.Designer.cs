namespace T_taske
{
    partial class FormCreateUser
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelAddressCU = new System.Windows.Forms.Label();
            this.UserName = new System.Windows.Forms.Label();
            this.UserEmail = new System.Windows.Forms.Label();
            this.userPassword1 = new System.Windows.Forms.Label();
            this.userPassowrd2 = new System.Windows.Forms.Label();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.txtUserEmail = new System.Windows.Forms.TextBox();
            this.txtPassord1 = new System.Windows.Forms.TextBox();
            this.txtPassord2 = new System.Windows.Forms.TextBox();
            this.buttonCreateUser = new System.Windows.Forms.Button();
            this.goLoginForm = new System.Windows.Forms.LinkLabel();
            this.SuspendLayout();
            // 
            // labelAddressCU
            // 
            this.labelAddressCU.AutoSize = true;
            this.labelAddressCU.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAddressCU.Location = new System.Drawing.Point(126, 40);
            this.labelAddressCU.Name = "labelAddressCU";
            this.labelAddressCU.Size = new System.Drawing.Size(178, 29);
            this.labelAddressCU.TabIndex = 0;
            this.labelAddressCU.Text = "إنشاء مستخدم";
            // 
            // UserName
            // 
            this.UserName.AutoSize = true;
            this.UserName.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UserName.Location = new System.Drawing.Point(40, 100);
            this.UserName.Name = "UserName";
            this.UserName.Size = new System.Drawing.Size(150, 24);
            this.UserName.TabIndex = 1;
            this.UserName.Text = "اسم المستخدم:";
            // 
            // UserEmail
            // 
            this.UserEmail.AutoSize = true;
            this.UserEmail.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UserEmail.Location = new System.Drawing.Point(40, 168);
            this.UserEmail.Name = "UserEmail";
            this.UserEmail.Size = new System.Drawing.Size(142, 24);
            this.UserEmail.TabIndex = 2;
            this.UserEmail.Text = "البريد الاكتروني:";
            // 
            // userPassword1
            // 
            this.userPassword1.AutoSize = true;
            this.userPassword1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.userPassword1.Location = new System.Drawing.Point(40, 229);
            this.userPassword1.Name = "userPassword1";
            this.userPassword1.Size = new System.Drawing.Size(109, 24);
            this.userPassword1.TabIndex = 3;
            this.userPassword1.Text = "كلمة المرور:";
            // 
            // userPassowrd2
            // 
            this.userPassowrd2.AutoSize = true;
            this.userPassowrd2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.userPassowrd2.Location = new System.Drawing.Point(40, 291);
            this.userPassowrd2.Name = "userPassowrd2";
            this.userPassowrd2.Size = new System.Drawing.Size(155, 24);
            this.userPassowrd2.TabIndex = 4;
            this.userPassowrd2.Text = "تاكيد كلمة المرور:";
            // 
            // txtUserName
            // 
            this.txtUserName.Location = new System.Drawing.Point(198, 100);
            this.txtUserName.Multiline = true;
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(195, 30);
            this.txtUserName.TabIndex = 5;
            // 
            // txtUserEmail
            // 
            this.txtUserEmail.Location = new System.Drawing.Point(198, 168);
            this.txtUserEmail.Multiline = true;
            this.txtUserEmail.Name = "txtUserEmail";
            this.txtUserEmail.Size = new System.Drawing.Size(195, 30);
            this.txtUserEmail.TabIndex = 6;
            // 
            // txtPassord1
            // 
            this.txtPassord1.Location = new System.Drawing.Point(198, 229);
            this.txtPassord1.Multiline = true;
            this.txtPassord1.Name = "txtPassord1";
            this.txtPassord1.PasswordChar = '*';
            this.txtPassord1.Size = new System.Drawing.Size(195, 30);
            this.txtPassord1.TabIndex = 7;
            // 
            // txtPassord2
            // 
            this.txtPassord2.Location = new System.Drawing.Point(198, 290);
            this.txtPassord2.Multiline = true;
            this.txtPassord2.Name = "txtPassord2";
            this.txtPassord2.PasswordChar = '*';
            this.txtPassord2.Size = new System.Drawing.Size(195, 30);
            this.txtPassord2.TabIndex = 8;
            // 
            // buttonCreateUser
            // 
            this.buttonCreateUser.BackColor = System.Drawing.Color.LightSeaGreen;
            this.buttonCreateUser.Location = new System.Drawing.Point(56, 342);
            this.buttonCreateUser.Name = "buttonCreateUser";
            this.buttonCreateUser.Size = new System.Drawing.Size(323, 30);
            this.buttonCreateUser.TabIndex = 9;
            this.buttonCreateUser.Text = "تسجيل";
            this.buttonCreateUser.UseVisualStyleBackColor = false;
            this.buttonCreateUser.Click += new System.EventHandler(this.buttonCreateUser_Click);
            // 
            // goLoginForm
            // 
            this.goLoginForm.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.goLoginForm.AutoSize = true;
            this.goLoginForm.LinkColor = System.Drawing.Color.Black;
            this.goLoginForm.Location = new System.Drawing.Point(130, 386);
            this.goLoginForm.Name = "goLoginForm";
            this.goLoginForm.Size = new System.Drawing.Size(174, 17);
            this.goLoginForm.TabIndex = 10;
            this.goLoginForm.TabStop = true;
            this.goLoginForm.Text = "إذا لديك حساب سجل هنا";
            this.goLoginForm.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.goLoginForm_LinkClicked);
            // 
            // FormCreateUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.ClientSize = new System.Drawing.Size(429, 431);
            this.Controls.Add(this.goLoginForm);
            this.Controls.Add(this.buttonCreateUser);
            this.Controls.Add(this.txtPassord2);
            this.Controls.Add(this.txtPassord1);
            this.Controls.Add(this.txtUserEmail);
            this.Controls.Add(this.txtUserName);
            this.Controls.Add(this.userPassowrd2);
            this.Controls.Add(this.userPassword1);
            this.Controls.Add(this.UserEmail);
            this.Controls.Add(this.UserName);
            this.Controls.Add(this.labelAddressCU);
            this.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FormCreateUser";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = " إنشاء مستخدم جديد";
            this.Load += new System.EventHandler(this.FormCreateUser_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelAddressCU;
        private System.Windows.Forms.Label UserName;
        private System.Windows.Forms.Label UserEmail;
        private System.Windows.Forms.Label userPassword1;
        private System.Windows.Forms.Label userPassowrd2;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.TextBox txtUserEmail;
        private System.Windows.Forms.TextBox txtPassord1;
        private System.Windows.Forms.TextBox txtPassord2;
        private System.Windows.Forms.Button buttonCreateUser;
        private System.Windows.Forms.LinkLabel goLoginForm;
    }
}

