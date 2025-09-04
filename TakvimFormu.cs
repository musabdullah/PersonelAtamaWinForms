using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace PersonelAtamaUygulamasi
{
    public partial class TakvimFormu : Form
    {
        public TakvimFormu()
        {
            InitializeComponent();
            InitializeDynamicControls();
            CizTakvim(DateTime.Now.Year, DateTime.Now.Month);
            dtpAySec.ValueChanged += new EventHandler(dtpAySec_ValueChanged);
        }

        private void dtpAySec_ValueChanged(object? sender, EventArgs e)
        {
            CizTakvim(dtpAySec.Value.Year, dtpAySec.Value.Month);
        }

        private void InitializeDynamicControls()
        {
            if (this.lvwGununAtamalari.Columns.Count == 0)
            {
                this.lvwGununAtamalari.Columns.Add("Personel", 180);
                this.lvwGununAtamalari.Columns.Add("Birim", 120);
                this.lvwGununAtamalari.Columns.Add("Görev Yeri", 150);
            }

            string[] gunler = { "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi", "Pazar" };
            foreach (string gun in gunler)
            {
                if (!this.dgvTakvim.Columns.Contains(gun.ToLower()))
                {
                    this.dgvTakvim.Columns.Add(gun.ToLower(), gun);
                }
            }
            foreach (DataGridViewColumn col in this.dgvTakvim.Columns)
            {
                col.Width = 75;
            }
        }

        private void CizTakvim(int year, int month)
        {
            dgvTakvim.Rows.Clear();
            dgvTakvim.Refresh();

            DateTime ayinIlkGunu = new DateTime(year, month, 1);
            int günSayisi = DateTime.DaysInMonth(year, month);
            int haftaninGunu = (int)ayinIlkGunu.DayOfWeek;
            if (haftaninGunu == 0) haftaninGunu = 7;
            haftaninGunu--;

            dgvTakvim.Rows.Add(6);
            int mevcutGun = 1;
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    if ((i == 0 && j < haftaninGunu) || mevcutGun > günSayisi)
                    {
                        dgvTakvim.Rows[i].Cells[j].Value = "";
                    }
                    else
                    {
                        dgvTakvim.Rows[i].Cells[j].Value = mevcutGun;
                        mevcutGun++;
                    }
                }
            }
            AtamalariIsaretle(year, month);
        }

        private void AtamalariIsaretle(int year, int month)
        {
            string ayBaslangic = new DateTime(year, month, 1).ToString("yyyy-MM-dd");
            string ayBitis = new DateTime(year, month, DateTime.DaysInMonth(year, month)).ToString("yyyy-MM-dd");
            string query = "SELECT DISTINCT SUBSTR(Tarih, 9, 2) AS Gun FROM Atamalar WHERE Tarih BETWEEN @baslangic AND @bitis";
            
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(query, 
                    new SQLiteParameter("@baslangic", ayBaslangic), 
                    new SQLiteParameter("@bitis", ayBitis));

                foreach (DataRow row in dt.Rows)
                {
                    int gun = Convert.ToInt32(row["Gun"]);
                    foreach (DataGridViewRow dgvRow in dgvTakvim.Rows)
                    {
                        foreach (DataGridViewCell cell in dgvRow.Cells)
                        {
                            if (cell.Value != null && cell.Value.ToString() == gun.ToString())
                            {
                                cell.Style.BackColor = Color.LightGreen;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Atamalar işaretlenirken hata: " + ex.Message);
            }
        }

        private void dgvTakvim_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            DataGridViewCell cell = dgvTakvim.Rows[e.RowIndex].Cells[e.ColumnIndex];
            if (cell.Value == null || string.IsNullOrEmpty(cell.Value.ToString()))
            {
                lvwGununAtamalari.Items.Clear();
                lvwGununAtamalari.Items.Add("Lütfen geçerli bir gün seçin.");
                return;
            }

            int gun = Convert.ToInt32(cell.Value);
            DateTime secilenTarih = new DateTime(dtpAySec.Value.Year, dtpAySec.Value.Month, gun);
            GununAtamalariniGoster(secilenTarih);
        }

        private void GununAtamalariniGoster(DateTime tarih)
        {
            lvwGununAtamalari.Items.Clear();
            string tarihStr = tarih.ToString("yyyy-MM-dd");
            string query = @"
                SELECT p.AdSoyad, p.Birim, un.Ad AS NoktaAdi
                FROM Atamalar a
                JOIN Personel p ON a.PersonelId = p.Id
                JOIN UygulamaNoktalari un ON a.UygulamaNoktasiId = un.Id
                WHERE a.Tarih = @tarih
                ORDER BY un.Ad, p.AdSoyad;";

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(query, new SQLiteParameter("@tarih", tarihStr));
                
                if (dt.Rows.Count == 0)
                {
                    ListViewItem noItem = new ListViewItem("Bu tarihte görevlendirme bulunamadı.");
                    lvwGununAtamalari.Items.Add(noItem);
                }
                else
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        ListViewItem item = new ListViewItem(row["AdSoyad"].ToString());
                        item.SubItems.Add(row["Birim"].ToString());
                        item.SubItems.Add(row["NoktaAdi"].ToString());
                        lvwGununAtamalari.Items.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Günün atamaları yüklenirken hata: " + ex.Message);
            }
        }
    }
}