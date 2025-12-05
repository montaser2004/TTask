using T_taske.Models;
using System;
using System.Linq;
using System.Windows.Forms;
using System.Data.Entity;

namespace T_taske
{
    public partial class CreateTaskForm : Form
    {
        public CreateTaskForm()
        {
            InitializeComponent();

            txtProprity.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtProprity.AutoCompleteSource = AutoCompleteSource.ListItems;
        }

        private void butCreateTask_Click(object sender, EventArgs e)
        {
            // 1. إسناد القيم المدخلة 
            string taskName = txtTaskName.Text.Trim();
            string taskDescription = taskDescriptions.Text.Trim();
            DateTime startDate = txtStartDate.Value;
            DateTime endDate = txtEndDate.Value;
            string priority = txtProprity.SelectedItem?.ToString();

            // 2. التحقق من الحقول الأساسية
            if (string.IsNullOrEmpty(taskName))
            {
                MessageBox.Show("الرجاء إدخال اسم المهمة.", "خطأ في الإدخال",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                taskname.Focus();
                return;
            }

            // 3. التحقق من التواريخ
            if (endDate < startDate)
            {
                MessageBox.Show("تاريخ الانتهاء يجب أن يكون بعد تاريخ البداية.", "خطأ في التاريخ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 4. التأكد من أن المستخدم مسجل دخوله
            if (GlobalUser.CurrentUserID == 0)
            {
                MessageBox.Show("لا يمكن إنشاء مهمة بدون تسجيل الدخول. يرجى إعادة تسجيل الدخول.", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 5.  الاتصال بقاعدة البيانات والإضافة (Entity Framework)
            try
            {
                using (var dbContext = new DbContextApp())
                {
                    // إنشاء كائن الكيان "task"
                    var newTask = new task
                    {
                        taskName = taskName,
                        decTask = taskDescription,
                        startTask = startDate,
                        endTask = endDate,
                        // تعيين قيمة افتراضية إذا لم يتم اختيار أولوية
                        proprity = priority ?? "غير محددة",
                        // ربط المهمة بالمستخدم الحالي   
                        userId = GlobalUser.CurrentUserID
                    };

                    dbContext.Tasks.Add(newTask);
                    dbContext.SaveChanges();

                    MessageBox.Show("تم إنشاء المهمة بنجاح!", "نجاح",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // إغلاق الواجهة بعد نجاح الإضافة.
                    txtTaskName.Clear();
                    taskDescriptions.Clear();
                    this.Close();
                    //الرجوع مباشره إلى واجهه عرض المهام
                    ViewAllTaskForm view = new ViewAllTaskForm();
                    view.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء حفظ المهمة: {ex.Message}", "خطأ في قاعدة البيانات",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CreateTaskForm_Load(object sender, EventArgs e)
        {
            txtTaskName.Focus();
        }

        private void retu_Click(object sender, EventArgs e)
        {
                // الرجوع الى المهام السابقة
            this.Close();
            ViewAllTaskForm view = new ViewAllTaskForm();
            view.Show();
        }
    }
}