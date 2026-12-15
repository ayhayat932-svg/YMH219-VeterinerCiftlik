namespace VeterinerCiftlik.UI
{
    partial class YemDuzenleForm
    {
        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            layoutControl = new DevExpress.XtraLayout.LayoutControl();
            txtAd = new DevExpress.XtraEditors.TextEdit();
            cmbTur = new DevExpress.XtraEditors.ImageComboBoxEdit();
            cmbKategori = new DevExpress.XtraEditors.ImageComboBoxEdit();
            spnBirimFiyat = new DevExpress.XtraEditors.SpinEdit();
            spnStok = new DevExpress.XtraEditors.SpinEdit();
            layoutRoot = new DevExpress.XtraLayout.LayoutControlGroup();
            itemAd = new DevExpress.XtraLayout.LayoutControlItem();
            itemTur = new DevExpress.XtraLayout.LayoutControlItem();
            itemKategori = new DevExpress.XtraLayout.LayoutControlItem();
            itemBirimFiyat = new DevExpress.XtraLayout.LayoutControlItem();
            itemStok = new DevExpress.XtraLayout.LayoutControlItem();
            boslukAlt = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit();
            layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbTur.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbKategori.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnBirimFiyat.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnStok.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutRoot).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemAd).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemTur).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemKategori).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemBirimFiyat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemStok).BeginInit();
            ((System.ComponentModel.ISupportInitialize)boslukAlt).BeginInit();
            SuspendLayout();
            // 
            // layoutControl
            // 
            layoutControl.AllowCustomization = false;
            layoutControl.Controls.Add(txtAd);
            layoutControl.Controls.Add(cmbTur);
            layoutControl.Controls.Add(cmbKategori);
            layoutControl.Controls.Add(spnBirimFiyat);
            layoutControl.Controls.Add(spnStok);
            layoutControl.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutControl.Location = new System.Drawing.Point(0, 0);
            layoutControl.Name = "layoutControl";
            layoutControl.Root = layoutRoot;
            layoutControl.Size = new System.Drawing.Size(460, 210);
            layoutControl.TabIndex = 0;
            // 
            // txtAd
            // 
            txtAd.Location = new System.Drawing.Point(120, 12);
            txtAd.Name = "txtAd";
            txtAd.Properties.MaxLength = 50;
            txtAd.Size = new System.Drawing.Size(328, 28);
            txtAd.StyleController = layoutControl;
            txtAd.TabIndex = 0;
            // 
            // cmbTur
            // 
            cmbTur.Location = new System.Drawing.Point(120, 48);
            cmbTur.Name = "cmbTur";
            cmbTur.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbTur.Size = new System.Drawing.Size(328, 28);
            cmbTur.StyleController = layoutControl;
            cmbTur.TabIndex = 1;
            // 
            // cmbKategori
            // 
            cmbKategori.Location = new System.Drawing.Point(120, 84);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Clear) });
            cmbKategori.Properties.NullText = "Tüm hayvanlar (ortak yem)";
            cmbKategori.Size = new System.Drawing.Size(328, 28);
            cmbKategori.StyleController = layoutControl;
            cmbKategori.TabIndex = 2;
            cmbKategori.ButtonClick += Lookup_ButtonClick;
            // 
            // spnBirimFiyat
            // 
            spnBirimFiyat.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnBirimFiyat.Location = new System.Drawing.Point(120, 120);
            spnBirimFiyat.Name = "spnBirimFiyat";
            spnBirimFiyat.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnBirimFiyat.Properties.MaskSettings.Set("mask", "n2");
            spnBirimFiyat.Properties.MaxValue = new decimal(new int[] { 100000, 0, 0, 0 });
            spnBirimFiyat.Properties.UseMaskAsDisplayFormat = true;
            spnBirimFiyat.Size = new System.Drawing.Size(328, 28);
            spnBirimFiyat.StyleController = layoutControl;
            spnBirimFiyat.TabIndex = 3;
            // 
            // spnStok
            // 
            spnStok.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnStok.Location = new System.Drawing.Point(120, 156);
            spnStok.Name = "spnStok";
            spnStok.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnStok.Properties.MaskSettings.Set("mask", "n2");
            spnStok.Properties.MaxValue = new decimal(new int[] { 10000000, 0, 0, 0 });
            spnStok.Properties.UseMaskAsDisplayFormat = true;
            spnStok.Size = new System.Drawing.Size(328, 28);
            spnStok.StyleController = layoutControl;
            spnStok.TabIndex = 4;
            // 
            // layoutRoot
            // 
            layoutRoot.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            layoutRoot.GroupBordersVisible = false;
            layoutRoot.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { itemAd, itemTur, itemKategori, itemBirimFiyat, itemStok, boslukAlt });
            layoutRoot.Name = "layoutRoot";
            layoutRoot.Size = new System.Drawing.Size(460, 210);
            layoutRoot.TextVisible = false;
            // 
            // itemAd
            // 
            itemAd.Control = txtAd;
            itemAd.Location = new System.Drawing.Point(0, 0);
            itemAd.Name = "itemAd";
            itemAd.Size = new System.Drawing.Size(440, 36);
            itemAd.Text = "Yem Adı *";
            // 
            // itemTur
            // 
            itemTur.Control = cmbTur;
            itemTur.Location = new System.Drawing.Point(0, 36);
            itemTur.Name = "itemTur";
            itemTur.Size = new System.Drawing.Size(440, 36);
            itemTur.Text = "Yem Türü *";
            // 
            // itemKategori
            // 
            itemKategori.Control = cmbKategori;
            itemKategori.Location = new System.Drawing.Point(0, 72);
            itemKategori.Name = "itemKategori";
            itemKategori.Size = new System.Drawing.Size(440, 36);
            itemKategori.Text = "Hayvan Kategorisi";
            // 
            // itemBirimFiyat
            // 
            itemBirimFiyat.Control = spnBirimFiyat;
            itemBirimFiyat.Location = new System.Drawing.Point(0, 108);
            itemBirimFiyat.Name = "itemBirimFiyat";
            itemBirimFiyat.Size = new System.Drawing.Size(440, 36);
            itemBirimFiyat.Text = "Kg Fiyatı (TL)";
            // 
            // itemStok
            // 
            itemStok.Control = spnStok;
            itemStok.Location = new System.Drawing.Point(0, 144);
            itemStok.Name = "itemStok";
            itemStok.Size = new System.Drawing.Size(440, 36);
            itemStok.Text = "Stok (kg)";
            // 
            // boslukAlt
            // 
            boslukAlt.Location = new System.Drawing.Point(0, 180);
            boslukAlt.Name = "boslukAlt";
            boslukAlt.Size = new System.Drawing.Size(440, 10);
            // 
            // YemDuzenleForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(460, 262);
            Controls.Add(layoutControl);
            Name = "YemDuzenleForm";
            Controls.SetChildIndex(layoutControl, 0);
            ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit();
            layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbTur.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbKategori.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnBirimFiyat.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnStok.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutRoot).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemAd).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemTur).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemKategori).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemBirimFiyat).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemStok).EndInit();
            ((System.ComponentModel.ISupportInitialize)boslukAlt).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl;
        private DevExpress.XtraLayout.LayoutControlGroup layoutRoot;
        private DevExpress.XtraEditors.TextEdit txtAd;
        private DevExpress.XtraEditors.ImageComboBoxEdit cmbTur;
        private DevExpress.XtraEditors.ImageComboBoxEdit cmbKategori;
        private DevExpress.XtraEditors.SpinEdit spnBirimFiyat;
        private DevExpress.XtraEditors.SpinEdit spnStok;
        private DevExpress.XtraLayout.LayoutControlItem itemAd;
        private DevExpress.XtraLayout.LayoutControlItem itemTur;
        private DevExpress.XtraLayout.LayoutControlItem itemKategori;
        private DevExpress.XtraLayout.LayoutControlItem itemBirimFiyat;
        private DevExpress.XtraLayout.LayoutControlItem itemStok;
        private DevExpress.XtraLayout.EmptySpaceItem boslukAlt;
    }
}
