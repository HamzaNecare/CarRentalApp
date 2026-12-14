namespace CarRentalApp
{
    partial class FormRent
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRent));
            this.summaryPanel = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblModel = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dtStart = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.dtEnd = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.btnRent = new CarRentalApp.UI.AppButton();
            this.header = new CarRentalApp.UI.PageHeader();
            this.summaryPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // summaryPanel
            // 
            this.summaryPanel.Controls.Add(this.label1);
            this.summaryPanel.Controls.Add(this.lblBrand);
            this.summaryPanel.Controls.Add(this.label2);
            this.summaryPanel.Controls.Add(this.lblModel);
            this.summaryPanel.Controls.Add(this.label3);
            this.summaryPanel.Controls.Add(this.lblPrice);
            this.summaryPanel.BackColor = System.Drawing.Color.White;
            this.summaryPanel.Location = new System.Drawing.Point(24, 112);
            this.summaryPanel.Name = "summaryPanel";
            this.summaryPanel.Size = new System.Drawing.Size(392, 112);
            this.summaryPanel.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(103)))), ((int)(((byte)(112)))));
            this.label1.Location = new System.Drawing.Point(16, 14);
            this.label1.Name = "label1";
            this.label1.TabIndex = 0;
            this.label1.Text = "Marka";
            // 
            // lblBrand
            // 
            this.lblBrand.AutoEllipsis = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.lblBrand.Location = new System.Drawing.Point(150, 14);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(226, 20);
            this.lblBrand.TabIndex = 1;
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(103)))), ((int)(((byte)(112)))));
            this.label2.Location = new System.Drawing.Point(16, 46);
            this.label2.Name = "label2";
            this.label2.TabIndex = 2;
            this.label2.Text = "Model";
            // 
            // lblModel
            // 
            this.lblModel.AutoEllipsis = true;
            this.lblModel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.lblModel.Location = new System.Drawing.Point(150, 46);
            this.lblModel.Name = "lblModel";
            this.lblModel.Size = new System.Drawing.Size(226, 20);
            this.lblModel.TabIndex = 3;
            this.lblModel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(103)))), ((int)(((byte)(112)))));
            this.label3.Location = new System.Drawing.Point(16, 78);
            this.label3.Name = "label3";
            this.label3.TabIndex = 4;
            this.label3.Text = "Günlük ücret";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoEllipsis = true;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.lblPrice.Location = new System.Drawing.Point(150, 78);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(226, 20);
            this.lblPrice.TabIndex = 5;
            this.lblPrice.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(103)))), ((int)(((byte)(112)))));
            this.label4.Location = new System.Drawing.Point(21, 246);
            this.label4.Name = "label4";
            this.label4.TabIndex = 6;
            this.label4.Text = "Alış tarihi";
            // 
            // dtStart
            // 
            this.dtStart.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.dtStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtStart.Location = new System.Drawing.Point(24, 270);
            this.dtStart.Name = "dtStart";
            this.dtStart.Size = new System.Drawing.Size(186, 27);
            this.dtStart.TabIndex = 0;
            this.dtStart.ValueChanged += new System.EventHandler(this.dtStart_ValueChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(103)))), ((int)(((byte)(112)))));
            this.label5.Location = new System.Drawing.Point(227, 246);
            this.label5.Name = "label5";
            this.label5.TabIndex = 7;
            this.label5.Text = "İade tarihi";
            // 
            // dtEnd
            // 
            this.dtEnd.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.dtEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtEnd.Location = new System.Drawing.Point(230, 270);
            this.dtEnd.Name = "dtEnd";
            this.dtEnd.Size = new System.Drawing.Size(186, 27);
            this.dtEnd.TabIndex = 1;
            this.dtEnd.ValueChanged += new System.EventHandler(this.dtEnd_ValueChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(103)))), ((int)(((byte)(112)))));
            this.label6.Location = new System.Drawing.Point(21, 329);
            this.label6.Name = "label6";
            this.label6.TabIndex = 8;
            this.label6.Text = "Toplam";
            // 
            // lblTotalPrice
            // 
            this.lblTotalPrice.Font = new System.Drawing.Font("Segoe UI Semibold", 17.25F);
            this.lblTotalPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(95)))), ((int)(((byte)(40)))));
            this.lblTotalPrice.Location = new System.Drawing.Point(120, 320);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.Size = new System.Drawing.Size(302, 36);
            this.lblTotalPrice.TabIndex = 9;
            this.lblTotalPrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnRent
            // 
            this.btnRent.Location = new System.Drawing.Point(24, 374);
            this.btnRent.Name = "btnRent";
            this.btnRent.Size = new System.Drawing.Size(392, 42);
            this.btnRent.TabIndex = 2;
            this.btnRent.Text = "Kirala";
            this.btnRent.Click += new System.EventHandler(this.btnRent_Click);
            // 
            // header
            // 
            this.header.Dock = System.Windows.Forms.DockStyle.Top;
            this.header.Location = new System.Drawing.Point(0, 0);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(440, 92);
            this.header.Subtitle = "Tarihleri seçin, toplam ücret kendiliğinden hesaplanır.";
            this.header.TabIndex = 20;
            this.header.Title = "Aracı kiralayın";
            // 
            // FormRent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(440, 440);
            this.Controls.Add(this.summaryPanel);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dtStart);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dtEnd);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lblTotalPrice);
            this.Controls.Add(this.btnRent);
            this.Controls.Add(this.header);
            this.AcceptButton = this.btnRent;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(34)))), ((int)(((byte)(38)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "FormRent";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Araç Kiralama - Kirala";
            this.Load += new System.EventHandler(this.FormRent_Load);
            this.summaryPanel.ResumeLayout(false);
            this.summaryPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel summaryPanel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtStart;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtEnd;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblTotalPrice;
        private CarRentalApp.UI.AppButton btnRent;
        private CarRentalApp.UI.PageHeader header;
    }
}
