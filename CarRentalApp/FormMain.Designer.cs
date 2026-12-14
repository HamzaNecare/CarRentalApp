namespace CarRentalApp
{
    partial class FormMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            this.header = new CarRentalApp.UI.PageHeader();
            this.btnLogout = new CarRentalApp.UI.AppButton();
            this.btnCars = new CarRentalApp.UI.TileButton();
            this.btnMyRentals = new CarRentalApp.UI.TileButton();
            this.btnAddCar = new CarRentalApp.UI.TileButton();
            this.btnAdminPanel = new CarRentalApp.UI.TileButton();
            this.header.SuspendLayout();
            this.SuspendLayout();
            // 
            // header
            // 
            this.header.Controls.Add(this.btnLogout);
            this.header.Dock = System.Windows.Forms.DockStyle.Top;
            this.header.Location = new System.Drawing.Point(0, 0);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(860, 92);
            this.header.Subtitle = "";
            this.header.TabIndex = 20;
            this.header.Title = "";
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.Kind = CarRentalApp.UI.AppButtonKind.OnDark;
            this.btnLogout.Location = new System.Drawing.Point(726, 28);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(110, 36);
            this.btnLogout.TabIndex = 0;
            this.btnLogout.Text = "Çıkış yap";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnCars
            // 
            this.btnCars.Description = "Müsait araçları görün ve kiralayın.";
            this.btnCars.Glyph = "\uE804";
            this.btnCars.Location = new System.Drawing.Point(24, 120);
            this.btnCars.Name = "btnCars";
            this.btnCars.Size = new System.Drawing.Size(396, 108);
            this.btnCars.TabIndex = 0;
            this.btnCars.Text = "Araçlar";
            this.btnCars.Click += new System.EventHandler(this.btnCars_Click);
            // 
            // btnMyRentals
            // 
            this.btnMyRentals.Description = "Şu an sizde olan araçları görün ve iade edin.";
            this.btnMyRentals.Glyph = "\uE81C";
            this.btnMyRentals.Location = new System.Drawing.Point(440, 120);
            this.btnMyRentals.Name = "btnMyRentals";
            this.btnMyRentals.Size = new System.Drawing.Size(396, 108);
            this.btnMyRentals.TabIndex = 1;
            this.btnMyRentals.Text = "Kiraladıklarım";
            this.btnMyRentals.Click += new System.EventHandler(this.btnMyRentals_Click);
            // 
            // btnAddCar
            // 
            this.btnAddCar.Description = "Yeni bir aracı kiralamaya açın.";
            this.btnAddCar.Glyph = "\uE710";
            this.btnAddCar.Location = new System.Drawing.Point(24, 248);
            this.btnAddCar.Name = "btnAddCar";
            this.btnAddCar.Size = new System.Drawing.Size(396, 108);
            this.btnAddCar.TabIndex = 2;
            this.btnAddCar.Text = "Araç ekle";
            this.btnAddCar.Click += new System.EventHandler(this.btnAddCard_Click);
            // 
            // btnAdminPanel
            // 
            this.btnAdminPanel.Description = "Kullanıcıları ve tüm kiralamaları görün.";
            this.btnAdminPanel.Glyph = "\uE7EF";
            this.btnAdminPanel.Location = new System.Drawing.Point(440, 248);
            this.btnAdminPanel.Name = "btnAdminPanel";
            this.btnAdminPanel.Size = new System.Drawing.Size(396, 108);
            this.btnAdminPanel.TabIndex = 3;
            this.btnAdminPanel.Text = "Admin paneli";
            this.btnAdminPanel.Click += new System.EventHandler(this.btnAdminPanel_Click);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(860, 384);
            this.Controls.Add(this.header);
            this.Controls.Add(this.btnCars);
            this.Controls.Add(this.btnMyRentals);
            this.Controls.Add(this.btnAddCar);
            this.Controls.Add(this.btnAdminPanel);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(34)))), ((int)(((byte)(38)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Araç Kiralama";
            this.Load += new System.EventHandler(this.FormMain_Load_1);
            this.header.ResumeLayout(false);
            this.header.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private CarRentalApp.UI.PageHeader header;
        private CarRentalApp.UI.AppButton btnLogout;
        private CarRentalApp.UI.TileButton btnCars;
        private CarRentalApp.UI.TileButton btnMyRentals;
        private CarRentalApp.UI.TileButton btnAddCar;
        private CarRentalApp.UI.TileButton btnAdminPanel;
    }
}
