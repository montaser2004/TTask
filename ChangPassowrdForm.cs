using System;
using T_taske.Models;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;

namespace T_taske
{
    public partial class ChangPassowrdForm : Form
    {
        public ChangPassowrdForm()
        {
            InitializeComponent();
        }


        

        private void ChangPassowrdForm_Load(object sender, EventArgs e)
        {
            //اول ما تتحمل الصفحة المؤشر يكون مباشره على حقل كلمه مرور الحاليه
            passLater.Focus();
        }

        private void saveNewPassowrd_Click(object sender, EventArgs e)
        {
            // 1. التأكد من تسجيل دخول المستخدم _ يوجد مستخدم يستخدم النظام
            if (GlobalUser.CurrentUserID == 0)
            {
                MessageBox.Show(" يرجى تسجيل الدخول .", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            // 2. إسناد القيم
            string currentPassword = passLater.Text;
            string newPassword = newPassowrd.Text;
            string confirmPassword = agenNewPassowrd.Text;

            // 3. التحقق من الحقول الفارغة
            if (string.IsNullOrEmpty(currentPassword) || string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("الرجاء ملء جميع الحقول.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 4. التحقق من تطابق كلمة المرور الجديدة والتأكيد
            if (newPassword != confirmPassword)
            {
                MessageBox.Show("كلمتا المرور الجديدتان غير متطابقتين.", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                agenNewPassowrd.Focus();
                return;
            }

            // 5. التحقق من قوة كلمة المرور 
            if (newPassword.Length < 6)
            {
                MessageBox.Show("يجب أن تكون كلمة المرور  6 أحرف على الأقل.", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                newPassowrd.Focus();
                return;
            }

            // 6.  الاتصال والتحديث في قاعدة البيانات
            try
            {
                //إنشاء اتصال 
                using (var dbContext = new DbContextApp())
                {
                    // أ. جلب بيانات المستخدم الحالي
                    var user = dbContext.Users.Find(GlobalUser.CurrentUserID);

                    if (user == null)
                    {
                        MessageBox.Show("لم يتم العثور على المستخدم في قاعدة البيانات.", "خطأ أمني", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // ب. التحقق من كلمة المرور الحالية
                    if (user.userPassowrd != currentPassword)
                    {
                        MessageBox.Show("كلمة المرور الحالية غير صحيحة.", "خطأ في التحقق",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        passLater.Focus();
                        return;
                    }

                    // ج. تحديث كلمة المرور
                    user.userPassowrd = newPassword;
                    dbContext.SaveChanges();

                    MessageBox.Show("تم تغيير كلمة المرور بنجاح!", "نجاح",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // إغلاق الواجهة بعد النجاح
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ في تحديث البيانات: {ex.Message}", "خطأ في قاعدة البيانات",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //زر الرجوع إلى الخلف
        private void returen_Click(object sender, EventArgs e)
        {
            ViewAllTaskForm view = new ViewAllTaskForm();
            view.Show();
            this.Hide();
        }
    }
}
