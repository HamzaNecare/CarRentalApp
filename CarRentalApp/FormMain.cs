using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarRentalApp
{
    public partial class FormMain : Form
    {
        public string Username { get; set; }

        public FormMain()
        {
            InitializeComponent();
        }

        /*private void FormMain_Load(object sender, EventArgs e){}*/

        private void FormMain_Load_1(object sender, EventArgs e)
        {

            var user = UserSession.CurrentUser;

            header.Title = $"Hoş geldiniz, {Username}!";
            header.Subtitle = "Ne yapmak istersiniz?";

            if (user.Role != "admin")
            {
                btnAddCar.Visible = false;
                btnAdminPanel.Visible = false;

                // Alt sıra boş kaldığı için pencereyi kısalt
                int margin = btnCars.Top - header.Bottom;
                ClientSize = new Size(ClientSize.Width, btnCars.Bottom + margin);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Çıkış yapmak istediğinizden emin misiniz?", "Çıkış", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                UserSession.Clear(); 
                this.Close();
            }
        }

        private void btnCars_Click(object sender, EventArgs e)
        {
            FormCarList frm = new FormCarList();
            frm.ShowDialog();
        }

        private void btnMyRentals_Click(object sender, EventArgs e)
        {
            FormMyRentals frm = new FormMyRentals();
            frm.ShowDialog();
        }

        private void btnAddCard_Click(object sender, EventArgs e)
        {
            FormAddCar frm = new FormAddCar();
            frm.ShowDialog();
        }

        private void btnAdminPanel_Click(object sender, EventArgs e)
        {
            if (UserSession.CurrentUser.Role != "admin")
            {
                MessageBox.Show("Bu alana sadece admin erişebilir.");
                return;
            }

            FormAdminPanel frm = new FormAdminPanel();
            frm.ShowDialog();
        }
    }
}
