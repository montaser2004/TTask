using System;
using System.Configuration;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T_taske.Models
{
    public class DbContextApp : DbContext
    {
        public DbContextApp(): base("CTaskDBConnection")
        {

        }
        public DbSet<Users> Users { get; set; }
        public DbSet<task> Tasks { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            

            modelBuilder.Entity<task>()
                .HasRequired(t => t.User)
                .WithMany(u => u.Tasks)
                .HasForeignKey(t => t.userId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<Users>()
                .HasIndex(u => u.userEmail)
                .IsUnique();


            base.OnModelCreating(modelBuilder);
        }




    }
}


