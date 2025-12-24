using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainModel.Models;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;


namespace DataAccess
{
    
    public class DomainDbContext : DbContext
    {
        public DomainDbContext() : base("DomainConnection")
        {
            Configuration.LazyLoadingEnabled = true;
            Configuration.ProxyCreationEnabled = true;
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<JobApplication> JobApplications { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<SavedJob> SavedJobs { get; set; }
        public DbSet<Resume> Resumes { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<ResumeSkill> ResumeSkills { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
        public DbSet<DiscountCode> DiscountCodes { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // حذف Pluralization
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            // User ↔ Company (Many-to-One)
            modelBuilder.Entity<Company>()
                .HasRequired(c => c.Employer)
                .WithMany(u => u.Companies)
                .HasForeignKey(c => c.EmployerUserId)
                .WillCascadeOnDelete(false);

            // User ↔ Resume (One-to-Many)
            modelBuilder.Entity<Resume>()
                .HasRequired(r => r.User)
                .WithMany(u => u.Resumes)
                .HasForeignKey(r => r.UserId)
                .WillCascadeOnDelete(true);

            // User ↔ JobApplication (One-to-Many)
            modelBuilder.Entity<JobApplication>()
                .HasRequired(ja => ja.User)
                .WithMany(u => u.JobApplications)
                .HasForeignKey(ja => ja.UserId)
                .WillCascadeOnDelete(false);

            // Resume ↔ JobApplication (One-to-Many)
            modelBuilder.Entity<JobApplication>()
                .HasRequired(ja => ja.Resume)
                .WithMany(r => r.JobApplications)
                .HasForeignKey(ja => ja.ResumeId)
                .WillCascadeOnDelete(false);

            // ResumeSkill ↔ Resume & Skill (Many-to-Many via join table)
            modelBuilder.Entity<ResumeSkill>()
                .HasKey(rs => new { rs.ResumeId, rs.SkillId }); // کلید مرکب

            modelBuilder.Entity<ResumeSkill>()
                .HasRequired(rs => rs.Resume)
                .WithMany(r => r.ResumeSkills)
                .HasForeignKey(rs => rs.ResumeId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<ResumeSkill>()
                .HasRequired(rs => rs.Skill)
                .WithMany(s => s.ResumeSkills)
                .HasForeignKey(rs => rs.SkillId)
                .WillCascadeOnDelete(true);

            // Post ↔ Author (User)
            modelBuilder.Entity<Post>()
                .HasRequired(p => p.Author)
                .WithMany(u => u.Posts)
                .HasForeignKey(p => p.AuthorUserId)
                .WillCascadeOnDelete(false);

            // Post ↔ Comment (One-to-Many)
            modelBuilder.Entity<Comment>()
                .HasRequired(c => c.Post)
                .WithMany(p => p.Comments)
                .HasForeignKey(c => c.PostId)
                .WillCascadeOnDelete(true);

            // Comment ↔ User (One-to-Many)
            modelBuilder.Entity<Comment>()
                .HasRequired(c => c.User)
                .WithMany(u => u.Comments)
                .HasForeignKey(c => c.UserId)
                .WillCascadeOnDelete(false);

            // Comment ↔ ParentComment (Self-Reference)
            modelBuilder.Entity<Comment>()
                .HasOptional(c => c.ParentComment)
                .WithMany(pc => pc.Replies)
                .HasForeignKey(c => c.ParentCommentId)
                .WillCascadeOnDelete(false);

            // User ↔ Payment (One-to-Many)
            modelBuilder.Entity<Payment>()
                .HasRequired(p => p.User)
                .WithMany(u => u.Payments)
                .HasForeignKey(p => p.UserId)
                .WillCascadeOnDelete(true);

            // PaymentMethod ↔ Payment (One-to-Many)
            modelBuilder.Entity<Payment>()
                .HasRequired(p => p.PaymentMethod)
                .WithMany(pm => pm.Payments)
                .HasForeignKey(p => p.PaymentMethodId)
                .WillCascadeOnDelete(false);

            // DiscountCode ↔ Payment (Optional One-to-Many)
            modelBuilder.Entity<Payment>()
                .HasOptional(p => p.DiscountCode)
                .WithMany(dc => dc.Payments)
                .HasForeignKey(p => p.DiscountCodeId)
                .WillCascadeOnDelete(false);

            // Job ↔ Company (One-to-Many)
            modelBuilder.Entity<Job>()
                .HasRequired(j => j.Company)
                .WithMany(c => c.Jobs)
                .HasForeignKey(j => j.CompanyId)
                .WillCascadeOnDelete(true);

            // Job ↔ Category (One-to-Many)
            modelBuilder.Entity<Job>()
                .HasRequired(j => j.Category)
                .WithMany(cat => cat.Jobs)
                .HasForeignKey(j => j.CategoryId)
                .WillCascadeOnDelete(false);

            // Job ↔ City (One-to-Many)
            modelBuilder.Entity<Job>()
                .HasRequired(j => j.City)
                .WithMany(city => city.Jobs)
                .HasForeignKey(j => j.CityId)
                .WillCascadeOnDelete(false);

            // Job ↔ SavedJob (One-to-Many)
            modelBuilder.Entity<SavedJob>()
                .HasRequired(sj => sj.Job)
                .WithMany(j => j.SavedJobs)
                .HasForeignKey(sj => sj.JobId)
                .WillCascadeOnDelete(true);

            // Job ↔ JobApplication (One-to-Many)
            modelBuilder.Entity<JobApplication>()
                .HasRequired(ja => ja.Job)
                .WithMany(j => j.Applications)
                .HasForeignKey(ja => ja.JobId)
                .WillCascadeOnDelete(true);

            // User ↔ SavedJob (One-to-Many)
            modelBuilder.Entity<SavedJob>()
                .HasRequired(sj => sj.User)
                .WithMany(u => u.SavedJobs)
                .HasForeignKey(sj => sj.UserId)
                .WillCascadeOnDelete(true);

            // Job ↔ SavedJob (One-to-Many)
            modelBuilder.Entity<SavedJob>()
                .HasRequired(sj => sj.Job)
                .WithMany(j => j.SavedJobs)
                .HasForeignKey(sj => sj.JobId)
                .WillCascadeOnDelete(true);

            // User ↔ Notification (One-to-Many)
            modelBuilder.Entity<Notification>()
                .HasRequired(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId)
                .WillCascadeOnDelete(true);


            base.OnModelCreating(modelBuilder);
        }
    }
}
