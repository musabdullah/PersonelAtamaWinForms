using System;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Data;

namespace PersonelAtamaUygulamasi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            string version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "Bilinmiyor";
            this.Text = $"Personel Atama Uygulaması (Versiyon: {version})";
            InitializeDatabase();
            LoadBirimler();
            LoadNoktalar();
            dtpAylikFiltre.ValueChanged += new EventHandler(dtpAylikFiltre_ValueChanged);
            LoadAtamalar(DateTime.Now.Year, DateTime.Now.Month);
        }

        private void dtpAylikFiltre_ValueChanged(object? sender, EventArgs e)
        {
            LoadAtamalar(dtpAylikFiltre.Value.Year, dtpAylikFiltre.Value.Month);
        }

        private void InitializeDatabase()
        {
            if (!File.Exists(DatabaseHelper.DbPath))
            {
                SQLiteConnection.CreateFile(DatabaseHelper.DbPath);
            }

            try
            {
                string createPersonelTable = @"
                CREATE TABLE IF NOT EXISTS Personel (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    AdSoyad TEXT NOT NULL,
                    Birim TEXT NOT NULL
                );";
                DatabaseHelper.ExecuteNonQuery(createPersonelTable);

                string createNoktaTable = @"
                CREATE TABLE IF NOT EXISTS UygulamaNoktalari (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Ad TEXT NOT NULL UNIQUE
                );";
                DatabaseHelper.ExecuteNonQuery(createNoktaTable);

                string createAtamaTable = @"
                CREATE TABLE IF NOT EXISTS Atamalar (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    PersonelId INTEGER,
                    UygulamaNoktasiId INTEGER,
                    Tarih TEXT NOT NULL,
                    FOREIGN KEY(PersonelId) REFERENCES Personel(Id),
                    FOREIGN KEY(UygulamaNoktasiId) REFERENCES UygulamaNoktalari(Id)
                );";
                DatabaseHelper.ExecuteNonQuery(createAtamaTable);

                string createIndexes = @"
                CREATE INDEX IF NOT EXISTS idx_atamalar_personel_id ON Atamalar (PersonelId);
                CREATE INDEX IF NOT EXISTS idx_atamalar_nokta_id ON Atamalar (UygulamaNoktasiId);
                CREATE INDEX IF NOT EXISTS idx_atamalar_tarih ON Atamalar (Tarih);
                CREATE INDEX IF NOT EXISTS idx_personel_birim ON Personel (Birim);
                ";
                DatabaseHelper.ExecuteNonQuery(createIndexes);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı başlatılırken hata oluştu: " + ex.Message);
            }
        }

        private void LoadBirimler()
        {
            cmbBirim.Items.Clear();
            string query = "SELECT DISTINCT Birim FROM Personel ORDER BY Birim;";
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                foreach (DataRow row in dt.Rows)
                {
                    var birim = Convert.ToString(row["Birim"]);
                    if (!string.IsNullOrEmpty(birim))
                    {
                        cmbBirim.Items.Add(birim);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Birimler yüklenirken hata: " + ex.Message);
            }
        }

        private void LoadPersonelByBirim(string birim)
        {
            cmbPersonel.DataSource = null;
            cmbPersonel.Items.Clear();
            string query = "SELECT Id, AdSoyad FROM Personel WHERE Birim = @birim ORDER BY AdSoyad;";
            var dataSource = new List<KeyValuePair<int, string>>();
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(query, new SQLiteParameter("@birim", birim));
                foreach(DataRow row in dt.Rows)
                {
                    dataSource.Add(new KeyValuePair<int, string>(Convert.ToInt32(row["Id"]), Convert.ToString(row["AdSoyad"]) ?? string.Empty));
                }
                cmbPersonel.DataSource = new BindingSource(dataSource, null);
                cmbPersonel.DisplayMember = "Value";
                cmbPersonel.ValueMember = "Key";
                cmbPersonel.SelectedIndex = -1;
                cmbPersonel.Text = "Lütfen personel seçin...";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Personel yüklenirken hata: " + ex.Message);
            }
        }

        private void LoadNoktalar()
        {
            cmbNokta.DataSource = null;
            cmbNokta.Items.Clear();
            string query = "SELECT Id, Ad FROM UygulamaNoktalari ORDER BY Ad;";
            var dataSource = new List<KeyValuePair<int, string>>();
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                foreach(DataRow row in dt.Rows)
                {
                    dataSource.Add(new KeyValuePair<int, string>(Convert.ToInt32(row["Id"]), Convert.ToString(row["Ad"]) ?? string.Empty));
                }
                cmbNokta.DataSource = new BindingSource(dataSource, null);
                cmbNokta.DisplayMember = "Value";
                cmbNokta.ValueMember = "Key";
                cmbNokta.SelectedIndex = -1;
                cmbNokta.Text = "Lütfen nokta seçin...";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Noktalar yüklenirken hata: " + ex.Message);
            }
        }

        private void LoadAtamalar(int year, int month)
        {
            string yearMonth = $"{year}-{month:D2}";
            string query = @"
                SELECT a.Id AS AtamaId, a.PersonelId, a.UygulamaNoktasiId, a.Tarih, p.AdSoyad, p.Birim, un.Ad AS NoktaAdi
                FROM Atamalar a
                JOIN Personel p ON a.PersonelId = p.Id
                JOIN UygulamaNoktalari un ON a.UygulamaNoktasiId = un.Id
                WHERE strftime('%Y-%m', a.Tarih) = @yearMonth
                ORDER BY a.Tarih DESC, un.Ad, p.AdSoyad;";
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(query, new SQLiteParameter("@yearMonth", yearMonth));
                dgvAtamalar.DataSource = dt;

                // Kolon başlıklarını ayarla
                dgvAtamalar.Columns["Tarih"].HeaderText = "Tarih";
                dgvAtamalar.Columns["AdSoyad"].HeaderText = "Adı Soyadı";
                dgvAtamalar.Columns["Birim"].HeaderText = "Birimi";
                dgvAtamalar.Columns["NoktaAdi"].HeaderText = "Atandığı Nokta";

                // Id kolonlarını gizle
                dgvAtamalar.Columns["AtamaId"].Visible = false;
                dgvAtamalar.Columns["PersonelId"].Visible = false;
                dgvAtamalar.Columns["UygulamaNoktasiId"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Atamalar yüklenirken hata: " + ex.Message);
            }
        }

        private void cmbBirim_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBirim.SelectedItem is string selectedBirim)
            {
                LoadPersonelByBirim(selectedBirim);
            }
        }

        private void cmbNokta_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbNokta.SelectedItem != null && cmbNokta.SelectedIndex != -1)
            {
                var selectedNokta = (KeyValuePair<int, string>)cmbNokta.SelectedItem;
                txtYeniNoktaAd.Text = selectedNokta.Value;
            }
            else
            {
                txtYeniNoktaAd.Clear();
            }
        }

        private void btnPersonelEkle_Click(object sender, EventArgs e)
        {
            string yeniPersonelAd = txtYeniPersonelAd.Text.Trim();
            string yeniPersonelBirim = txtYeniPersonelBirim.Text.Trim();

            if (string.IsNullOrWhiteSpace(yeniPersonelAd) || string.IsNullOrWhiteSpace(yeniPersonelBirim))
            {
                MessageBox.Show("Personel adı ve birimi boş olamaz.");
                return;
            }

            try
            {
                // Mevcut personeli kontrol et
                string checkQuery = "SELECT COUNT(*) FROM Personel WHERE AdSoyad = @ad";
                long existingCount = (long)DatabaseHelper.ExecuteScalar(checkQuery, new SQLiteParameter("@ad", yeniPersonelAd));

                if (existingCount > 0)
                {
                    MessageBox.Show("Bu isimde bir personel zaten mevcut. Lütfen farklı bir isim girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Yeni personeli ekle
                string insertQuery = "INSERT INTO Personel (AdSoyad, Birim) VALUES (@ad, @birim);";
                DatabaseHelper.ExecuteNonQuery(insertQuery,
                    new SQLiteParameter("@ad", yeniPersonelAd),
                    new SQLiteParameter("@birim", yeniPersonelBirim));

                MessageBox.Show("Personel başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtYeniPersonelAd.Clear();
                txtYeniPersonelBirim.Clear();
                LoadBirimler();
                LoadAtamalar(dtpAylikFiltre.Value.Year, dtpAylikFiltre.Value.Month);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Personel eklenirken hata: " + ex.Message);
            }
        }

        private void btnNoktaEkle_Click(object sender, EventArgs e)
        {
            string yeniNoktaAdi = txtYeniNoktaAd.Text.Trim();
            if (string.IsNullOrWhiteSpace(yeniNoktaAdi))
            {
                MessageBox.Show("Nokta adı boş olamaz.");
                return;
            }

            try
            {
                string checkQuery = "SELECT COUNT(1) FROM UygulamaNoktalari WHERE Ad = @ad";
                long existingCount = (long)DatabaseHelper.ExecuteScalar(checkQuery, new SQLiteParameter("@ad", yeniNoktaAdi));
                if (existingCount > 0)
                {
                    MessageBox.Show("Bu isimde bir uygulama noktası zaten mevcut.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string insertQuery = "INSERT INTO UygulamaNoktalari (Ad) VALUES (@ad);";
                DatabaseHelper.ExecuteNonQuery(insertQuery, new SQLiteParameter("@ad", yeniNoktaAdi));
                MessageBox.Show("Uygulama noktası başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtYeniNoktaAd.Clear();
                LoadNoktalar();
                LoadAtamalar(dtpAylikFiltre.Value.Year, dtpAylikFiltre.Value.Month);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nokta eklenirken hata: " + ex.Message);
            }
        }

        private void btnNoktaGuncelle_Click(object sender, EventArgs e)
        {
            if (cmbNokta.SelectedItem == null || cmbNokta.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen güncellemek için bir nokta seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedNokta = (KeyValuePair<int, string>)cmbNokta.SelectedItem;
            int noktaId = selectedNokta.Key;
            string yeniNoktaAdi = txtYeniNoktaAd.Text.Trim();

            if (string.IsNullOrWhiteSpace(yeniNoktaAdi))
            {
                MessageBox.Show("Nokta adı boş olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (yeniNoktaAdi.Equals(selectedNokta.Value, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Yeni nokta adı mevcut adıyla aynı. Değişiklik yapılmadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                string checkQuery = "SELECT COUNT(1) FROM UygulamaNoktalari WHERE Ad = @ad AND Id != @id";
                long existingCount = (long)DatabaseHelper.ExecuteScalar(checkQuery,
                    new SQLiteParameter("@ad", yeniNoktaAdi),
                    new SQLiteParameter("@id", noktaId));

                if (existingCount > 0)
                {
                    MessageBox.Show("Bu isimde başka bir uygulama noktası zaten mevcut.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string updateQuery = "UPDATE UygulamaNoktalari SET Ad = @ad WHERE Id = @id;";
                DatabaseHelper.ExecuteNonQuery(updateQuery,
                    new SQLiteParameter("@ad", yeniNoktaAdi),
                    new SQLiteParameter("@id", noktaId));

                MessageBox.Show("Uygulama noktası başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtYeniNoktaAd.Clear();
                LoadNoktalar();
                LoadAtamalar(dtpAylikFiltre.Value.Year, dtpAylikFiltre.Value.Month);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nokta güncellenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAta_Click(object sender, EventArgs e)
        {
            if (cmbPersonel.SelectedItem == null || cmbNokta.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir personel ve bir uygulama noktası seçin.");
                return;
            }

            var selectedPersonel = cmbPersonel.SelectedItem as KeyValuePair<int, string>?;
            var selectedNokta = cmbNokta.SelectedItem as KeyValuePair<int, string>?;

            if (selectedPersonel == null || selectedNokta == null)
            {
                MessageBox.Show("Personel veya Nokta seçiminde bir hata oluştu. Lütfen tekrar deneyin.");
                return;
            }

            int personelId = selectedPersonel.Value.Key;
            int noktaId = selectedNokta.Value.Key;
            string tarih = dtpAtamaTarihi.Value.ToString("yyyy-MM-dd");

            if (DatabaseHelper.NoktaTarihKombinasyonuVarMi(noktaId, tarih))
            {
                MessageBox.Show("Bu uygulama noktasında bu tarihte zaten başka bir personel görevli. Lütfen farklı bir tarih veya nokta seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "INSERT INTO Atamalar (PersonelId, UygulamaNoktasiId, Tarih) VALUES (@personelId, @noktaId, @tarih);";
            try
            {
                DatabaseHelper.ExecuteNonQuery(query, 
                    new SQLiteParameter("@personelId", personelId), 
                    new SQLiteParameter("@noktaId", noktaId), 
                    new SQLiteParameter("@tarih", tarih));
                
                MessageBox.Show("Atama başarıyla yapıldı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAtamalar(dtpAylikFiltre.Value.Year, dtpAylikFiltre.Value.Month);
                btnTemizle_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Atama yapılırken hata: " + ex.Message);
            }
        }
        
        private void btnTakvimGoster_Click(object sender, EventArgs e)
        {
            TakvimFormu takvimFormu = new TakvimFormu();
            takvimFormu.Show();
        }

        private void btnPersonelOzet_Click(object sender, EventArgs e)
        {
            if (cmbPersonel.SelectedItem != null && cmbPersonel.SelectedIndex != -1)
            {
                var selectedPersonel = (KeyValuePair<int, string>)cmbPersonel.SelectedItem;
                int personelId = selectedPersonel.Key;
                PersonelOzetFormu ozetFormu = new PersonelOzetFormu(personelId);
                ozetFormu.Show();
            }
            else if (cmbBirim.SelectedItem is string birimAdi)
            {
                BirimOzetFormu birimOzetFormu = new BirimOzetFormu(birimAdi);
                birimOzetFormu.Show();
            }
            else
            {
                MessageBox.Show("Lütfen bir personel veya birim seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            // Atama Yap GroupBox
            cmbBirim.SelectedIndex = -1;
            cmbPersonel.DataSource = null;
            cmbPersonel.Items.Clear();
            cmbNokta.SelectedIndex = -1;
            dtpAtamaTarihi.Value = DateTime.Now;

            // Personel İşlemleri GroupBox
            txtYeniPersonelAd.Clear();
            txtYeniPersonelBirim.Clear();

            // Uygulama Noktası İşlemleri GroupBox
            txtYeniNoktaAd.Clear();
        }

        private void cmbPersonel_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPersonel.SelectedItem != null && cmbPersonel.SelectedIndex != -1)
            {
                var selectedPersonel = cmbPersonel.SelectedItem as KeyValuePair<int, string>?;
                if (selectedPersonel != null)
                {
                    int personelId = selectedPersonel.Value.Key;
                    string query = "SELECT AdSoyad, Birim FROM Personel WHERE Id = @id";
                    try
                    {
                        DataTable dt = DatabaseHelper.ExecuteQuery(query, new SQLiteParameter("@id", personelId));
                        if (dt.Rows.Count > 0)
                        {
                            txtYeniPersonelAd.Text = dt.Rows[0]["AdSoyad"].ToString();
                            txtYeniPersonelBirim.Text = dt.Rows[0]["Birim"].ToString();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Personel bilgileri yüklenirken hata: " + ex.Message);
                    }
                }
            }
            else
            {
                // Clear textboxes if no person is selected or selection is cleared
                txtYeniPersonelAd.Clear();
                txtYeniPersonelBirim.Clear();
            }
        }

        private void btnPersonelGuncelle_Click(object sender, EventArgs e)
        {
            if (cmbPersonel.SelectedItem == null || cmbPersonel.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen güncellemek için bir personel seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedPersonel = cmbPersonel.SelectedItem as KeyValuePair<int, string>?;
            if (selectedPersonel == null)
            {
                MessageBox.Show("Seçilen personel bilgisi alınamadı. Lütfen tekrar deneyin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int personelId = selectedPersonel.Value.Key;
            string yeniAdSoyad = txtYeniPersonelAd.Text.Trim();
            string yeniBirim = txtYeniPersonelBirim.Text.Trim();

            if (string.IsNullOrWhiteSpace(yeniAdSoyad) || string.IsNullOrWhiteSpace(yeniBirim))
            {
                MessageBox.Show("Personel adı ve birimi boş olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmation = MessageBox.Show("Personel bilgileri güncellenecektir. Onaylıyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmation == DialogResult.Yes)
            {
                try
                {
                    // Check for duplicate name if name is changed and it's not the current person
                    string checkQuery = "SELECT COUNT(*) FROM Personel WHERE AdSoyad = @ad AND Id != @id";
                    long existingCount = (long)DatabaseHelper.ExecuteScalar(checkQuery,
                        new SQLiteParameter("@ad", yeniAdSoyad),
                        new SQLiteParameter("@id", personelId));

                    if (existingCount > 0)
                    {
                        MessageBox.Show("Bu isimde başka bir personel zaten mevcut. Lütfen farklı bir isim girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string updateQuery = "UPDATE Personel SET AdSoyad = @ad, Birim = @birim WHERE Id = @id;";
                    DatabaseHelper.ExecuteNonQuery(updateQuery,
                        new SQLiteParameter("@ad", yeniAdSoyad),
                        new SQLiteParameter("@birim", yeniBirim),
                        new SQLiteParameter("@id", personelId));

                    MessageBox.Show("Personel bilgileri başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Refresh relevant lists
                    string guncellenenBirim = yeniBirim;
                    txtYeniPersonelAd.Clear();
                    txtYeniPersonelBirim.Clear();

                    LoadBirimler();
                    cmbBirim.SelectedItem = guncellenenBirim;

                    LoadAtamalar(dtpAylikFiltre.Value.Year, dtpAylikFiltre.Value.Month);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Personel güncellenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnGorevDegistir_Click(object sender, EventArgs e)
        {
            if (dgvAtamalar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen değiştirmek istediğiniz atamayı listeden seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var selectedRow = dgvAtamalar.SelectedRows[0];
                int atamaId = Convert.ToInt32(selectedRow.Cells["AtamaId"].Value);
                int mevcutPersonelId = Convert.ToInt32(selectedRow.Cells["PersonelId"].Value);

                using (var degistirForm = new GorevDegistirForm(atamaId, mevcutPersonelId))
                {
                    if (degistirForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadAtamalar(dtpAylikFiltre.Value.Year, dtpAylikFiltre.Value.Month);
                        MessageBox.Show("Atama başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Atama bilgileri alınırken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAtamayiSil_Click(object sender, EventArgs e)
        {
            if (dgvAtamalar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz atamayı listeden seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmation = MessageBox.Show("Seçili atamayı silmek istediğinizden emin misiniz? Bu işlem geri alınamaz.", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmation == DialogResult.Yes)
            {
                try
                {
                    var selectedRow = dgvAtamalar.SelectedRows[0];
                    int atamaId = Convert.ToInt32(selectedRow.Cells["AtamaId"].Value);

                    DatabaseHelper.DeleteAtama(atamaId);
                    LoadAtamalar(dtpAylikFiltre.Value.Year, dtpAylikFiltre.Value.Month);

                    MessageBox.Show("Atama başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Atama silinirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }

    
}