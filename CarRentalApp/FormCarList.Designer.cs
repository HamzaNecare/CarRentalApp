namespace CarRentalApp
{
    partial class FormCarList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCarList));
            this.components = new System.ComponentModel.Container();
            this.gorselDBDataSet = new CarRentalApp.GorselDBDataSet();
            this.carsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.carsTableAdapter = new CarRentalApp.GorselDBDataSetTableAdapters.CarsTableAdapter();
            this.chkAvailableOnly = new System.Windows.Forms.CheckBox();
            this.btnRefresh = new CarRentalApp.UI.AppButton();
            this.dgvCars = new CarRentalApp.UI.AppGrid();
            this.btnDeleteCar = new CarRentalApp.UI.AppButton();
            this.btnRent = new CarRentalApp.UI.AppButton();
            this.header = new CarRentalApp.UI.PageHeader();
            ((System.ComponentModel.ISupportInitialize)(this.gorselDBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.carsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCars)).BeginInit();
            this.SuspendLayout();
            // 
            // gorselDBDataSet
            // 
            this.gorselDBDataSet.DataSetName = "GorselDBDataSet";
            this.gorselDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // carsBindingSource
            // 
            this.carsBindingSource.DataMember = "Cars";
            this.carsBindingSource.DataSource = this.gorselDBDataSet;
            // 
            // carsTableAdapter
            // 
            this.carsTableAdapter.ClearBeforeFill = true;
            // 
            // chkAvailableOnly
            // 
            this.chkAvailableOnly.AutoSize = true;
            this.chkAvailableOnly.Location = new System.Drawing.Point(24, 111);
            this.chkAvailableOnly.Name = "chkAvailableOnly";
            this.chkAvailableOnly.TabIndex = 1;
            this.chkAvailableOnly.Text = "Sadece müsait olanlar";
            this.chkAvailableOnly.CheckedChanged += new System.EventHandler(this.chkAvailableOnly_CheckedChanged);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.Kind = CarRentalApp.UI.AppButtonKind.Secondary;
            this.btnRefresh.Location = new System.Drawing.Point(860, 104);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(96, 34);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Yenile";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // dgvCars
            // 
            this.dgvCars.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCars.EmptyText = "Gösterilecek araç yok.";
            this.dgvCars.Location = new System.Drawing.Point(24, 150);
            this.dgvCars.Name = "dgvCars";
            this.dgvCars.Size = new System.Drawing.Size(932, 374);
            this.dgvCars.TabIndex = 3;
            this.dgvCars.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCars_CellDoubleClick);
            this.dgvCars.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvCars_CellFormatting);
            // 
            // btnDeleteCar
            // 
            this.btnDeleteCar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDeleteCar.Kind = CarRentalApp.UI.AppButtonKind.Danger;
            this.btnDeleteCar.Location = new System.Drawing.Point(24, 542);
            this.btnDeleteCar.Name = "btnDeleteCar";
            this.btnDeleteCar.Size = new System.Drawing.Size(130, 40);
            this.btnDeleteCar.TabIndex = 5;
            this.btnDeleteCar.Text = "Aracı sil";
            this.btnDeleteCar.Click += new System.EventHandler(this.btnDeleteCar_Click);
            // 
            // btnRent
            // 
            this.btnRent.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRent.Location = new System.Drawing.Point(826, 542);
            this.btnRent.Name = "btnRent";
            this.btnRent.Size = new System.Drawing.Size(130, 40);
            this.btnRent.TabIndex = 4;
            this.btnRent.Text = "Kirala";
            this.btnRent.Click += new System.EventHandler(this.btnRent_Click);
            // 
            // header
            // 
            this.header.Dock = System.Windows.Forms.DockStyle.Top;
            this.header.Location = new System.Drawing.Point(0, 0);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(980, 92);
            this.header.Subtitle = "Kiralamak için bir araca çift tıklayın ya da seçip Kirala düğmesine basın.";
            this.header.TabIndex = 20;
            this.header.Title = "Araçlar";
            // 
            // FormCarList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(980, 600);
            this.Controls.Add(this.chkAvailableOnly);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.dgvCars);
            this.Controls.Add(this.btnDeleteCar);
            this.Controls.Add(this.btnRent);
            this.Controls.Add(this.header);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(34)))), ((int)(((byte)(38)))));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(720, 460);
            this.Name = "FormCarList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Araç Kiralama - Araçlar";
            this.Load += new System.EventHandler(this.FormCarList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCars)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gorselDBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.carsBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private GorselDBDataSet gorselDBDataSet;
        private System.Windows.Forms.BindingSource carsBindingSource;
        private GorselDBDataSetTableAdapters.CarsTableAdapter carsTableAdapter;
        private System.Windows.Forms.CheckBox chkAvailableOnly;
        private CarRentalApp.UI.AppButton btnRefresh;
        private CarRentalApp.UI.AppGrid dgvCars;
        private CarRentalApp.UI.AppButton btnDeleteCar;
        private CarRentalApp.UI.AppButton btnRent;
        private CarRentalApp.UI.PageHeader header;
    }
}
