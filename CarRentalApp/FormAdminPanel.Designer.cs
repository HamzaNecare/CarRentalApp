namespace CarRentalApp
{
    partial class FormAdminPanel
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAdminPanel));
            this.tabControl1 = new CarRentalApp.UI.AppTabs();
            this.tabAdmin = new System.Windows.Forms.TabPage();
            this.dgvUsers = new CarRentalApp.UI.AppGrid();
            this.btnDeleteUser = new CarRentalApp.UI.AppButton();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvRentals = new CarRentalApp.UI.AppGrid();
            this.header = new CarRentalApp.UI.PageHeader();
            this.tabControl1.SuspendLayout();
            this.tabAdmin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRentals)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabAdmin);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Location = new System.Drawing.Point(24, 112);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(892, 452);
            this.tabControl1.TabIndex = 0;
            // 
            // tabAdmin
            // 
            this.tabAdmin.Controls.Add(this.dgvUsers);
            this.tabAdmin.Controls.Add(this.btnDeleteUser);
            this.tabAdmin.BackColor = System.Drawing.Color.White;
            this.tabAdmin.Location = new System.Drawing.Point(4, 46);
            this.tabAdmin.Name = "tabAdmin";
            this.tabAdmin.Size = new System.Drawing.Size(884, 402);
            this.tabAdmin.TabIndex = 0;
            this.tabAdmin.Text = "Kullanıcılar";
            // 
            // dgvUsers
            // 
            this.dgvUsers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUsers.EmptyText = "Kayıtlı kullanıcı yok.";
            this.dgvUsers.Location = new System.Drawing.Point(12, 12);
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.Size = new System.Drawing.Size(860, 320);
            this.dgvUsers.TabIndex = 0;
            // 
            // btnDeleteUser
            // 
            this.btnDeleteUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteUser.Kind = CarRentalApp.UI.AppButtonKind.Danger;
            this.btnDeleteUser.Location = new System.Drawing.Point(722, 346);
            this.btnDeleteUser.Name = "btnDeleteUser";
            this.btnDeleteUser.Size = new System.Drawing.Size(150, 40);
            this.btnDeleteUser.TabIndex = 1;
            this.btnDeleteUser.Text = "Kullanıcıyı sil";
            this.btnDeleteUser.Click += new System.EventHandler(this.btnDeleteUser_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dgvRentals);
            this.tabPage2.BackColor = System.Drawing.Color.White;
            this.tabPage2.Location = new System.Drawing.Point(4, 46);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(884, 402);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Kiralamalar";
            // 
            // dgvRentals
            // 
            this.dgvRentals.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRentals.EmptyText = "Henüz kiralama yok.";
            this.dgvRentals.Location = new System.Drawing.Point(12, 12);
            this.dgvRentals.Name = "dgvRentals";
            this.dgvRentals.Size = new System.Drawing.Size(860, 374);
            this.dgvRentals.TabIndex = 0;
            // 
            // header
            // 
            this.header.Dock = System.Windows.Forms.DockStyle.Top;
            this.header.Location = new System.Drawing.Point(0, 0);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(940, 92);
            this.header.Subtitle = "Kullanıcıları yönetin, tüm kiralamaları görün.";
            this.header.TabIndex = 20;
            this.header.Title = "Admin paneli";
            // 
            // FormAdminPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(940, 588);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.header);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(34)))), ((int)(((byte)(38)))));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(720, 460);
            this.Name = "FormAdminPanel";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Araç Kiralama - Admin paneli";
            this.Load += new System.EventHandler(this.FormAdminPanel_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabControl1.PerformLayout();
            this.tabAdmin.ResumeLayout(false);
            this.tabAdmin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRentals)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private CarRentalApp.UI.AppTabs tabControl1;
        private System.Windows.Forms.TabPage tabAdmin;
        private CarRentalApp.UI.AppGrid dgvUsers;
        private CarRentalApp.UI.AppButton btnDeleteUser;
        private System.Windows.Forms.TabPage tabPage2;
        private CarRentalApp.UI.AppGrid dgvRentals;
        private CarRentalApp.UI.PageHeader header;
    }
}
