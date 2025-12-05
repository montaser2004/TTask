using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T_taske.Models
{
    public class task
    {
        [Key]
        public int taskId { get; set; }

        [Required]
        public string taskName { get; set; }

        public string decTask { get; set; }

        [Required]
        public DateTime startTask { get; set; }

        [Required]
        public DateTime endTask { get; set; }

        public string proprity { get; set; }

        
        public int userId { get; set; }

        [ForeignKey("userId")]
        public virtual Users User { get; set; }
        
    }
}
