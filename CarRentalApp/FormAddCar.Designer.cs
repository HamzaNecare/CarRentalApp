namespace CarRentalApp
{
    partial class FormAddCar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAddCar));
            this.label1 = new System.Windows.Forms.Label();
            this.fieldBrand = new CarRentalApp.UI.FieldPanel();
            this.txtBrand = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.fieldModel = new CarRentalApp.UI.FieldPanel();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.fieldPlate = new CarRentalApp.UI.FieldPanel();
            this.txtPlate = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.fieldPrice = new CarRentalApp.UI.FieldPanel();
            this.numPrice = new System.Windows.Forms.NumericUpDown();
            this.btnSave = new CarRentalApp.UI.AppButton();
            this.header = new CarRentalApp.UI.PageHeader();
            this.fieldBrand.SuspendLayout();
            this.fieldModel.SuspendLayout();
            this.fieldPlate.SuspendLayout();
            this.fieldPrice.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(103)))), ((int)(((byte)(112)))));
            this.label1.Location = new System.Drawing.Point(21, 112);
            this.label1.Name = "label1";
            this.label1.TabIndex = 10;
            this.label1.Text = "Marka";
            // 
            // fieldBrand
            // 
            this.fieldBrand.Controls.Add(this.txtBrand);
            this.fieldBrand.Location = new System.Drawing.Point(24, 134);
            this.fieldBrand.Name = "fieldBrand";
            this.fieldBrand.Size = new System.Drawing.Size(372, 40);
            this.fieldBrand.TabIndex = 0;
            // 
            // txtBrand
            // 
            this.txtBrand.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtBrand.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.txtBrand.Location = new System.Drawing.Point(12, 10);
            this.txtBrand.Name = "txtBrand";
            this.txtBrand.Size = new System.Drawing.Size(348, 20);
            this.txtBrand.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(103)))), ((int)(((byte)(112)))));
            this.label2.Location = new System.Drawing.Point(21, 190);
            this.label2.Name = "label2";
            this.label2.TabIndex = 11;
            this.label2.Text = "Model";
            // 
            // fieldModel
            // 
            this.fieldModel.Controls.Add(this.txtModel);
            this.fieldModel.Location = new System.Drawing.Point(24, 212);
            this.fieldModel.Name = "fieldModel";
            this.fieldModel.Size = new System.Drawing.Size(372, 40);
            this.fieldModel.TabIndex = 1;
            // 
            // txtModel
            // 
            this.txtModel.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtModel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.txtModel.Location = new System.Drawing.Point(12, 10);
            this.txtModel.Name = "txtModel";
            this.txtModel.Size = new System.Drawing.Size(348, 20);
            this.txtModel.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(103)))), ((int)(((byte)(112)))));
            this.label3.Location = new System.Drawing.Point(21, 268);
            this.label3.Name = "label3";
            this.label3.TabIndex = 12;
            this.label3.Text = "Plaka";
            // 
            // fieldPlate
            // 
            this.fieldPlate.Controls.Add(this.txtPlate);
            this.fieldPlate.Location = new System.Drawing.Point(24, 290);
            this.fieldPlate.Name = "fieldPlate";
            this.fieldPlate.Size = new System.Drawing.Size(372, 40);
            this.fieldPlate.TabIndex = 2;
            // 
            // txtPlate
            // 
            this.txtPlate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPlate.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.txtPlate.Location = new System.Drawing.Point(12, 10);
            this.txtPlate.Name = "txtPlate";
            this.txtPlate.Size = new System.Drawing.Size(348, 20);
            this.txtPlate.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(103)))), ((int)(((byte)(112)))));
            this.label4.Location = new System.Drawing.Point(21, 346);
            this.label4.Name = "label4";
            this.label4.TabIndex = 13;
            this.label4.Text = "Günlük ücret (₺)";
            // 
            // fieldPrice
            // 
            this.fieldPrice.Controls.Add(this.numPrice);
            this.fieldPrice.Location = new System.Drawing.Point(24, 368);
            this.fieldPrice.Name = "fieldPrice";
            this.fieldPrice.Size = new System.Drawing.Size(372, 40);
            this.fieldPrice.TabIndex = 3;
            // 
            // numPrice
            // 
            this.numPrice.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.numPrice.DecimalPlaces = 2;
            this.numPrice.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.numPrice.Location = new System.Drawing.Point(12, 10);
            this.numPrice.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numPrice.Name = "numPrice";
            this.numPrice.Size = new System.Drawing.Size(348, 23);
            this.numPrice.TabIndex = 0;
            this.numPrice.ThousandsSeparator = true;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(24, 434);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(372, 42);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Kaydet";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // header
            // 
            this.header.Dock = System.Windows.Forms.DockStyle.Top;
            this.header.Location = new System.Drawing.Point(0, 0);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(420, 92);
            this.header.Subtitle = "Yeni araç müsait olarak kaydedilir.";
            this.header.TabIndex = 20;
            this.header.Title = "Araç ekle";
            // 
            // FormAddCar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(420, 500);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.fieldBrand);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.fieldModel);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.fieldPlate);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.fieldPrice);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.header);
            this.AcceptButton = this.btnSave;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(34)))), ((int)(((byte)(38)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "FormAddCar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Araç Kiralama - Araç ekle";
            this.fieldBrand.ResumeLayout(false);
            this.fieldBrand.PerformLayout();
            this.fieldModel.ResumeLayout(false);
            this.fieldModel.PerformLayout();
            this.fieldPlate.ResumeLayout(false);
            this.fieldPlate.PerformLayout();
            this.fieldPrice.ResumeLayout(false);
            this.fieldPrice.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private CarRentalApp.UI.FieldPanel fieldBrand;
        private System.Windows.Forms.TextBox txtBrand;
        private System.Windows.Forms.Label label2;
        private CarRentalApp.UI.FieldPanel fieldModel;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Label label3;
        private CarRentalApp.UI.FieldPanel fieldPlate;
        private System.Windows.Forms.TextBox txtPlate;
        private System.Windows.Forms.Label label4;
        private CarRentalApp.UI.FieldPanel fieldPrice;
        private System.Windows.Forms.NumericUpDown numPrice;
        private CarRentalApp.UI.AppButton btnSave;
        private CarRentalApp.UI.PageHeader header;
    }
}
