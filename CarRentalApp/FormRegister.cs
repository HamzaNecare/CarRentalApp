using System;
using System.Linq;
using System.Windows.Forms;
using CarRentalApp.Models;

namespace CarRentalApp
{
    public partial class FormRegister : Form
    {
        private CarRentalApp.UI.BrandPanel brandPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label label1;
        private CarRentalApp.UI.FieldPanel fieldUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label label2;
        private CarRentalApp.UI.FieldPanel fieldPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private CarRentalApp.UI.AppButton btnLogin;

        public FormRegister()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (username.Length == 0 || password.Length == 0)
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre girin.");
                return;
            }

            bool becomesAdmin;

            using (var db = new AppDbContext())
            {
                var existing = db.Users.FirstOrDefault(u => u.Username == username);
                if (existing != null)
                {
                    MessageBox.Show("Bu kullanıcı adı zaten kayıtlı!");
                    return;
                }

                // Yeni kurulan veritabanında yönetici olmadığı için ilk kayıt olan kişi yönetici olur
                becomesAdmin = !db.Users.Any(u => u.Role == "admin");

                var user = new User
                {
                    Username = username,
                    Password = PasswordHasher.Hash(password),
                    Role = becomesAdmin ? "admin" : null
                };
                db.Users.Add(user);
                db.SaveChanges();
            }

            MessageBox.Show(becomesAdmin
                ? "Kayıt başarılı! Sistemde yönetici olmadığı için hesabınız yönetici olarak oluşturuldu."
                : "Kayıt başarılı!");
            this.Close();
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRegister));
            this.brandPanel = new CarRentalApp.UI.BrandPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.fieldUsername = new CarRentalApp.UI.FieldPanel();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.fieldPassword = new CarRentalApp.UI.FieldPanel();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new CarRentalApp.UI.AppButton();
            this.fieldUsername.SuspendLayout();
            this.fieldPassword.SuspendLayout();
            this.SuspendLayout();
            // 
            // brandPanel
            // 
            this.brandPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.brandPanel.Location = new System.Drawing.Point(0, 0);
            this.brandPanel.Name = "brandPanel";
            this.brandPanel.Size = new System.Drawing.Size(340, 500);
            this.brandPanel.TabIndex = 10;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 17.25F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(34)))), ((int)(((byte)(38)))));
            this.lblTitle.Location = new System.Drawing.Point(388, 88);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 11;
            this.lblTitle.Text = "Yeni hesap oluşturun";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(103)))), ((int)(((byte)(112)))));
            this.label1.Location = new System.Drawing.Point(389, 150);
            this.label1.Name = "label1";
            this.label1.TabIndex = 12;
            this.label1.Text = "Kullanıcı adı";
            // 
            // fieldUsername
            // 
            this.fieldUsername.Controls.Add(this.txtUsername);
            this.fieldUsername.Location = new System.Drawing.Point(392, 172);
            this.fieldUsername.Name = "fieldUsername";
            this.fieldUsername.Size = new System.Drawing.Size(376, 40);
            this.fieldUsername.TabIndex = 0;
            // 
            // txtUsername
            // 
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.txtUsername.Location = new System.Drawing.Point(12, 10);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(352, 20);
            this.txtUsername.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(103)))), ((int)(((byte)(112)))));
            this.label2.Location = new System.Drawing.Point(389, 228);
            this.label2.Name = "label2";
            this.label2.TabIndex = 13;
            this.label2.Text = "Şifre";
            // 
            // fieldPassword
            // 
            this.fieldPassword.Controls.Add(this.txtPassword);
            this.fieldPassword.Location = new System.Drawing.Point(392, 250);
            this.fieldPassword.Name = "fieldPassword";
            this.fieldPassword.Size = new System.Drawing.Size(376, 40);
            this.fieldPassword.TabIndex = 1;
            // 
            // txtPassword
            // 
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.txtPassword.Location = new System.Drawing.Point(12, 10);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(352, 20);
            this.txtPassword.TabIndex = 0;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            this.btnLogin.Location = new System.Drawing.Point(392, 318);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(376, 42);
            this.btnLogin.TabIndex = 2;
            this.btnLogin.Text = "Kayıt ol";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // FormRegister
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(820, 500);
            this.Controls.Add(this.brandPanel);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.fieldUsername);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.fieldPassword);
            this.Controls.Add(this.btnLogin);
            this.AcceptButton = this.btnLogin;
            this.BackColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(34)))), ((int)(((byte)(38)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "FormRegister";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Araç Kiralama - Kayıt";
            this.Load += new System.EventHandler(this.FormRegister_Load);
            this.fieldUsername.ResumeLayout(false);
            this.fieldUsername.PerformLayout();
            this.fieldPassword.ResumeLayout(false);
            this.fieldPassword.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void FormRegister_Load(object sender, EventArgs e)
        {

        }
    }
}
