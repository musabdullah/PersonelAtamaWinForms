namespace PersonelAtamaUygulamasi
{
    partial class Form1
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
            grpAtamaYap = new GroupBox();
            lblBirim = new Label();
            cmbBirim = new ComboBox();
            lblPersonel = new Label();
            cmbPersonel = new ComboBox();
            lblNokta = new Label();
            cmbNokta = new ComboBox();
            lblTarih = new Label();
            dtpAtamaTarihi = new DateTimePicker();
            btnTemizle = new Button();
            btnAta = new Button();
            grpPersonelEkle = new GroupBox();
            txtYeniPersonelAd = new TextBox();
            txtYeniPersonelBirim = new TextBox();
            btnPersonelEkle = new Button();
            btnPersonelGuncelle = new Button();
            grpNoktaEkle = new GroupBox();
            txtYeniNoktaAd = new TextBox();
            btnNoktaEkle = new Button();
            btnNoktaGuncelle = new Button();
            btnTakvimGoster = new Button();
            btnPersonelOzet = new Button();
            dgvAtamalar = new DataGridView();
            btnGorevDegistir = new Button();
            btnAtamayiSil = new Button();
            lblAylikFiltre = new Label();
            dtpAylikFiltre = new DateTimePicker();
            grpAtamaYap.SuspendLayout();
            grpPersonelEkle.SuspendLayout();
            grpNoktaEkle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAtamalar).BeginInit();
            SuspendLayout();
            // 
            // grpAtamaYap
            // 
            grpAtamaYap.Controls.Add(lblBirim);
            grpAtamaYap.Controls.Add(cmbBirim);
            grpAtamaYap.Controls.Add(lblPersonel);
            grpAtamaYap.Controls.Add(cmbPersonel);
            grpAtamaYap.Controls.Add(lblNokta);
            grpAtamaYap.Controls.Add(cmbNokta);
            grpAtamaYap.Controls.Add(lblTarih);
            grpAtamaYap.Controls.Add(dtpAtamaTarihi);
            grpAtamaYap.Controls.Add(btnTemizle);
            grpAtamaYap.Controls.Add(btnAta);
            grpAtamaYap.Location = new Point(12, 12);
            grpAtamaYap.Name = "grpAtamaYap";
            grpAtamaYap.Size = new Size(441, 193);
            grpAtamaYap.TabIndex = 0;
            grpAtamaYap.TabStop = false;
            grpAtamaYap.Text = "Atama Yap";
            // 
            // lblBirim
            // 
            lblBirim.Location = new Point(10, 25);
            lblBirim.Name = "lblBirim";
            lblBirim.Size = new Size(100, 20);
            lblBirim.TabIndex = 0;
            lblBirim.Text = "Birim Seçin:";
            // 
            // cmbBirim
            // 
            cmbBirim.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBirim.Location = new Point(120, 22);
            cmbBirim.Name = "cmbBirim";
            cmbBirim.Size = new Size(302, 23);
            cmbBirim.TabIndex = 1;
            cmbBirim.SelectedIndexChanged += cmbBirim_SelectedIndexChanged;
            // 
            // lblPersonel
            // 
            lblPersonel.Location = new Point(10, 60);
            lblPersonel.Name = "lblPersonel";
            lblPersonel.Size = new Size(100, 20);
            lblPersonel.TabIndex = 2;
            lblPersonel.Text = "Personel Seçin:";
            // 
            // cmbPersonel
            // 
            cmbPersonel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPersonel.Location = new Point(120, 57);
            cmbPersonel.Name = "cmbPersonel";
            cmbPersonel.Size = new Size(302, 23);
            cmbPersonel.TabIndex = 3;
            cmbPersonel.SelectedIndexChanged += cmbPersonel_SelectedIndexChanged;
            // 
            // lblNokta
            // 
            lblNokta.Location = new Point(10, 95);
            lblNokta.Name = "lblNokta";
            lblNokta.Size = new Size(100, 20);
            lblNokta.TabIndex = 4;
            lblNokta.Text = "Nokta Seçin:";
            // 
            // cmbNokta
            // 
            cmbNokta.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNokta.Location = new Point(120, 92);
            cmbNokta.Name = "cmbNokta";
            cmbNokta.Size = new Size(302, 23);
            cmbNokta.TabIndex = 5;
            cmbNokta.SelectedIndexChanged += cmbNokta_SelectedIndexChanged;
            // 
            // lblTarih
            // 
            lblTarih.Location = new Point(10, 130);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(100, 20);
            lblTarih.TabIndex = 6;
            lblTarih.Text = "Tarih Seçin:";
            // 
            // dtpAtamaTarihi
            // 
            dtpAtamaTarihi.Format = DateTimePickerFormat.Short;
            dtpAtamaTarihi.Location = new Point(120, 124);
            dtpAtamaTarihi.Name = "dtpAtamaTarihi";
            dtpAtamaTarihi.Size = new Size(302, 23);
            dtpAtamaTarihi.TabIndex = 7;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(266, 153);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(75, 23);
            btnTemizle.TabIndex = 9;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // btnAta
            // 
            btnAta.Location = new Point(347, 153);
            btnAta.Name = "btnAta";
            btnAta.Size = new Size(75, 23);
            btnAta.TabIndex = 8;
            btnAta.Text = "Atama Yap";
            btnAta.Click += btnAta_Click;
            // 
            // grpPersonelEkle
            // 
            grpPersonelEkle.Controls.Add(txtYeniPersonelAd);
            grpPersonelEkle.Controls.Add(txtYeniPersonelBirim);
            grpPersonelEkle.Controls.Add(btnPersonelEkle);
            grpPersonelEkle.Controls.Add(btnPersonelGuncelle);
            grpPersonelEkle.Location = new Point(515, 12);
            grpPersonelEkle.Name = "grpPersonelEkle";
            grpPersonelEkle.Size = new Size(400, 115);
            grpPersonelEkle.TabIndex = 1;
            grpPersonelEkle.TabStop = false;
            grpPersonelEkle.Text = "Personel İşlemleri";
            // 
            // txtYeniPersonelAd
            // 
            txtYeniPersonelAd.Location = new Point(10, 25);
            txtYeniPersonelAd.Name = "txtYeniPersonelAd";
            txtYeniPersonelAd.PlaceholderText = "Adı Soyadı";
            txtYeniPersonelAd.Size = new Size(222, 23);
            txtYeniPersonelAd.TabIndex = 0;
            // 
            // txtYeniPersonelBirim
            // 
            txtYeniPersonelBirim.Location = new Point(10, 55);
            txtYeniPersonelBirim.Name = "txtYeniPersonelBirim";
            txtYeniPersonelBirim.PlaceholderText = "Birimi";
            txtYeniPersonelBirim.Size = new Size(222, 23);
            txtYeniPersonelBirim.TabIndex = 1;
            // 
            // btnPersonelEkle
            // 
            btnPersonelEkle.Location = new Point(238, 55);
            btnPersonelEkle.Name = "btnPersonelEkle";
            btnPersonelEkle.Size = new Size(75, 23);
            btnPersonelEkle.TabIndex = 2;
            btnPersonelEkle.Text = "Ekle";
            btnPersonelEkle.Click += btnPersonelEkle_Click;
            // 
            // btnPersonelGuncelle
            // 
            btnPersonelGuncelle.Location = new Point(319, 55);
            btnPersonelGuncelle.Name = "btnPersonelGuncelle";
            btnPersonelGuncelle.Size = new Size(75, 23);
            btnPersonelGuncelle.TabIndex = 3;
            btnPersonelGuncelle.Text = "Güncelle";
            btnPersonelGuncelle.UseVisualStyleBackColor = true;
            btnPersonelGuncelle.Click += btnPersonelGuncelle_Click;
            // 
            // grpNoktaEkle
            // 
            grpNoktaEkle.Controls.Add(txtYeniNoktaAd);
            grpNoktaEkle.Controls.Add(btnNoktaEkle);
            grpNoktaEkle.Controls.Add(btnNoktaGuncelle);
            grpNoktaEkle.Location = new Point(515, 133);
            grpNoktaEkle.Name = "grpNoktaEkle";
            grpNoktaEkle.Size = new Size(400, 72);
            grpNoktaEkle.TabIndex = 2;
            grpNoktaEkle.TabStop = false;
            grpNoktaEkle.Text = "Uygulama Noktası İşlemleri";
            // 
            // txtYeniNoktaAd
            // 
            txtYeniNoktaAd.Location = new Point(10, 25);
            txtYeniNoktaAd.Name = "txtYeniNoktaAd";
            txtYeniNoktaAd.PlaceholderText = "Nokta Adı";
            txtYeniNoktaAd.Size = new Size(222, 23);
            txtYeniNoktaAd.TabIndex = 0;
            // 
            // btnNoktaEkle
            // 
            btnNoktaEkle.Location = new Point(238, 25);
            btnNoktaEkle.Name = "btnNoktaEkle";
            btnNoktaEkle.Size = new Size(75, 23);
            btnNoktaEkle.TabIndex = 1;
            btnNoktaEkle.Text = "Ekle";
            btnNoktaEkle.Click += btnNoktaEkle_Click;
            // 
            // btnNoktaGuncelle
            // 
            btnNoktaGuncelle.Location = new Point(319, 25);
            btnNoktaGuncelle.Name = "btnNoktaGuncelle";
            btnNoktaGuncelle.Size = new Size(75, 23);
            btnNoktaGuncelle.TabIndex = 2;
            btnNoktaGuncelle.Text = "Güncelle";
            btnNoktaGuncelle.UseVisualStyleBackColor = true;
            btnNoktaGuncelle.Click += btnNoktaGuncelle_Click;
            // 
            // btnTakvimGoster
            // 
            btnTakvimGoster.Location = new Point(785, 211);
            btnTakvimGoster.Name = "btnTakvimGoster";
            btnTakvimGoster.Size = new Size(130, 23);
            btnTakvimGoster.TabIndex = 3;
            btnTakvimGoster.Text = "Takvim Görünümü";
            btnTakvimGoster.Click += btnTakvimGoster_Click;
            // 
            // btnPersonelOzet
            // 
            btnPersonelOzet.Location = new Point(649, 211);
            btnPersonelOzet.Name = "btnPersonelOzet";
            btnPersonelOzet.Size = new Size(130, 23);
            btnPersonelOzet.TabIndex = 5;
            btnPersonelOzet.Text = "Personel/Birim Özeti";
            btnPersonelOzet.UseVisualStyleBackColor = true;
            btnPersonelOzet.Click += btnPersonelOzet_Click;
            // 
            // dgvAtamalar
            // 
            dgvAtamalar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAtamalar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAtamalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAtamalar.Location = new Point(0, 249);
            dgvAtamalar.Name = "dgvAtamalar";
            dgvAtamalar.ReadOnly = true;
            dgvAtamalar.Size = new Size(924, 312);
            dgvAtamalar.TabIndex = 4;
            // 
            // btnGorevDegistir
            // 
            btnGorevDegistir.Location = new Point(317, 211);
            btnGorevDegistir.Name = "btnGorevDegistir";
            btnGorevDegistir.Size = new Size(136, 23);
            btnGorevDegistir.TabIndex = 6;
            btnGorevDegistir.Text = "Atamayı Değiştir";
            btnGorevDegistir.UseVisualStyleBackColor = true;
            btnGorevDegistir.Click += btnGorevDegistir_Click;
            // 
            // btnAtamayiSil
            // 
            btnAtamayiSil.Location = new Point(198, 211);
            btnAtamayiSil.Name = "btnAtamayiSil";
            btnAtamayiSil.Size = new Size(113, 23);
            btnAtamayiSil.TabIndex = 7;
            btnAtamayiSil.Text = "Atamayı Sil";
            btnAtamayiSil.UseVisualStyleBackColor = true;
            btnAtamayiSil.Click += btnAtamayiSil_Click;
            // 
            // lblAylikFiltre
            // 
            lblAylikFiltre.Location = new Point(12, 211);
            lblAylikFiltre.Name = "lblAylikFiltre";
            lblAylikFiltre.Size = new Size(62, 23);
            lblAylikFiltre.TabIndex = 8;
            lblAylikFiltre.Text = "Ay Seçin:";
            lblAylikFiltre.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtpAylikFiltre
            // 
            dtpAylikFiltre.CustomFormat = "MMMM yyyy";
            dtpAylikFiltre.Format = DateTimePickerFormat.Custom;
            dtpAylikFiltre.Location = new Point(80, 211);
            dtpAylikFiltre.Name = "dtpAylikFiltre";
            dtpAylikFiltre.Size = new Size(112, 23);
            dtpAylikFiltre.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(924, 561);
            Controls.Add(lblAylikFiltre);
            Controls.Add(dtpAylikFiltre);
            Controls.Add(btnAtamayiSil);
            Controls.Add(btnGorevDegistir);
            Controls.Add(btnTakvimGoster);
            Controls.Add(btnPersonelOzet);
            Controls.Add(dgvAtamalar);
            Controls.Add(grpNoktaEkle);
            Controls.Add(grpPersonelEkle);
            Controls.Add(grpAtamaYap);
            MinimumSize = new Size(940, 600);
            Name = "Form1";
            Text = "Personel Atama Uygulaması";
            grpAtamaYap.ResumeLayout(false);
            grpPersonelEkle.ResumeLayout(false);
            grpPersonelEkle.PerformLayout();
            grpNoktaEkle.ResumeLayout(false);
            grpNoktaEkle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAtamalar).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox grpAtamaYap;
        private System.Windows.Forms.Label lblBirim;
        private System.Windows.Forms.ComboBox cmbBirim;
        private System.Windows.Forms.Label lblPersonel;
        private System.Windows.Forms.ComboBox cmbPersonel;
        private System.Windows.Forms.Label lblNokta;
        private System.Windows.Forms.ComboBox cmbNokta;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.DateTimePicker dtpAtamaTarihi;
        private System.Windows.Forms.Button btnAta;
        private System.Windows.Forms.GroupBox grpPersonelEkle;
        private System.Windows.Forms.TextBox txtYeniPersonelAd;
        private System.Windows.Forms.TextBox txtYeniPersonelBirim;
        private System.Windows.Forms.Button btnPersonelEkle;
        private System.Windows.Forms.GroupBox grpNoktaEkle;
        private System.Windows.Forms.TextBox txtYeniNoktaAd;
        private System.Windows.Forms.Button btnNoktaEkle;
        private System.Windows.Forms.Button btnNoktaGuncelle;
        private System.Windows.Forms.Button btnTakvimGoster;
        private System.Windows.Forms.DataGridView dgvAtamalar;
        private System.Windows.Forms.Button btnPersonelOzet;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnPersonelGuncelle;
        private System.Windows.Forms.Button btnGorevDegistir;
        private System.Windows.Forms.Button btnAtamayiSil;
        private System.Windows.Forms.Label lblAylikFiltre;
        private System.Windows.Forms.DateTimePicker dtpAylikFiltre;
    }
}