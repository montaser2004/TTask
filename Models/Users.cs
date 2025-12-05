using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T_taske.Models
{
    public class Users
    {
        [Key]
        public int userId { get; set; }

        [Required]
        public string userName { get; set; }
        [Required]
        public string userPassowrd { get; set; }

        
        [Required]
        [Index(IsUnique = true)]
        [MaxLength(450)]
        public string userEmail { get; set; }

       
        [InverseProperty("User")]
        public virtual ICollection<task> Tasks { get; set; }
       
    }
}
