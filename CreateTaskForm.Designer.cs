namespace T_taske
{
    partial class CreateTaskForm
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
            this.taskname = new System.Windows.Forms.Label();
            this.decribTask = new System.Windows.Forms.Label();
            this.startDate = new System.Windows.Forms.Label();
            this.endDate = new System.Windows.Forms.Label();
            this.propirty = new System.Windows.Forms.Label();
            this.butCreateTask = new System.Windows.Forms.Button();
            this.txtTaskName = new System.Windows.Forms.TextBox();
            this.taskDescriptions = new System.Windows.Forms.TextBox();
            this.txtStartDate = new System.Windows.Forms.DateTimePicker();
            this.txtEndDate = new System.Windows.Forms.DateTimePicker();
            this.txtProprity = new System.Windows.Forms.ComboBox();
            this.retu = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(161, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(140, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "إنشاء مهمه";
            // 
            // taskname
            // 
            this.taskname.AutoSize = true;
            this.taskname.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.taskname.Location = new System.Drawing.Point(40, 80);
            this.taskname.Name = "taskname";
            this.taskname.Size = new System.Drawing.Size(102, 21);
            this.taskname.TabIndex = 1;
            this.taskname.Text = "اسم المهمه:";
            // 
            // decribTask
            // 
            this.decribTask.AutoSize = true;
            this.decribTask.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.decribTask.Location = new System.Drawing.Point(40, 140);
            this.decribTask.Name = "decribTask";
            this.decribTask.Size = new System.Drawing.Size(104, 21);
            this.decribTask.TabIndex = 2;
            this.decribTask.Text = "وصف المهمه:";
            // 
            // startDate
            // 
            this.startDate.AutoSize = true;
            this.startDate.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.startDate.Location = new System.Drawing.Point(40, 210);
            this.startDate.Name = "startDate";
            this.startDate.Size = new System.Drawing.Size(97, 21);
            this.startDate.TabIndex = 3;
            this.startDate.Text = "تاريخ البداية:";
            // 
            // endDate
            // 
            this.endDate.AutoSize = true;
            this.endDate.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.endDate.Location = new System.Drawing.Point(40, 260);
            this.endDate.Name = "endDate";
            this.endDate.Size = new System.Drawing.Size(99, 21);
            this.endDate.TabIndex = 4;
            this.endDate.Text = "تاريخ الانتهاء:";
            // 
            // propirty
            // 
            this.propirty.AutoSize = true;
            this.propirty.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.propirty.Location = new System.Drawing.Point(40, 310);
            this.propirty.Name = "propirty";
            this.propirty.Size = new System.Drawing.Size(65, 21);
            this.propirty.TabIndex = 5;
            this.propirty.Text = "الاولوية:";
            // 
            // butCreateTask
            // 
            this.butCreateTask.BackColor = System.Drawing.Color.LightSeaGreen;
            this.butCreateTask.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butCreateTask.Location = new System.Drawing.Point(55, 380);
            this.butCreateTask.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.butCreateTask.Name = "butCreateTask";
            this.butCreateTask.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.butCreateTask.Size = new System.Drawing.Size(171, 38);
            this.butCreateTask.TabIndex = 6;
            this.butCreateTask.Text = "إنشاء";
            this.butCreateTask.UseVisualStyleBackColor = false;
            this.butCreateTask.Click += new System.EventHandler(this.butCreateTask_Click);
            // 
            // txtTaskName
            // 
            this.txtTaskName.BackColor = System.Drawing.Color.White;
            this.txtTaskName.Location = new System.Drawing.Point(149, 80);
            this.txtTaskName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTaskName.Multiline = true;
            this.txtTaskName.Name = "txtTaskName";
            this.txtTaskName.Size = new System.Drawing.Size(230, 29);
            this.txtTaskName.TabIndex = 8;
            // 
            // taskDescriptions
            // 
            this.taskDescriptions.Location = new System.Drawing.Point(149, 140);
            this.taskDescriptions.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.taskDescriptions.Multiline = true;
            this.taskDescriptions.Name = "taskDescriptions";
            this.taskDescriptions.Size = new System.Drawing.Size(230, 50);
            this.taskDescriptions.TabIndex = 9;
            // 
            // txtStartDate
            // 
            this.txtStartDate.Location = new System.Drawing.Point(149, 210);
            this.txtStartDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtStartDate.Name = "txtStartDate";
            this.txtStartDate.Size = new System.Drawing.Size(230, 24);
            this.txtStartDate.TabIndex = 10;
            // 
            // txtEndDate
            // 
            this.txtEndDate.Location = new System.Drawing.Point(149, 260);
            this.txtEndDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtEndDate.Name = "txtEndDate";
            this.txtEndDate.Size = new System.Drawing.Size(230, 24);
            this.txtEndDate.TabIndex = 11;
            // 
            // txtProprity
            // 
            this.txtProprity.FormattingEnabled = true;
            this.txtProprity.Items.AddRange(new object[] {
            "عالية",
            "متوسطة",
            "منخفضة"});
            this.txtProprity.Location = new System.Drawing.Point(149, 310);
            this.txtProprity.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtProprity.Name = "txtProprity";
            this.txtProprity.Size = new System.Drawing.Size(230, 24);
            this.txtProprity.TabIndex = 12;
            // 
            // retu
            // 
            this.retu.BackColor = System.Drawing.Color.LightSeaGreen;
            this.retu.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.retu.Location = new System.Drawing.Point(262, 380);
            this.retu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.retu.Name = "retu";
            this.retu.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.retu.Size = new System.Drawing.Size(159, 38);
            this.retu.TabIndex = 13;
            this.retu.Text = "رجوع";
            this.retu.UseVisualStyleBackColor = false;
            this.retu.Click += new System.EventHandler(this.retu_Click);
            // 
            // CreateTaskForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.ClientSize = new System.Drawing.Size(450, 462);
            this.Controls.Add(this.retu);
            this.Controls.Add(this.txtProprity);
            this.Controls.Add(this.txtEndDate);
            this.Controls.Add(this.txtStartDate);
            this.Controls.Add(this.taskDescriptions);
            this.Controls.Add(this.txtTaskName);
            this.Controls.Add(this.butCreateTask);
            this.Controls.Add(this.propirty);
            this.Controls.Add(this.endDate);
            this.Controls.Add(this.startDate);
            this.Controls.Add(this.decribTask);
            this.Controls.Add(this.taskname);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "CreateTaskForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = " ";
            this.Load += new System.EventHandler(this.CreateTaskForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label taskname;
        private System.Windows.Forms.Label decribTask;
        private System.Windows.Forms.Label startDate;
        private System.Windows.Forms.Label endDate;
        private System.Windows.Forms.Label propirty;
        private System.Windows.Forms.Button butCreateTask;
        private System.Windows.Forms.TextBox txtTaskName;
        private System.Windows.Forms.TextBox taskDescriptions;
        private System.Windows.Forms.DateTimePicker txtStartDate;
        private System.Windows.Forms.DateTimePicker txtEndDate;
        private System.Windows.Forms.ComboBox txtProprity;
        private System.Windows.Forms.Button retu;
    }
}