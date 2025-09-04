using System;
using System.Data;
using System.Data.SQLite;
using System.Collections.Generic;
using System.Windows.Forms;

namespace PersonelAtamaUygulamasi
{
    public class GorevDegistirForm : Form
    {
        private readonly int atamaId;
        private ComboBox cmbYeniPersonel = null!;
        private Button btnGuncelle = null!;
        private Button btnIptal = null!;

        public GorevDegistirForm(int atamaId, int mevcutPersonelId)
        {
            this.atamaId = atamaId;

            InitializeComponent();
            LoadAllPersonel();

            cmbYeniPersonel.SelectedValue = mevcutPersonelId;
        }

        private void InitializeComponent()
        {
            this.Text = "Personeli Değiştir";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ClientSize = new System.Drawing.Size(380, 110);

            var lblPersonel = new Label() { Text = "Yeni Personel:", Location = new System.Drawing.Point(10, 20), Size = new System.Drawing.Size(100, 23) };
            cmbYeniPersonel = new ComboBox() { Location = new System.Drawing.Point(120, 20), Size = new System.Drawing.Size(240, 23), DropDownStyle = ComboBoxStyle.DropDownList };

            btnGuncelle = new Button() { Text = "Güncelle", Location = new System.Drawing.Point(190, 60), Size = new System.Drawing.Size(80, 25), DialogResult = DialogResult.OK };
            btnIptal = new Button() { Text = "İptal", Location = new System.Drawing.Point(280, 60), Size = new System.Drawing.Size(80, 25), DialogResult = DialogResult.Cancel };

            btnGuncelle.Click += BtnGuncelle_Click;
            
            this.AcceptButton = btnGuncelle;
            this.CancelButton = btnIptal;

            this.Controls.Add(lblPersonel);
            this.Controls.Add(cmbYeniPersonel);
            this.Controls.Add(btnGuncelle);
            this.Controls.Add(btnIptal);
        }

        private void LoadAllPersonel()
        {
            string query = "SELECT Id, AdSoyad FROM Personel ORDER BY AdSoyad;";
            var dataSource = new List<KeyValuePair<int, string>>();
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                foreach (DataRow row in dt.Rows)
                {
                    dataSource.Add(new KeyValuePair<int, string>(Convert.ToInt32(row["Id"]), Convert.ToString(row["AdSoyad"]) ?? string.Empty));
                }
                cmbYeniPersonel.DataSource = new BindingSource(dataSource, null);
                cmbYeniPersonel.DisplayMember = "Value";
                cmbYeniPersonel.ValueMember = "Key";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Personel listesi yüklenirken hata: " + ex.Message);
            }
        }

        private void BtnGuncelle_Click(object? sender, EventArgs e)
        {
            if (cmbYeniPersonel.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir personel seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None; // Prevent form from closing
                return;
            }

            try
            {
                int yeniPersonelId = (int)cmbYeniPersonel.SelectedValue!;
                DatabaseHelper.UpdateAtama(this.atamaId, yeniPersonelId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Atama güncellenirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.None; // Prevent form from closing
            }
        }
    }
}
