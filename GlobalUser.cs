using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

    namespace T_taske
    {
        public static class GlobalUser
        {
            // يتم تعيينها عند تسجيل الدخول أو إنشاء حساب جديد.
            public static int CurrentUserID { get; set; }
            public static string CurrentUserName { get; set; }

            //  لتخزين البريد الإلكتروني 
            public static string CurrentUserEmail { get; set; }

            
            // دالة لتسجيل خروج المستخدم ومسح البيانات المخزنة.
           
            public static void Logout()
            {
                CurrentUserID = 0; 
                CurrentUserName = null;
                CurrentUserEmail = null;
            }
        }
    }
