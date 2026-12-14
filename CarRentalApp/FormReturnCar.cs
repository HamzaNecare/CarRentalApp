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
    public partial class FormReturnCar : Form
    {
        public FormReturnCar()
        {
            InitializeComponent();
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

                dgvMyRentals.DataSource = rentals;
            }
        }


        private void FormReturnCar_Load(object sender, EventArgs e)
        {
            LoadActiveRentals();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dgvMyRentals.CurrentRow == null)
            {
                MessageBox.Show("Lütfen iade etmek için bir araç seçin.");
                return;
            }

            int rentalId = Convert.ToInt32(dgvMyRentals.CurrentRow.Cells["Id"].Value);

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
                db.SaveChanges();

                MessageBox.Show("Araç başarıyla iade edildi.");
                LoadActiveRentals();
            }
        }
    }
}
