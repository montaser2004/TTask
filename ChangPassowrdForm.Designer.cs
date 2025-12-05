namespace T_taske
{
    partial class ChangPassowrdForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.saveNewPassowrd = new System.Windows.Forms.Button();
            this.passLater = new System.Windows.Forms.TextBox();
            this.newPassowrd = new System.Windows.Forms.TextBox();
            this.agenNewPassowrd = new System.Windows.Forms.TextBox();
            this.returen = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(92, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(154, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "تغير كلمة المرور";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(25, 67);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(146, 21);
            this.label2.TabIndex = 1;
            this.label2.Text = "كلمة المرور الحالية:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(28, 115);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(143, 21);
            this.label3.TabIndex = 2;
            this.label3.Text = "كلمة المرور الجديد:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(25, 173);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(137, 21);
            this.label4.TabIndex = 3;
            this.label4.Text = "تاكيد كلمة المرور :";
            // 
            // saveNewPassowrd
            // 
            this.saveNewPassowrd.BackColor = System.Drawing.Color.LightSeaGreen;
            this.saveNewPassowrd.Location = new System.Drawing.Point(50, 227);
            this.saveNewPassowrd.Name = "saveNewPassowrd";
            this.saveNewPassowrd.Size = new System.Drawing.Size(112, 38);
            this.saveNewPassowrd.TabIndex = 6;
            this.saveNewPassowrd.Text = "حفظ";
            this.saveNewPassowrd.UseVisualStyleBackColor = false;
            this.saveNewPassowrd.Click += new System.EventHandler(this.saveNewPassowrd_Click);
            // 
            // passLater
            // 
            this.passLater.Location = new System.Drawing.Point(171, 64);
            this.passLater.Multiline = true;
            this.passLater.Name = "passLater";
            this.passLater.PasswordChar = '*';
            this.passLater.Size = new System.Drawing.Size(146, 24);
            this.passLater.TabIndex = 5;
            // 
            // newPassowrd
            // 
            this.newPassowrd.Location = new System.Drawing.Point(171, 115);
            this.newPassowrd.Multiline = true;
            this.newPassowrd.Name = "newPassowrd";
            this.newPassowrd.PasswordChar = '*';
            this.newPassowrd.Size = new System.Drawing.Size(146, 23);
            this.newPassowrd.TabIndex = 6;
            // 
            // agenNewPassowrd
            // 
            this.agenNewPassowrd.Location = new System.Drawing.Point(171, 167);
            this.agenNewPassowrd.Multiline = true;
            this.agenNewPassowrd.Name = "agenNewPassowrd";
            this.agenNewPassowrd.PasswordChar = '*';
            this.agenNewPassowrd.Size = new System.Drawing.Size(146, 23);
            this.agenNewPassowrd.TabIndex = 7;
            // 
            // returen
            // 
            this.returen.BackColor = System.Drawing.Color.LightSeaGreen;
            this.returen.Location = new System.Drawing.Point(205, 227);
            this.returen.Name = "returen";
            this.returen.Size = new System.Drawing.Size(112, 38);
            this.returen.TabIndex = 9;
            this.returen.Text = "رجوع";
            this.returen.UseVisualStyleBackColor = false;
            this.returen.Click += new System.EventHandler(this.returen_Click);
            // 
            // ChangPassowrdForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.ClientSize = new System.Drawing.Size(344, 321);
            this.Controls.Add(this.returen);
            this.Controls.Add(this.agenNewPassowrd);
            this.Controls.Add(this.newPassowrd);
            this.Controls.Add(this.passLater);
            this.Controls.Add(this.saveNewPassowrd);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "ChangPassowrdForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "تغيير كلمة المرور";
            this.Load += new System.EventHandler(this.ChangPassowrdForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button saveNewPassowrd;
        private System.Windows.Forms.TextBox passLater;
        private System.Windows.Forms.TextBox newPassowrd;
        private System.Windows.Forms.TextBox agenNewPassowrd;
        private System.Windows.Forms.Button returen;
    }
}