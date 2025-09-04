namespace PersonelAtamaUygulamasi
{
    partial class PersonelOzetFormu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblPersonelAdSoyad = new System.Windows.Forms.Label();
            this.lblBirim = new System.Windows.Forms.Label();
            this.dgvGorevListesi = new System.Windows.Forms.DataGridView();
            this.dgvAylikOzet = new System.Windows.Forms.DataGridView();
            this.lblGorevListesi = new System.Windows.Forms.Label();
            this.lblAylikOzet = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGorevListesi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAylikOzet)).BeginInit();
            this.SuspendLayout();
            // 
            // lblPersonelAdSoyad
            // 
            this.lblPersonelAdSoyad.AutoSize = true;
            this.lblPersonelAdSoyad.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPersonelAdSoyad.Location = new System.Drawing.Point(12, 9);
            this.lblPersonelAdSoyad.Name = "lblPersonelAdSoyad";
            this.lblPersonelAdSoyad.Size = new System.Drawing.Size(156, 21);
            this.lblPersonelAdSoyad.TabIndex = 0;
            this.lblPersonelAdSoyad.Text = "Personel Adı Soyadı";
            // 
            // lblBirim
            // 
            this.lblBirim.AutoSize = true;
            this.lblBirim.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblBirim.Location = new System.Drawing.Point(14, 35);
            this.lblBirim.Name = "lblBirim";
            this.lblBirim.Size = new System.Drawing.Size(48, 19);
            this.lblBirim.TabIndex = 1;
            this.lblBirim.Text = "Birimi";
            // 
            // dgvGorevListesi
            // 
            this.dgvGorevListesi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGorevListesi.Location = new System.Drawing.Point(12, 96);
            this.dgvGorevListesi.Name = "dgvGorevListesi";
            this.dgvGorevListesi.Size = new System.Drawing.Size(450, 493);
            this.dgvGorevListesi.TabIndex = 2;
            this.dgvGorevListesi.ReadOnly = true;
            this.dgvGorevListesi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            // 
            // dgvAylikOzet
            // 
            this.dgvAylikOzet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAylikOzet.Location = new System.Drawing.Point(489, 96);
            this.dgvAylikOzet.Name = "dgvAylikOzet";
            this.dgvAylikOzet.Size = new System.Drawing.Size(383, 493);
            this.dgvAylikOzet.TabIndex = 3;
            this.dgvAylikOzet.ReadOnly = true;
            this.dgvAylikOzet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            // 
            // lblGorevListesi
            // 
            this.lblGorevListesi.AutoSize = true;
            this.lblGorevListesi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblGorevListesi.Location = new System.Drawing.Point(12, 78);
            this.lblGorevListesi.Name = "lblGorevListesi";
            this.lblGorevListesi.Size = new System.Drawing.Size(110, 15);
            this.lblGorevListesi.TabIndex = 4;
            this.lblGorevListesi.Text = "Tüm Görev Listesi";
            // 
            // lblAylikOzet
            // 
            this.lblAylikOzet.AutoSize = true;
            this.lblAylikOzet.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblAylikOzet.Location = new System.Drawing.Point(489, 78);
            this.lblAylikOzet.Name = "lblAylikOzet";
            this.lblAylikOzet.Size = new System.Drawing.Size(113, 15);
            this.lblAylikOzet.TabIndex = 5;
            this.lblAylikOzet.Text = "Aylık Görev Özeti";
            // 
            // PersonelOzetFormu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 601);
            this.Controls.Add(this.lblAylikOzet);
            this.Controls.Add(this.lblGorevListesi);
            this.Controls.Add(this.dgvAylikOzet);
            this.Controls.Add(this.dgvGorevListesi);
            this.Controls.Add(this.lblBirim);
            this.Controls.Add(this.lblPersonelAdSoyad);
            this.Name = "PersonelOzetFormu";
            this.Text = "Personel Özet Ekranı";
            ((System.ComponentModel.ISupportInitialize)(this.dgvGorevListesi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAylikOzet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblPersonelAdSoyad;
        private System.Windows.Forms.Label lblBirim;
        private System.Windows.Forms.DataGridView dgvGorevListesi;
        private System.Windows.Forms.DataGridView dgvAylikOzet;
        private System.Windows.Forms.Label lblGorevListesi;
        private System.Windows.Forms.Label lblAylikOzet;
    }
}
