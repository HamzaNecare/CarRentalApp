using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CarRentalApp.Models;

namespace CarRentalApp
{
    public partial class FormMyRentals : Form
    {
        public FormMyRentals()
        {
            InitializeComponent();
        }

        private void FormMyRentals_Load(object sender, EventArgs e)
        {
            /*if (!dgvRentals.Columns.Contains("btnReturn"))
            {
                DataGridViewButtonColumn btnReturn = new DataGridViewButtonColumn();
                btnReturn.Name = "btnReturn";
                btnReturn.HeaderText = "";
                btnReturn.Text = "İade Et";
                btnReturn.UseColumnTextForButtonValue = true;
                dgvRentals.Columns.Add(btnReturn);
            }*/

            LoadActiveRentals();
        }

        private void LoadActiveRentals()
        {
            using (var db = new AppDbContext())
            {
                var userId = UserSession.CurrentUser.Id;

                var rentals = db.Rentals
                    .Where(r => r.UserId == userId && r.IsReturned == false)
                    .Select(r => new
                    {
                        r.Id,
                        r.Car.Brand,
                        r.Car.Model,
                        r.Car.PlateNumber,
                        r.RentDate
                    })
                    .ToList();

                dgvRentals.DataSource = rentals;
                dgvRentals.Columns["Id"].Visible = false;
                dgvRentals.SetColumn("Brand", "Marka");
                dgvRentals.SetColumn("Model", "Model");
                dgvRentals.SetColumn("PlateNumber", "Plaka");
                dgvRentals.SetColumn("RentDate", "Alış tarihi", "d");
            }
        }

        private void dgvRentals_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            /*
            if (e.RowIndex >= 0 && dgvRentals.Columns[e.ColumnIndex].Name == "btnReturn")
            {
                int rentalId = Convert.ToInt32(dgvRentals.Rows[e.RowIndex].Cells["Id"].Value);

                using (var db = new AppDbContext())
                {
                    var rental = db.Rentals.FirstOrDefault(r => r.Id == rentalId);
                    if (rental != null)
                    {
                        // Aracı tekrar müsait yap
                        var car = db.Cars.FirstOrDefault(c => c.Id == rental.CarId);
                        if (car != null)
                        {
                            car.IsAvailable = true;
                        }


                        db.SaveChanges();
                        MessageBox.Show("Araç iade edildi.");
                        LoadRentals();
                    }
                }
            }
          */
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dgvRentals.CurrentRow == null)
            {
                MessageBox.Show("Lütfen iade etmek için bir araç seçin.");
                return;
            }

            int rentalId = Convert.ToInt32(dgvRentals.CurrentRow.Cells["Id"].Value);

            using (var db = new AppDbContext())
            {
                var rental = db.Rentals.FirstOrDefault(r => r.Id == rentalId);

                if (rental == null)
                {
                    MessageBox.Show("Kiralama kaydı bulunamadı.");
                    return;
                }

                if (rental.IsReturned)
                {
                    MessageBox.Show("Bu araç zaten iade edilmiş.");
                    return;
                }

                rental.IsReturned = true;
                rental.ReturnDate = DateTime.Now;

                var car = db.Cars.FirstOrDefault(c => c.Id == rental.CarId);

                car.IsAvailable = true;

                db.SaveChanges();

                MessageBox.Show("Araç başarıyla iade edildi.");
                LoadActiveRentals();
            }
        }
    }
}
