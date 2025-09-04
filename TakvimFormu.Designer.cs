namespace PersonelAtamaUygulamasi
{
    partial class TakvimFormu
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
            this.dtpAySec = new System.Windows.Forms.DateTimePicker();
            this.dgvTakvim = new System.Windows.Forms.DataGridView();
            this.lvwGununAtamalari = new System.Windows.Forms.ListView();
            this.colPersonel = new System.Windows.Forms.ColumnHeader();
            this.colBirim = new System.Windows.Forms.ColumnHeader();
            this.colNokta = new System.Windows.Forms.ColumnHeader();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTakvim)).BeginInit();
            this.SuspendLayout();
            // 
            // dtpAySec
            // 
            this.dtpAySec.CustomFormat = "MMMM yyyy";
            this.dtpAySec.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpAySec.Location = new System.Drawing.Point(12, 12);
            this.dtpAySec.Name = "dtpAySec";
            this.dtpAySec.Size = new System.Drawing.Size(200, 23);
            this.dtpAySec.TabIndex = 0;
            // 
            // dgvTakvim
            // 
            this.dgvTakvim.AllowUserToAddRows = false;
            this.dgvTakvim.AllowUserToDeleteRows = false;
            this.dgvTakvim.AllowUserToResizeColumns = false;
            this.dgvTakvim.AllowUserToResizeRows = false;
            this.dgvTakvim.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTakvim.Location = new System.Drawing.Point(12, 50);
            this.dgvTakvim.MultiSelect = false;
            this.dgvTakvim.Name = "dgvTakvim";
            this.dgvTakvim.ReadOnly = true;
            this.dgvTakvim.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvTakvim.Size = new System.Drawing.Size(576, 544);
            this.dgvTakvim.TabIndex = 2;
            this.dgvTakvim.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTakvim_CellClick);
            // 
            // lvwGununAtamalari
            // 
            this.lvwGununAtamalari.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colPersonel,
            this.colBirim,
            this.colNokta});
            this.lvwGununAtamalari.FullRowSelect = true;
            this.lvwGununAtamalari.GridLines = true;
            this.lvwGununAtamalari.Location = new System.Drawing.Point(594, 50);
            this.lvwGununAtamalari.Name = "lvwGununAtamalari";
            this.lvwGununAtamalari.Size = new System.Drawing.Size(458, 544);
            this.lvwGununAtamalari.TabIndex = 3;
            this.lvwGununAtamalari.UseCompatibleStateImageBehavior = false;
            this.lvwGununAtamalari.View = System.Windows.Forms.View.Details;
            // 
            // colPersonel
            // 
            this.colPersonel.Text = "Personel";
            this.colPersonel.Width = 180;
            // 
            // colBirim
            // 
            this.colBirim.Text = "Birim";
            this.colBirim.Width = 120;
            // 
            // colNokta
            // 
            this.colNokta.Text = "Görev Yeri";
            this.colNokta.Width = 150;
            // 
            // TakvimFormu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1064, 601);
            this.Controls.Add(this.lvwGununAtamalari);
            this.Controls.Add(this.dgvTakvim);
            this.Controls.Add(this.dtpAySec);
            this.Name = "TakvimFormu";
            this.Text = "Takvim Görünümü";
            ((System.ComponentModel.ISupportInitialize)(this.dgvTakvim)).EndInit();
            this.ResumeLayout(false);

        }

        private DateTimePicker dtpAySec;
        private DataGridView dgvTakvim;
        private ListView lvwGununAtamalari;
        private ColumnHeader colPersonel;
        private ColumnHeader colBirim;
        private ColumnHeader colNokta;
    }
}
