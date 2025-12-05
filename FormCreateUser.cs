using System;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using T_taske.Models; 
using System.Linq; 
using System.Data.Entity.Validation; // لمعالجة أخطاء التحقق
using System.Data.Entity.Infrastructure; // لمعالجة أخطاء قاعدة البيانات

namespace T_taske
{
    public partial class FormCreateUser : Form
    {
        public FormCreateUser()
        {
            InitializeComponent();
        }

        private void FormCreateUser_Load(object sender, EventArgs e)
        {
            txtUserName.Focus();  
        }

        private void buttonCreateUser_Click(object sender, EventArgs e)
        {
            // هنا تم اسناد القيم التي بيدخلها المستخدم
            string userName = txtUserName.Text.Trim();
            string userEmail = txtUserEmail.Text.Trim();
            string userPassowrd1 = txtPassord1.Text.Trim();
            string userPassowrd2 = txtPassord2.Text.Trim();

            // التحقق من الحقول الفارغة
            if (userName == "" || userEmail == "" || userPassowrd1 == "" || userPassowrd2 == "")
            {
                MessageBox.Show("يجب تعبئة جميع الحقول", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // التحقق من صحة البريد الإلكتروني
            if (!IsValidEmail(userEmail))
            {
                MessageBox.Show("البريد الإلكتروني غير صحيح", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUserEmail.Focus();
                return;
            }

            // تحقق من تطابق كلمة المرور 
            if (userPassowrd1 != userPassowrd2)
            {
                MessageBox.Show("كلمتا المرور غير متطابقتين", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassord2.Focus();
                return;
            }

            // تحقق من قوة كلمة المرور 
            if (userPassowrd1.Length < 6)
            {
                MessageBox.Show("يجب أن تكون كلمة المرور 6 أحرف على الأقل", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassord1.Focus();
                return;
            }


            //الاتصال بقاعدة البيانات والإضافة 

            try
            {
                // استخدام كائن DbContext 
                using (var dbContext = new DbContextApp())
                {
                    // 1. التحقق  من وجود المستخدم  
                    var existingUser = dbContext.Users.FirstOrDefault(u => u.userEmail == userEmail);

                    if (existingUser != null)
                    {
                        MessageBox.Show("هذا البريد الإلكتروني مسجل بالفعل. يرجى استخدام بريد آخر.", "خطأ في التسجيل",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtUserEmail.Focus();
                        return;
                    }

                    // 2. إنشاء كائن المستخدم الجديد

                    var newUser = new Users
                    {
                        userName = userName,
                        userPassowrd = userPassowrd1,
                        userEmail = userEmail
                    };

                    // 3. إضافة المستخدم والحفظ
                    dbContext.Users.Add(newUser);
                    dbContext.SaveChanges();

                    MessageBox.Show("تم تسجيل الحساب بنجاح!", "نجاح",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);


                    GlobalUser.CurrentUserID = newUser.userId;

                    /// الانتقال لصفحة عرض المهام
                    ViewAllTaskForm view = new ViewAllTaskForm();
                    view.Show();
                    this.Hide();
                }
            }
            //لتعامل مع اخطاء قاعدة البيانات 
            catch (DbUpdateException ex)
            {
                MessageBox.Show($"حدث خطأ أثناء حفظ البيانات: {ex.Message}", "خطأ في قاعدة البيانات",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            //لتعامل مع الاخطاء العامه
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ غير متوقع: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //دالة للتحقق من صيغه البريد
        private bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }


        private void goLoginForm_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
        }
    }
}
