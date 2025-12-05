using System;
using T_taske.Models;
using System.Linq;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace T_taske
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void ButLogin_Click(object sender, EventArgs e)
        {
            string userEmail = UserEmail.Text.Trim(); 
            string userPassowrd = txtPassowrd.Text.Trim();

            // 1. التحقق من الحقول
            if (string.IsNullOrEmpty(userEmail) || string.IsNullOrEmpty(userPassowrd))
            {
                MessageBox.Show("الرجاء إدخال البريد الإلكتروني وكلمة المرور.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. التحقق من صحة البريد الإلكتروني
            if (!IsValidEmail(userEmail))
            {
                MessageBox.Show("صيغة البريد الإلكتروني غير صحيحة.", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                UserEmail.Focus(); 
                return;
            }

            // 3.  الاتصال بقاعدة البيانات والتحقق
            try
            {
                using (var dbContext = new DbContextApp())
                {
                    // أ. البحث عن المستخدم باستخدام البريد الإلكتروني الفريد
                    var user = dbContext.Users.FirstOrDefault(u => u.userEmail == userEmail);

                    // ب. التحقق من وجود المستخدم
                    if (user == null)
                    {
                        MessageBox.Show("البريد الإلكتروني غير مسجل أو غير صحيح.", "خطأ في الدخول",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // ج. التحقق من كلمة المرور
                    if (user.userPassowrd == userPassowrd)
                    {

                        // تخزين هوية المستخدم المسجل دخوله 
                        GlobalUser.CurrentUserID = user.userId;
                        GlobalUser.CurrentUserName = user.userName;

                        MessageBox.Show($"مرحباً بك، {user.userName}!", "نجاح الدخول",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // الانتقال لصفحة عرض المهام
                        ViewAllTaskForm view = new ViewAllTaskForm();
                        view.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("كلمة المرور غير صحيحة.", "خطأ في الدخول",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtPassowrd.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ في الاتصال بقاعدة البيانات: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormCreateUser createUser = new FormCreateUser();
            createUser.Show();
            this.Hide();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            UserEmail.Focus();
        }
        // دالة للتحقق من البريد الإلكتروني
        private bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }
    }
}
