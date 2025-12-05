namespace T_taske.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FinalDatabaseSetup : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.task",
                c => new
                    {
                        taskId = c.Int(nullable: false, identity: true),
                        taskName = c.String(nullable: false),
                        decTask = c.String(),
                        startTask = c.DateTime(nullable: false),
                        endTask = c.DateTime(nullable: false),
                        proprity = c.String(),
                        userId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.taskId)
                .ForeignKey("dbo.Users", t => t.userId, cascadeDelete: true)
                .Index(t => t.userId);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        userId = c.Int(nullable: false, identity: true),
                        userName = c.String(nullable: false),
                        userPassowrd = c.String(nullable: false),
                        userEmail = c.String(nullable: false, maxLength: 450),
                    })
                .PrimaryKey(t => t.userId)
                .Index(t => t.userEmail, unique: true);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.task", "userId", "dbo.Users");
            DropIndex("dbo.Users", new[] { "userEmail" });
            DropIndex("dbo.task", new[] { "userId" });
            DropTable("dbo.Users");
            DropTable("dbo.task");
        }
    }
}
