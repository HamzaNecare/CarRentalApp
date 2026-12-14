using System;
using System.Linq;
using System.Windows.Forms;
using CarRentalApp.Models;

namespace CarRentalApp
{
    public partial class FormLogin : Form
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
        private CarRentalApp.UI.AppButton btnGoRegister;

        public FormLogin()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLogin));
            this.brandPanel = new CarRentalApp.UI.BrandPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.fieldUsername = new CarRentalApp.UI.FieldPanel();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.fieldPassword = new CarRentalApp.UI.FieldPanel();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new CarRentalApp.UI.AppButton();
            this.btnGoRegister = new CarRentalApp.UI.AppButton();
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
            this.lblTitle.Text = "Giriş yapın";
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
            this.txtUsername.TextChanged += new System.EventHandler(this.txtUsername_TextChanged);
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
            this.btnLogin.Text = "Giriş yap";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click_1);
            // 
            // btnGoRegister
            // 
            this.btnGoRegister.Kind = CarRentalApp.UI.AppButtonKind.Secondary;
            this.btnGoRegister.Location = new System.Drawing.Point(392, 370);
            this.btnGoRegister.Name = "btnGoRegister";
            this.btnGoRegister.Size = new System.Drawing.Size(376, 42);
            this.btnGoRegister.TabIndex = 3;
            this.btnGoRegister.Text = "Kayıt ol";
            this.btnGoRegister.Click += new System.EventHandler(this.btnGoRegister_Click_1);
            // 
            // FormLogin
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
            this.Controls.Add(this.btnGoRegister);
            this.AcceptButton = this.btnLogin;
            this.BackColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(34)))), ((int)(((byte)(38)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "FormLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Araç Kiralama - Giriş";
            this.fieldUsername.ResumeLayout(false);
            this.fieldUsername.PerformLayout();
            this.fieldPassword.ResumeLayout(false);
            this.fieldPassword.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void btnGoRegister_Click_1(object sender, EventArgs e)
        {
            FormRegister fr = new FormRegister();
            fr.ShowDialog();
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            using (var db = new AppDbContext())
            {
                Cursor.Current = Cursors.WaitCursor;

                var user = db.Users
                    .Where(u => u.Username == username)
                    .ToList()
                    .FirstOrDefault(u => PasswordHasher.Verify(password, u.Password));

                if (user != null)
                {
                    // Eskiden düz metin kaydedilmiş şifreyi ilk girişte hash'e çevir
                    if (!PasswordHasher.IsHashed(user.Password))
                    {
                        user.Password = PasswordHasher.Hash(password);
                        db.SaveChanges();
                    }

                    UserSession.CurrentUser = user;
                    MessageBox.Show("Giriş başarılı!");

                    UserSession.Username = username; 
                    FormMain frm = new FormMain();
                    frm.Username = username;
                    this.Hide(); 
                    frm.ShowDialog();
                    this.Show(); 
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı veya şifre yanlış!");
                }
            }
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
