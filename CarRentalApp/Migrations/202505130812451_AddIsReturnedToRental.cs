namespace CarRentalApp.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddIsReturnedToRental : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Rentals", "IsReturned", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Rentals", "IsReturned");
        }
    }
}
