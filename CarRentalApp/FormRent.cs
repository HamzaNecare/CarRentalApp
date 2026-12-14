using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Infrastructure;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CarRentalApp.Models;

namespace CarRentalApp
{
    public partial class FormRent : Form
    {
        private readonly Car _selectedCar;

        public FormRent(Car car)
        {
            InitializeComponent();
            _selectedCar = car;
        }

        private void FormRent_Load(object sender, EventArgs e)
        {
            lblBrand.Text = _selectedCar.Brand;
            lblModel.Text = _selectedCar.Model;
            lblPrice.Text = _selectedCar.DailyPrice.ToString("C");

            dtStart.Value = DateTime.Today;
            dtEnd.Value = DateTime.Today.AddDays(1);

            CalculateTotal();
        }

        private void CalculateTotal()
        {
            var days = (dtEnd.Value - dtStart.Value).Days;
            if (days < 1)
                days = 1;

            var total = days * _selectedCar.DailyPrice;
            lblTotalPrice.Text = total.ToString("C");
        }

        private void dtStart_ValueChanged(object sender, EventArgs e)
        {
            dtEnd.MinDate = dtStart.Value.AddDays(1);

            CalculateTotal();
        }

        private void dtEnd_ValueChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        private void btnRent_Click(object sender, EventArgs e)
        {
            using (var db = new AppDbContext())
            {
                var rental = new Rental
                {
                    CarId = _selectedCar.Id,
                    UserId = UserSession.CurrentUser.Id,
                    RentDate = dtStart.Value,
                    ReturnDate = dtEnd.Value,
                    IsReturned = false,
                    TotalPrice = decimal.Parse(lblTotalPrice.Text, System.Globalization.NumberStyles.Currency)
                };

                db.Rentals.Add(rental);

                // Aracı pasif yap
                var carToUpdate = db.Cars.Find(_selectedCar.Id);
                carToUpdate.IsAvailable = false;

                db.SaveChanges();
            }

            MessageBox.Show("Araç başarıyla kiralandı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
