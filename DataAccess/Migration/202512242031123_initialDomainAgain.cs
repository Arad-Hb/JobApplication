namespace Migration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class initialDomainAgain : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Category",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                        Description = c.String(maxLength: 300),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Job",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CompanyId = c.Int(nullable: false),
                        CategoryId = c.Int(nullable: false),
                        CityId = c.Int(nullable: false),
                        Title = c.String(nullable: false, maxLength: 200),
                        Description = c.String(),
                        MinSalary = c.Int(),
                        MaxSalary = c.Int(),
                        JobType = c.Byte(nullable: false),
                        ExperienceLevel = c.Byte(nullable: false),
                        EducationLevel = c.Byte(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        Slug = c.String(nullable: false, maxLength: 200),
                        MetaDescription = c.String(maxLength: 160),
                        MetaTitle = c.String(maxLength: 200),
                        IndexPage = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Category", t => t.CategoryId)
                .ForeignKey("dbo.City", t => t.CityId)
                .ForeignKey("dbo.Company", t => t.CompanyId, cascadeDelete: true)
                .Index(t => t.CompanyId)
                .Index(t => t.CategoryId)
                .Index(t => t.CityId);
            
            CreateTable(
                "dbo.JobApplication",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        JobId = c.Int(nullable: false),
                        UserId = c.Int(nullable: false),
                        ResumeId = c.Int(nullable: false),
                        Message = c.String(),
                        Status = c.Byte(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Job", t => t.JobId, cascadeDelete: true)
                .ForeignKey("dbo.Resume", t => t.ResumeId)
                .ForeignKey("dbo.User", t => t.UserId)
                .Index(t => t.JobId)
                .Index(t => t.UserId)
                .Index(t => t.ResumeId);
            
            CreateTable(
                "dbo.Resume",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        Title = c.String(nullable: false, maxLength: 200),
                        AboutMe = c.String(),
                        EducationLevel = c.Byte(nullable: false),
                        LastUpdate = c.DateTime(nullable: false),
                        Slug = c.String(maxLength: 200),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.ResumeSkill",
                c => new
                    {
                        ResumeId = c.Int(nullable: false),
                        SkillId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.ResumeId, t.SkillId })
                .ForeignKey("dbo.Resume", t => t.ResumeId, cascadeDelete: true)
                .ForeignKey("dbo.Skill", t => t.SkillId, cascadeDelete: true)
                .Index(t => t.ResumeId)
                .Index(t => t.SkillId);
            
            CreateTable(
                "dbo.Skill",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                        Slug = c.String(maxLength: 200),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.User",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdentityUserId = c.String(nullable: false, maxLength: 450),
                        FirstName = c.String(nullable: false, maxLength: 100),
                        LastName = c.String(nullable: false, maxLength: 100),
                        NationalCode = c.String(maxLength: 10),
                        BirthDate = c.DateTime(),
                        Gender = c.Byte(nullable: false),
                        RoleType = c.Byte(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        Slug = c.String(maxLength: 200),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Comment",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PostId = c.Int(nullable: false),
                        UserId = c.Int(nullable: false),
                        ParentCommentId = c.Int(),
                        Text = c.String(nullable: false, maxLength: 800),
                        CreatedAt = c.DateTime(nullable: false),
                        IsApproved = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Comment", t => t.ParentCommentId)
                .ForeignKey("dbo.Post", t => t.PostId, cascadeDelete: true)
                .ForeignKey("dbo.User", t => t.UserId)
                .Index(t => t.PostId)
                .Index(t => t.UserId)
                .Index(t => t.ParentCommentId);
            
            CreateTable(
                "dbo.Post",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AuthorUserId = c.Int(nullable: false),
                        Title = c.String(nullable: false, maxLength: 200),
                        Content = c.String(nullable: false),
                        CoverImageUrl = c.String(maxLength: 300),
                        Slug = c.String(nullable: false, maxLength: 200),
                        MetaDescription = c.String(maxLength: 160),
                        MetaTitle = c.String(maxLength: 200),
                        IndexPage = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.AuthorUserId)
                .Index(t => t.AuthorUserId);
            
            CreateTable(
                "dbo.Company",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        EmployerUserId = c.Int(nullable: false),
                        CityId = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 200),
                        LogoUrl = c.String(maxLength: 500),
                        Description = c.String(),
                        Website = c.String(maxLength: 300),
                        Address = c.String(maxLength: 500),
                        EstablishedYear = c.Int(),
                        Slug = c.String(nullable: false, maxLength: 200),
                        MetaDescription = c.String(maxLength: 160),
                        MetaTitle = c.String(maxLength: 200),
                        IndexPage = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.City", t => t.CityId, cascadeDelete: true)
                .ForeignKey("dbo.User", t => t.EmployerUserId)
                .Index(t => t.EmployerUserId)
                .Index(t => t.CityId);
            
            CreateTable(
                "dbo.City",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                        Province = c.String(maxLength: 100),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Notification",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        Title = c.String(nullable: false, maxLength: 200),
                        Message = c.String(),
                        Type = c.Byte(nullable: false),
                        Status = c.Byte(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.Payment",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        PaymentMethodId = c.Int(nullable: false),
                        DiscountCodeId = c.Int(),
                        Amount = c.Int(nullable: false),
                        Status = c.Byte(nullable: false),
                        TrackingCode = c.String(maxLength: 200),
                        GatewayTransactionId = c.String(maxLength: 200),
                        CreatedAt = c.DateTime(nullable: false),
                        PaidAt = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DiscountCode", t => t.DiscountCodeId)
                .ForeignKey("dbo.PaymentMethod", t => t.PaymentMethodId)
                .ForeignKey("dbo.User", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId)
                .Index(t => t.PaymentMethodId)
                .Index(t => t.DiscountCodeId);
            
            CreateTable(
                "dbo.DiscountCode",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 50),
                        Percentage = c.Int(nullable: false),
                        MaxUsage = c.Int(nullable: false),
                        UsedCount = c.Int(nullable: false),
                        ExpireAt = c.DateTime(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.PaymentMethod",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PaymentType = c.Byte(nullable: false),
                        Description = c.String(maxLength: 300),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.SavedJob",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        JobId = c.Int(nullable: false),
                        SavedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Job", t => t.JobId, cascadeDelete: true)
                .ForeignKey("dbo.User", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId)
                .Index(t => t.JobId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Job", "CompanyId", "dbo.Company");
            DropForeignKey("dbo.Job", "CityId", "dbo.City");
            DropForeignKey("dbo.Job", "CategoryId", "dbo.Category");
            DropForeignKey("dbo.JobApplication", "UserId", "dbo.User");
            DropForeignKey("dbo.JobApplication", "ResumeId", "dbo.Resume");
            DropForeignKey("dbo.Resume", "UserId", "dbo.User");
            DropForeignKey("dbo.SavedJob", "UserId", "dbo.User");
            DropForeignKey("dbo.SavedJob", "JobId", "dbo.Job");
            DropForeignKey("dbo.Payment", "UserId", "dbo.User");
            DropForeignKey("dbo.Payment", "PaymentMethodId", "dbo.PaymentMethod");
            DropForeignKey("dbo.Payment", "DiscountCodeId", "dbo.DiscountCode");
            DropForeignKey("dbo.Notification", "UserId", "dbo.User");
            DropForeignKey("dbo.Company", "EmployerUserId", "dbo.User");
            DropForeignKey("dbo.Company", "CityId", "dbo.City");
            DropForeignKey("dbo.Comment", "UserId", "dbo.User");
            DropForeignKey("dbo.Comment", "PostId", "dbo.Post");
            DropForeignKey("dbo.Post", "AuthorUserId", "dbo.User");
            DropForeignKey("dbo.Comment", "ParentCommentId", "dbo.Comment");
            DropForeignKey("dbo.ResumeSkill", "SkillId", "dbo.Skill");
            DropForeignKey("dbo.ResumeSkill", "ResumeId", "dbo.Resume");
            DropForeignKey("dbo.JobApplication", "JobId", "dbo.Job");
            DropIndex("dbo.SavedJob", new[] { "JobId" });
            DropIndex("dbo.SavedJob", new[] { "UserId" });
            DropIndex("dbo.Payment", new[] { "DiscountCodeId" });
            DropIndex("dbo.Payment", new[] { "PaymentMethodId" });
            DropIndex("dbo.Payment", new[] { "UserId" });
            DropIndex("dbo.Notification", new[] { "UserId" });
            DropIndex("dbo.Company", new[] { "CityId" });
            DropIndex("dbo.Company", new[] { "EmployerUserId" });
            DropIndex("dbo.Post", new[] { "AuthorUserId" });
            DropIndex("dbo.Comment", new[] { "ParentCommentId" });
            DropIndex("dbo.Comment", new[] { "UserId" });
            DropIndex("dbo.Comment", new[] { "PostId" });
            DropIndex("dbo.ResumeSkill", new[] { "SkillId" });
            DropIndex("dbo.ResumeSkill", new[] { "ResumeId" });
            DropIndex("dbo.Resume", new[] { "UserId" });
            DropIndex("dbo.JobApplication", new[] { "ResumeId" });
            DropIndex("dbo.JobApplication", new[] { "UserId" });
            DropIndex("dbo.JobApplication", new[] { "JobId" });
            DropIndex("dbo.Job", new[] { "CityId" });
            DropIndex("dbo.Job", new[] { "CategoryId" });
            DropIndex("dbo.Job", new[] { "CompanyId" });
            DropTable("dbo.SavedJob");
            DropTable("dbo.PaymentMethod");
            DropTable("dbo.DiscountCode");
            DropTable("dbo.Payment");
            DropTable("dbo.Notification");
            DropTable("dbo.City");
            DropTable("dbo.Company");
            DropTable("dbo.Post");
            DropTable("dbo.Comment");
            DropTable("dbo.User");
            DropTable("dbo.Skill");
            DropTable("dbo.ResumeSkill");
            DropTable("dbo.Resume");
            DropTable("dbo.JobApplication");
            DropTable("dbo.Job");
            DropTable("dbo.Category");
        }
    }
}
