using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace PersonelAtamaUygulamasi
{
    public partial class BirimOzetFormu : Form
    {
        private string birimAdi;

        public BirimOzetFormu(string birimAdi)
        {
            InitializeComponent();
            this.birimAdi = birimAdi;
            LoadAllData();
        }

        private void LoadAllData()
        {
            try
            {
                LoadBirimBilgileri();
                LoadGorevListesi();
                LoadAylikOzet();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Birim özet verileri yüklenirken bir hata oluştu: " + ex.Message);
            }
        }

        private void LoadBirimBilgileri()
        {
            lblBirimAdi.Text = this.birimAdi;
            this.Text = $"{this.birimAdi} - Birim Özet Ekranı";
        }

        private void LoadGorevListesi()
        {
            string query = @"
                SELECT a.Tarih, p.AdSoyad, un.Ad AS NoktaAdi
                FROM Atamalar a
                JOIN Personel p ON a.PersonelId = p.Id
                JOIN UygulamaNoktalari un ON a.UygulamaNoktasiId = un.Id
                WHERE p.Birim = @birim
                ORDER BY a.Tarih DESC, p.AdSoyad;";
            
            DataTable dt = DatabaseHelper.ExecuteQuery(query, new SQLiteParameter("@birim", this.birimAdi));
            dgvGorevListesi.DataSource = dt;
            dgvGorevListesi.Columns["Tarih"].HeaderText = "Tarih";
            dgvGorevListesi.Columns["AdSoyad"].HeaderText = "Personel";
            dgvGorevListesi.Columns["NoktaAdi"].HeaderText = "Görev Yeri";
        }

        private void LoadAylikOzet()
        {
            string query = @"
                SELECT strftime('%Y-%m', a.Tarih) AS Ay, COUNT(*) AS GorevSayisi
                FROM Atamalar a
                JOIN Personel p ON a.PersonelId = p.Id
                WHERE p.Birim = @birim
                GROUP BY strftime('%Y-%m', a.Tarih)
                ORDER BY Ay DESC;";
            
            DataTable dt = DatabaseHelper.ExecuteQuery(query, new SQLiteParameter("@birim", this.birimAdi));
            dgvAylikOzet.DataSource = dt;
            dgvAylikOzet.Columns["Ay"].HeaderText = "Ay";
            dgvAylikOzet.Columns["GorevSayisi"].HeaderText = "Toplam Görev";
        }
    }
}
