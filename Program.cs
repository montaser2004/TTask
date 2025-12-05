using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;

namespace T_taske
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new IndexForm());
        }



        //public class user{public int userId { get; set; }public string userName { get; set; }public string userEmail { get; set; }public string userPassowrd { get; set; }public virtual List<task> Tasks { get; set; }}
        //public class task{public int taskId { get; set; }public string taskName { get; set; }public string decTask { get; set; }public DateTime startTask { get; set; }public DateTime endTask { get; set; }public string proprity { get; set; }public int userId { get; set; }public virtual user User { get; set; }}
        

    }
}
