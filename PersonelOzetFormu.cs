using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace PersonelAtamaUygulamasi
{
    public partial class PersonelOzetFormu : Form
    {
        private int personelId;

        public PersonelOzetFormu(int personelId)
        {
            InitializeComponent();
            this.personelId = personelId;
            LoadAllData();
        }

        private void LoadAllData()
        {
            try
            {
                LoadPersonelBilgileri();
                LoadGorevListesi();
                LoadAylikOzet();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Özet verileri yüklenirken bir hata oluştu: " + ex.Message);
            }
        }

        private void LoadPersonelBilgileri()
        {
            string query = "SELECT AdSoyad, Birim FROM Personel WHERE Id = @id";
            DataTable dt = DatabaseHelper.ExecuteQuery(query, new SQLiteParameter("@id", this.personelId));

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                lblPersonelAdSoyad.Text = row["AdSoyad"].ToString();
                lblBirim.Text = row["Birim"].ToString();
                this.Text = $"{row["AdSoyad"]} - Özet Ekranı";
            }
        }

        private void LoadGorevListesi()
        {
            string query = @"
                SELECT a.Tarih, un.Ad AS NoktaAdi
                FROM Atamalar a
                JOIN UygulamaNoktalari un ON a.UygulamaNoktasiId = un.Id
                WHERE a.PersonelId = @personelId
                ORDER BY a.Tarih DESC;";
            
            DataTable dt = DatabaseHelper.ExecuteQuery(query, new SQLiteParameter("@personelId", this.personelId));
            dgvGorevListesi.DataSource = dt;
            dgvGorevListesi.Columns["Tarih"].HeaderText = "Tarih";
            dgvGorevListesi.Columns["NoktaAdi"].HeaderText = "Görev Yeri";
        }

        private void LoadAylikOzet()
        {
            string query = @"
                SELECT strftime('%Y-%m', Tarih) AS Ay, COUNT(*) AS GorevSayisi
                FROM Atamalar
                WHERE PersonelId = @personelId
                GROUP BY strftime('%Y-%m', Tarih)
                ORDER BY Ay DESC;";

            DataTable dt = DatabaseHelper.ExecuteQuery(query, new SQLiteParameter("@personelId", this.personelId));
            dgvAylikOzet.DataSource = dt;
            dgvAylikOzet.Columns["Ay"].HeaderText = "Ay";
            dgvAylikOzet.Columns["GorevSayisi"].HeaderText = "Görev Sayısı";
        }
    }
}
