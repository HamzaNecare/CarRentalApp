namespace CarRentalApp.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddRoleToUser : DbMigration
    {
        public override void Up()
        {
            // UpdateModel migration'ı Role alanını modele kaydetti ama sütunu oluşturmadı.
            // Bazı veritabanlarına sütun elle eklendiği için yalnızca eksikse ekleniyor.
            Sql(@"IF COL_LENGTH('dbo.Users', 'Role') IS NULL
                      ALTER TABLE dbo.Users ADD [Role] nvarchar(max) NULL;");
        }
        
        public override void Down()
        {
            // Önceki migration'ın modeli de Role alanını bekliyor. Sütun silinirse
            // giriş bozulur ve roller kaybolur, bu yüzden geri alırken dokunulmuyor.
        }
    }
}
