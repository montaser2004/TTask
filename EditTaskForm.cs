using T_taske.Models;
using System;
using System.Linq;
using System.Windows.Forms;
using System.Data.Entity;

namespace T_taske
{
    public partial class EditTaskForm : Form
    {
        // 1. خاصية لتخزين ID المهمة المراد تعديلها
        private int _taskIdToEdit;

        // 2. دالة الإنشاء التي تستقبل الـ ID 
        public EditTaskForm(int taskId)
        {
            InitializeComponent();

            _taskIdToEdit = taskId;

            // جلب البيانات مباشرة عند إنشاء الواجهة
            LoadTaskData();
        }
        // 3. دالة جلب بيانات المهمة
        private void LoadTaskData()
        {

            if (_taskIdToEdit <= 0)
            {
                MessageBox.Show("لم يتم تحديد مهمة صحيحة للتعديل.", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            try
            {
                using (var dbContext = new DbContextApp())
                {
                    // البحث عن المهمة  
                    var taskToEdit = dbContext.Tasks.Find(_taskIdToEdit);

                    if (taskToEdit != null)
                    {
                        // تعبئة عناصر التحكم بالبيانات الحالية
                        txtTaskName.Text = taskToEdit.taskName;
                        txtTaskDescription.Text = taskToEdit.decTask;
                        startTask.Value = taskToEdit.startTask;
                        endTask.Value = taskToEdit.endTask;
                        proprity.Text = taskToEdit.proprity;
                    }
                    else
                    {
                        MessageBox.Show("المهمة المطلوبة للتعديل غير موجودة.", "خطأ",
                           MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء جلب بيانات المهمة: {ex.Message}", "خطأ في قاعدة البيانات",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        // 4. زر الحفظ 
        private void butSaveTask_Click(object sender, EventArgs e)
        {
            if (_taskIdToEdit <= 0)
            {
                MessageBox.Show("خطأ: المهمة غير محددة للتعديل.", "خطأ", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // إسناد القيم المدخلة الجديدة من الواجهة
            string name = txtTaskName.Text.Trim();
            string description = txtTaskDescription.Text.Trim();
            DateTime startDate = startTask.Value;
            DateTime endDate = endTask.Value;
            string priority = proprity.Text;

            // التحقق من منطقية التواريخ
            if (startDate > endDate)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون قبل أو يساوي تاريخ الانتهاء.", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var dbContext = new DbContextApp())
                {
                    // جلب الكائن الأصلي المراد تعديله
                    var taskToUpdate = dbContext.Tasks.Find(_taskIdToEdit);

                    if (taskToUpdate != null)
                    {
                        // تحديث خصائص الكائن
                        taskToUpdate.taskName = name;
                        taskToUpdate.decTask = description;
                        taskToUpdate.startTask = startDate;
                        taskToUpdate.endTask = endDate;
                        taskToUpdate.proprity = priority;

                        // حفظ التغييرات في قاعدة البيانات
                        dbContext.SaveChanges();

                        MessageBox.Show("تم تحديث المهمة بنجاح!", "نجاح",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء تحديث المهمة: {ex.Message}", "خطأ في قاعدة البيانات",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void EditTaskForm_Load(object sender, EventArgs e)
        {

        }
        
        // 5. زر الرجوع

        private void button1_Click(object sender, EventArgs e)
        {
            ViewAllTaskForm view = new ViewAllTaskForm();
            view.Show();
            this.Hide();
        }
    }
}