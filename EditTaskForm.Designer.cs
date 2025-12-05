namespace T_taske
{
    partial class EditTaskForm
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
            this.proprity = new System.Windows.Forms.ComboBox();
            this.endTask = new System.Windows.Forms.DateTimePicker();
            this.startTask = new System.Windows.Forms.DateTimePicker();
            this.txtTaskDescription = new System.Windows.Forms.TextBox();
            this.txtTaskName = new System.Windows.Forms.TextBox();
            this.butSaveTask = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.taskname = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // proprity
            // 
            this.proprity.FormattingEnabled = true;
            this.proprity.Items.AddRange(new object[] {
            "عالية",
            "متوسطة",
            "منخفضة"});
            this.proprity.Location = new System.Drawing.Point(174, 310);
            this.proprity.Name = "proprity";
            this.proprity.Size = new System.Drawing.Size(230, 24);
            this.proprity.TabIndex = 24;
            // 
            // endTask
            // 
            this.endTask.Location = new System.Drawing.Point(174, 260);
            this.endTask.Name = "endTask";
            this.endTask.Size = new System.Drawing.Size(230, 23);
            this.endTask.TabIndex = 23;
            // 
            // startTask
            // 
            this.startTask.Location = new System.Drawing.Point(174, 210);
            this.startTask.Name = "startTask";
            this.startTask.Size = new System.Drawing.Size(230, 23);
            this.startTask.TabIndex = 22;
            // 
            // txtTaskDescription
            // 
            this.txtTaskDescription.Location = new System.Drawing.Point(174, 140);
            this.txtTaskDescription.Multiline = true;
            this.txtTaskDescription.Name = "txtTaskDescription";
            this.txtTaskDescription.Size = new System.Drawing.Size(230, 50);
            this.txtTaskDescription.TabIndex = 21;
            // 
            // txtTaskName
            // 
            this.txtTaskName.Location = new System.Drawing.Point(174, 80);
            this.txtTaskName.Multiline = true;
            this.txtTaskName.Name = "txtTaskName";
            this.txtTaskName.Size = new System.Drawing.Size(230, 29);
            this.txtTaskName.TabIndex = 20;
            // 
            // butSaveTask
            // 
            this.butSaveTask.BackColor = System.Drawing.Color.LightSeaGreen;
            this.butSaveTask.Location = new System.Drawing.Point(44, 389);
            this.butSaveTask.Name = "butSaveTask";
            this.butSaveTask.Size = new System.Drawing.Size(174, 43);
            this.butSaveTask.TabIndex = 18;
            this.butSaveTask.Text = "حفظ";
            this.butSaveTask.UseVisualStyleBackColor = false;
            this.butSaveTask.Click += new System.EventHandler(this.butSaveTask_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(40, 310);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(75, 21);
            this.label6.TabIndex = 17;
            this.label6.Text = "الاولوية:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(40, 260);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(113, 21);
            this.label5.TabIndex = 16;
            this.label5.Text = "تاريخ الانتهاء:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(40, 210);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(110, 21);
            this.label4.TabIndex = 15;
            this.label4.Text = "تاريخ البداية:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(40, 140);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(118, 21);
            this.label3.TabIndex = 14;
            this.label3.Text = "وصف المهمه:";
            // 
            // taskname
            // 
            this.taskname.AutoSize = true;
            this.taskname.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.taskname.Location = new System.Drawing.Point(40, 80);
            this.taskname.Name = "taskname";
            this.taskname.Size = new System.Drawing.Size(112, 21);
            this.taskname.TabIndex = 13;
            this.taskname.Text = "اسم المهمه:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(161, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(144, 29);
            this.label1.TabIndex = 25;
            this.label1.Text = "تعديل مهمه";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.LightSeaGreen;
            this.button1.Location = new System.Drawing.Point(245, 389);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(174, 43);
            this.button1.TabIndex = 26;
            this.button1.Text = "رجوع";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // EditTaskForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.ClientSize = new System.Drawing.Size(450, 543);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.proprity);
            this.Controls.Add(this.endTask);
            this.Controls.Add(this.startTask);
            this.Controls.Add(this.txtTaskDescription);
            this.Controls.Add(this.txtTaskName);
            this.Controls.Add(this.butSaveTask);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.taskname);
            this.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "EditTaskForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "تعديل مهمه";
            this.Load += new System.EventHandler(this.EditTaskForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox proprity;
        private System.Windows.Forms.DateTimePicker endTask;
        private System.Windows.Forms.DateTimePicker startTask;
        private System.Windows.Forms.TextBox txtTaskDescription;
        private System.Windows.Forms.TextBox txtTaskName;
        private System.Windows.Forms.Button butSaveTask;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label taskname;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
    }
}