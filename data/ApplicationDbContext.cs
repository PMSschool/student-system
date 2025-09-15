using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using task_8.models;

namespace task_8.data
{
    internal class ApplicationDbContext : DbContext
    {
        public DbSet<Course> courses {  get; set; }
        public DbSet<HomeworkSubmissions> homeworkSubmissions { get; set; }
        public DbSet<Resources> resources { get; set; }
        public DbSet<Student> students { get; set; }
        public DbSet<StudentCourses> studentCourses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseSqlServer("Data Source=.\\coursenet;Initial Catalog=test_course_net;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>(Entity =>
            {
                Entity.Property(s => s.Name).HasMaxLength(100).IsUnicode();
                Entity.Property(s => s.PhoneNumber).HasMaxLength(10).IsUnicode(false).IsRequired(false);
                Entity.HasKey(s => s.StudentId);
            });

            modelBuilder.Entity<Course>(Entity =>
            {
                Entity.Property(c => c.Name).HasMaxLength(80).IsUnicode();
                Entity.Property(c => c.Description).IsUnicode().IsRequired(false);
                Entity.HasKey(c => c.CourseId);
            });

            modelBuilder.Entity<Resources>(Entity => 
            {
                Entity.Property(r => r.Name).HasMaxLength(50).IsUnicode();
                Entity.Property(r => r.URL).IsUnicode(false);
                Entity.HasKey(r => r.ResourcesId);
            });

            modelBuilder.Entity<HomeworkSubmissions>(Entity =>
            {
                Entity.Property(h => h.Content).IsUnicode(false);
                Entity.HasKey(h => h.HomeworkId);
            });
            
        }
    }
}
