using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CarRentalApp.UI;

namespace CarRentalApp
{
    public partial class FormCarList : Form
    {
        public FormCarList()
        {
            InitializeComponent();
        }

        private void FormCarList_Load(object sender, EventArgs e)
        {
            var user = UserSession.CurrentUser;
            if (user.Role != "admin")
            {
                btnDeleteCar.Visible = false;
            }
            LoadCars();
        }

        private void LoadCars()
        {

            using (var db = new AppDbContext())
            {

                var cars = db.Cars
                    .Where(c => !chkAvailableOnly.Checked || c.IsAvailable)
                    .Select(c => new
                    {
                        c.Id,
                        Marka = c.Brand,
                        Model = c.Model,
                        Plaka = c.PlateNumber,
                        GünlükÜcret = c.DailyPrice,
                        Durum = c.IsAvailable ? "Müsait" : "Kiralanmış"
                    })
                    .ToList();

                dgvCars.DataSource = cars;
                dgvCars.Columns["Id"].Visible = false;
                dgvCars.SetColumn("GünlükÜcret", "Günlük ücret", "C2", alignRight: true);
            }
        }

        private void dgvCars_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvCars.Columns[e.ColumnIndex].Name != "Durum") return;

            var color = Equals(e.Value, "Müsait") ? Theme.Success : Theme.Muted;
            e.CellStyle.ForeColor = color;
            e.CellStyle.SelectionForeColor = color;
            e.CellStyle.Font = Theme.BodyStrong;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCars();
        }

        private void chkAvailableOnly_CheckedChanged(object sender, EventArgs e)
        {
            LoadCars();
        }

        private void dgvCars_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                RentCar(Convert.ToInt32(dgvCars.Rows[e.RowIndex].Cells["Id"].Value));
            }
        }

        private void btnRent_Click(object sender, EventArgs e)
        {
            if (dgvCars.CurrentRow == null)
            {
                MessageBox.Show("Lütfen kiralamak için bir araç seçin.");
                return;
            }

            RentCar(Convert.ToInt32(dgvCars.CurrentRow.Cells["Id"].Value));
        }

        private void RentCar(int carId)
        {
            using (var db = new AppDbContext())
            {
                var car = db.Cars.Find(carId);
                if (car != null && car.IsAvailable)
                {
                    FormRent frm = new FormRent(car);
                    frm.ShowDialog();
                    LoadCars();
                }
                else
                {
                    MessageBox.Show("Bu araç kiralanmış!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnDeleteCar_Click(object sender, EventArgs e)
        {
            if (dgvCars.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silmek için bir araç seçin.");
                return;
            }

            int carId = Convert.ToInt32(dgvCars.CurrentRow.Cells["Id"].Value);

            using (var db = new AppDbContext())
            {
                var car = db.Cars.FirstOrDefault(c => c.Id == carId);
                if (car != null)
                {
                    //bool isRented = db.Rentals.Any(r => r.CarId == carId);
                    bool isRented = car.IsAvailable;
                    if (!isRented)
                    {
                        MessageBox.Show("Bu araç kiralanmış. Silinemez.");
                        return;
                    }

                    db.Cars.Remove(car);
                    db.SaveChanges();
                    MessageBox.Show("Araç başarıyla silindi.");
                    LoadCars();
                }
            }
        }
    }
}
