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
    public partial class FormAddCar : Form
    {
        public FormAddCar()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBrand.Text) ||
                string.IsNullOrWhiteSpace(txtModel.Text) ||
                string.IsNullOrWhiteSpace(txtPlate.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            using (var db = new AppDbContext())
            {
                var car = new Car
                {
                    Brand = txtBrand.Text,
                    Model = txtModel.Text,
                    PlateNumber = txtPlate.Text,
                    DailyPrice = numPrice.Value,
                    IsAvailable = true
                };

                db.Cars.Add(car);
                db.SaveChanges();
            }

            MessageBox.Show("Araç başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
