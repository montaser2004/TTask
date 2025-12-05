namespace T_taske
{
    partial class ViewAllTaskForm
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
            this.dataGridTasks = new System.Windows.Forms.DataGridView();
            this.creatNewTask = new System.Windows.Forms.Button();
            this.buttonEditTask_Click = new System.Windows.Forms.Button();
            this.ChangPassowrd = new System.Windows.Forms.Button();
            this.delet = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridTasks)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(255, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(148, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "جميع المهام";
            // 
            // dataGridTasks
            // 
            this.dataGridTasks.AllowUserToAddRows = false;
            this.dataGridTasks.AllowUserToOrderColumns = true;
            this.dataGridTasks.BackgroundColor = System.Drawing.Color.White;
            this.dataGridTasks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridTasks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridTasks.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dataGridTasks.Location = new System.Drawing.Point(53, 101);
            this.dataGridTasks.Name = "dataGridTasks";
            this.dataGridTasks.RowHeadersWidth = 51;
            this.dataGridTasks.Size = new System.Drawing.Size(571, 221);
            this.dataGridTasks.TabIndex = 1;
            this.dataGridTasks.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridTasks_CellContentClick);
            // 
            // creatNewTask
            // 
            this.creatNewTask.BackColor = System.Drawing.Color.LightSeaGreen;
            this.creatNewTask.Location = new System.Drawing.Point(21, 371);
            this.creatNewTask.Name = "creatNewTask";
            this.creatNewTask.Size = new System.Drawing.Size(150, 30);
            this.creatNewTask.TabIndex = 2;
            this.creatNewTask.Text = "إنشاء مهمه جديدة";
            this.creatNewTask.UseVisualStyleBackColor = false;
            this.creatNewTask.Click += new System.EventHandler(this.creatNewTask_Click);
            // 
            // buttonEditTask_Click
            // 
            this.buttonEditTask_Click.BackColor = System.Drawing.Color.LightSeaGreen;
            this.buttonEditTask_Click.Location = new System.Drawing.Point(207, 371);
            this.buttonEditTask_Click.Name = "buttonEditTask_Click";
            this.buttonEditTask_Click.Size = new System.Drawing.Size(119, 30);
            this.buttonEditTask_Click.TabIndex = 3;
            this.buttonEditTask_Click.Text = "تعديل";
            this.buttonEditTask_Click.UseVisualStyleBackColor = false;
            this.buttonEditTask_Click.Click += new System.EventHandler(this.buttonEditTask_Click_Click);
            // 
            // ChangPassowrd
            // 
            this.ChangPassowrd.BackColor = System.Drawing.Color.LightSeaGreen;
            this.ChangPassowrd.Location = new System.Drawing.Point(487, 371);
            this.ChangPassowrd.Name = "ChangPassowrd";
            this.ChangPassowrd.Size = new System.Drawing.Size(150, 30);
            this.ChangPassowrd.TabIndex = 4;
            this.ChangPassowrd.Text = "تغيير كلمة المرور";
            this.ChangPassowrd.UseVisualStyleBackColor = false;
            this.ChangPassowrd.Click += new System.EventHandler(this.ChangPassowrd_Click);
            // 
            // delet
            // 
            this.delet.BackColor = System.Drawing.Color.LightSeaGreen;
            this.delet.Location = new System.Drawing.Point(347, 371);
            this.delet.Name = "delet";
            this.delet.Size = new System.Drawing.Size(121, 30);
            this.delet.TabIndex = 5;
            this.delet.Text = "حذف";
            this.delet.UseVisualStyleBackColor = false;
            this.delet.Click += new System.EventHandler(this.delet_Click);
            // 
            // ViewAllTaskForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.ClientSize = new System.Drawing.Size(672, 450);
            this.Controls.Add(this.delet);
            this.Controls.Add(this.ChangPassowrd);
            this.Controls.Add(this.buttonEditTask_Click);
            this.Controls.Add(this.creatNewTask);
            this.Controls.Add(this.dataGridTasks);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "ViewAllTaskForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "عرض جميع المهام";
            this.Load += new System.EventHandler(this.ViewAllTaskForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridTasks)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridTasks;
        private System.Windows.Forms.Button creatNewTask;
        private System.Windows.Forms.Button buttonEditTask_Click;
        private System.Windows.Forms.Button ChangPassowrd;
        private System.Windows.Forms.Button delet;
    }
}