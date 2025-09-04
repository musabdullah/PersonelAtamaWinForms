namespace PersonelAtamaUygulamasi
{
    partial class BirimOzetFormu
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
            this.lblBirimAdi = new System.Windows.Forms.Label();
            this.dgvGorevListesi = new System.Windows.Forms.DataGridView();
            this.dgvAylikOzet = new System.Windows.Forms.DataGridView();
            this.lblGorevListesi = new System.Windows.Forms.Label();
            this.lblAylikOzet = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGorevListesi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAylikOzet)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBirimAdi
            // 
            this.lblBirimAdi.AutoSize = true;
            this.lblBirimAdi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblBirimAdi.Location = new System.Drawing.Point(12, 9);
            this.lblBirimAdi.Name = "lblBirimAdi";
            this.lblBirimAdi.Size = new System.Drawing.Size(83, 21);
            this.lblBirimAdi.TabIndex = 0;
            this.lblBirimAdi.Text = "Birim Adı";
            // 
            // dgvGorevListesi
            // 
            this.dgvGorevListesi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGorevListesi.Location = new System.Drawing.Point(12, 65);
            this.dgvGorevListesi.Name = "dgvGorevListesi";
            this.dgvGorevListesi.Size = new System.Drawing.Size(550, 524);
            this.dgvGorevListesi.TabIndex = 2;
            this.dgvGorevListesi.ReadOnly = true;
            this.dgvGorevListesi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            // 
            // dgvAylikOzet
            // 
            this.dgvAylikOzet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAylikOzet.Location = new System.Drawing.Point(580, 65);
            this.dgvAylikOzet.Name = "dgvAylikOzet";
            this.dgvAylikOzet.Size = new System.Drawing.Size(292, 524);
            this.dgvAylikOzet.TabIndex = 3;
            this.dgvAylikOzet.ReadOnly = true;
            this.dgvAylikOzet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            // 
            // lblGorevListesi
            // 
            this.lblGorevListesi.AutoSize = true;
            this.lblGorevListesi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblGorevListesi.Location = new System.Drawing.Point(12, 47);
            this.lblGorevListesi.Name = "lblGorevListesi";
            this.lblGorevListesi.Size = new System.Drawing.Size(142, 15);
            this.lblGorevListesi.TabIndex = 4;
            this.lblGorevListesi.Text = "Birimin Tüm Görevleri";
            // 
            // lblAylikOzet
            // 
            this.lblAylikOzet.AutoSize = true;
            this.lblAylikOzet.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblAylikOzet.Location = new System.Drawing.Point(580, 47);
            this.lblAylikOzet.Name = "lblAylikOzet";
            this.lblAylikOzet.Size = new System.Drawing.Size(113, 15);
            this.lblAylikOzet.TabIndex = 5;
            this.lblAylikOzet.Text = "Aylık Görev Özeti";
            // 
            // BirimOzetFormu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 601);
            this.Controls.Add(this.lblAylikOzet);
            this.Controls.Add(this.lblGorevListesi);
            this.Controls.Add(this.dgvAylikOzet);
            this.Controls.Add(this.dgvGorevListesi);
            this.Controls.Add(this.lblBirimAdi);
            this.Name = "BirimOzetFormu";
            this.Text = "Birim Özet Ekranı";
            ((System.ComponentModel.ISupportInitialize)(this.dgvGorevListesi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAylikOzet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblBirimAdi;
        private System.Windows.Forms.DataGridView dgvGorevListesi;
        private System.Windows.Forms.DataGridView dgvAylikOzet;
        private System.Windows.Forms.Label lblGorevListesi;
        private System.Windows.Forms.Label lblAylikOzet;
    }
}
