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
    public partial class FormAdminPanel : Form
    {
        public FormAdminPanel()
        {
            InitializeComponent();
        }

        private void FormAdminPanel_Load(object sender, EventArgs e)
        {
            if (UserSession.CurrentUser.Role != "admin")
            {
                MessageBox.Show("Bu sayfaya yalnızca admin erişebilir.");
                this.Close();
                return;
            }

            LoadUsers();
            LoadRentals();
        }

        private void LoadUsers()
        {
            using (var db = new AppDbContext())
            {
                var userList = db.Users
                    .Select(u => new
                    {
                        u.Id,
                        u.Username,
                        u.Role
                    })
                    .ToList();

                dgvUsers.DataSource = userList;
                dgvUsers.SetColumn("Id", "No");
                dgvUsers.SetColumn("Username", "Kullanıcı adı");
                dgvUsers.SetColumn("Role", "Rol");
            }
        }

        private void LoadRentals()
        {
            using (var db = new AppDbContext())
            {
                var rentalList = db.Rentals
                    .Select(r => new
                    {
                        Kullanıcı = r.User.Username,
                        Marka = r.Car.Brand,
                        Model = r.Car.Model,
                        Plaka = r.Car.PlateNumber,
                        Kiralama = r.RentDate,
                        Iade = r.ReturnDate,
                        Ücret = r.TotalPrice
                    })
                    .ToList();

                dgvRentals.DataSource = rentalList;
                dgvRentals.SetColumn("Kiralama", "Alış tarihi", "d");
                dgvRentals.SetColumn("Iade", "İade tarihi", "d");
                dgvRentals.SetColumn("Ücret", "Ücret", "C2", alignRight: true);
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silmek için bir kullanıcı seçin.");
                return;
            }

            int userId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["Id"].Value);

            using (var db = new AppDbContext())
            {
                var user = db.Users.FirstOrDefault(u => u.Id == userId);
                if (user != null)
                {
                    if (user.Id == UserSession.CurrentUser.Id)
                    {
                        MessageBox.Show("Kendi hesabınızı silemezsiniz.");
                        return;
                    }

                    // Kullanıcı silinince kiralama kayıtları da silinir (cascade).
                    // İade edilmemiş araçlar müsait yapılmazsa sonsuza kadar "Kiralanmış" kalır.
                    var activeCars = db.Rentals
                        .Where(r => r.UserId == userId && !r.IsReturned)
                        .Select(r => r.Car)
                        .ToList();

                    string question = $"{user.Username} adlı kullanıcı ve kiralama kayıtları silinecek.";
                    if (activeCars.Count > 0)
                    {
                        question += $"\n\nİade edilmemiş {activeCars.Count} aracı var. Bu araçlar yeniden müsait olacak.";
                    }
                    question += "\n\nDevam edilsin mi?";

                    if (MessageBox.Show(question, "Kullanıcıyı Sil", MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                    {
                        return;
                    }

                    foreach (var car in activeCars)
                    {
                        car.IsAvailable = true;
                    }

                    db.Users.Remove(user);
                    db.SaveChanges();
                    MessageBox.Show("Kullanıcı silindi.");
                    LoadUsers();
                    LoadRentals();
                }
            }
        }
    }
}
