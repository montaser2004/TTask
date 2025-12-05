using System;
using T_taske.Models;
using System.Linq;
using System.Windows.Forms;
using System.Data.Entity; 
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;


namespace T_taske
{
    public partial class ViewAllTaskForm : Form
    {
        public ViewAllTaskForm()
        {
            InitializeComponent();
        }

        private void ViewAllTaskForm_Load(object sender, EventArgs e)
        {
            // عند تحميل الصفحة،  نعرض مهام المستخدم الحالي
            LoadUserTasks();
        }
        public void LoadUserTasks()
        {
            // التحقق للتأكد من وجود مستخدم مسجل دخوله
            if (GlobalUser.CurrentUserID == 0)
            {
                MessageBox.Show("يرجى تسجيل الدخول أولاً.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
              
                return;
            }

            try
            {
                using (var dbContext = new DbContextApp())
                {
                    int currentUserId = GlobalUser.CurrentUserID;

                    //جلب جميع المهام المرتبطة بالمستخدم
                    var tasksList = dbContext.Tasks
                                            .Where(t => t.userId == currentUserId)
                                            .Select(t => new
                                            {
                                                ID = t.taskId,
                                                الاسم = t.taskName,
                                                الوصف = t.decTask,
                                                بداية_المهمة = t.startTask,
                                                نهاية_المهمة = t.endTask,
                                                الأولوية = t.proprity
                                            })
                                            .ToList();

                    // ربط البيانات بالـ DataGridView
                    dataGridTasks.DataSource = tasksList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ في جلب المهام: {ex.Message}", "خطأ في قاعدة البيانات",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void creatNewTask_Click(object sender, EventArgs e)
        {
            CreateTaskForm newTask = new CreateTaskForm();
            newTask.Show();

        }

        private void buttonEditTask_Click_Click(object sender, EventArgs e)
        {
            // 1. التحقق أولاً من تحديد صف في الجدول
            if (dataGridTasks.SelectedRows.Count > 0)
            {
                // 2. الحصول على ID المهمة من الصف المحدد
                int selectedTaskId = Convert.ToInt32(dataGridTasks.SelectedRows[0].Cells["ID"].Value);

                // 3. إنشاء نموذج التعديل وتمرير الـ ID إليه
                EditTaskForm editTask = new EditTaskForm(selectedTaskId);
                editTask.Show(); // استخدام ShowDialog لضمان تحديث القائمة عند الإغلاق

                // 4. إعادة تحميل قائمة المهام بعد إغلاق نموذج التعديل
                LoadUserTasks();
            }
            else
            {
                MessageBox.Show("الرجاء تحديد مهمة من الجدول لتعديلها.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ChangPassowrd_Click(object sender, EventArgs e)
        {
            ChangPassowrdForm chang = new ChangPassowrdForm();
            chang.Show();
            
        }

        private void delet_Click(object sender, EventArgs e)
        {
                // 1. التحقق من تحديد صف
                if (dataGridTasks.SelectedRows.Count > 0)
                {
                    // 2. الحصول على ID المهمة من الصف المحدد
                    int selectedTaskId = Convert.ToInt32(dataGridTasks.SelectedRows[0].Cells["ID"].Value);

                    // 3. تأكيد عملية الحذف من المستخدم
                    DialogResult confirmResult = MessageBox.Show(
                        "هل أنت متأكد من أنك تريد حذف هذه المهمة؟",
                        "تأكيد الحذف",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (confirmResult == DialogResult.Yes)
                    {
                        try
                        {
                            using (var dbContext = new DbContextApp())
                            {
                                // أ. العثور على المهمة في قاعدة البيانات باستخدام الـ ID
                                var taskToDelete = dbContext.Tasks.Find(selectedTaskId);

                                if (taskToDelete != null)
                                {
                                    // ب. إزالة المهمة  
                                    dbContext.Tasks.Remove(taskToDelete);

                                    // ج. حفظ التغييرات في قاعدة البيانات
                                    dbContext.SaveChanges();

                                    MessageBox.Show("تم حذف المهمة بنجاح.", "نجاح",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                                }
                                else
                                {
                                    MessageBox.Show("لم يتم العثور على المهمة في قاعدة البيانات.", "خطأ",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"حدث خطأ في الحذف: {ex.Message}", "خطأ في قاعدة البيانات",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("الرجاء تحديد مهمة من الجدول لحذفها.", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            
        }

        private void dataGridTasks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {


        }

      
    }
}
