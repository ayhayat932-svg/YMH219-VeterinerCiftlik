namespace VeterinerCiftlik.UI
{
    partial class GrupDuzenleForm
    {
        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            layoutControl = new DevExpress.XtraLayout.LayoutControl();
            cmbKategori = new DevExpress.XtraEditors.ImageComboBoxEdit();
            lkpTur = new DevExpress.XtraEditors.LookUpEdit();
            txtAd = new DevExpress.XtraEditors.TextEdit();
            cmbAmac = new DevExpress.XtraEditors.ImageComboBoxEdit();
            lkpPadok = new DevExpress.XtraEditors.LookUpEdit();
            lkpRasyon = new DevExpress.XtraEditors.LookUpEdit();
            layoutRoot = new DevExpress.XtraLayout.LayoutControlGroup();
            itemKategori = new DevExpress.XtraLayout.LayoutControlItem();
            itemTur = new DevExpress.XtraLayout.LayoutControlItem();
            itemAd = new DevExpress.XtraLayout.LayoutControlItem();
            itemAmac = new DevExpress.XtraLayout.LayoutControlItem();
            itemPadok = new DevExpress.XtraLayout.LayoutControlItem();
            itemRasyon = new DevExpress.XtraLayout.LayoutControlItem();
            boslukAlt = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit();
            layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cmbKategori.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lkpTur.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbAmac.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lkpPadok.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lkpRasyon.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutRoot).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemKategori).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemTur).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemAd).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemAmac).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemPadok).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemRasyon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)boslukAlt).BeginInit();
            SuspendLayout();
            // 
            // layoutControl
            // 
            layoutControl.AllowCustomization = false;
            layoutControl.Controls.Add(cmbKategori);
            layoutControl.Controls.Add(lkpTur);
            layoutControl.Controls.Add(txtAd);
            layoutControl.Controls.Add(cmbAmac);
            layoutControl.Controls.Add(lkpPadok);
            layoutControl.Controls.Add(lkpRasyon);
            layoutControl.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutControl.Location = new System.Drawing.Point(0, 0);
            layoutControl.Name = "layoutControl";
            layoutControl.Root = layoutRoot;
            layoutControl.Size = new System.Drawing.Size(460, 246);
            layoutControl.TabIndex = 0;
            // 
            // cmbKategori
            // 
            cmbKategori.Location = new System.Drawing.Point(120, 12);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbKategori.Size = new System.Drawing.Size(328, 28);
            cmbKategori.StyleController = layoutControl;
            cmbKategori.TabIndex = 0;
            cmbKategori.EditValueChanged += CmbKategori_EditValueChanged;
            // 
            // lkpTur
            // 
            lkpTur.Location = new System.Drawing.Point(120, 48);
            lkpTur.Name = "lkpTur";
            lkpTur.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lkpTur.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad", "Tür") });
            lkpTur.Properties.DisplayMember = "Ad";
            lkpTur.Properties.NullText = "Seçiniz";
            lkpTur.Properties.ValueMember = "Id";
            lkpTur.Size = new System.Drawing.Size(328, 28);
            lkpTur.StyleController = layoutControl;
            lkpTur.TabIndex = 1;
            lkpTur.EditValueChanged += LkpTur_EditValueChanged;
            // 
            // txtAd
            // 
            txtAd.Location = new System.Drawing.Point(120, 84);
            txtAd.Name = "txtAd";
            txtAd.Properties.MaxLength = 50;
            txtAd.Size = new System.Drawing.Size(328, 28);
            txtAd.StyleController = layoutControl;
            txtAd.TabIndex = 2;
            // 
            // cmbAmac
            // 
            cmbAmac.Location = new System.Drawing.Point(120, 120);
            cmbAmac.Name = "cmbAmac";
            cmbAmac.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbAmac.Size = new System.Drawing.Size(328, 28);
            cmbAmac.StyleController = layoutControl;
            cmbAmac.TabIndex = 3;
            // 
            // lkpPadok
            // 
            lkpPadok.Location = new System.Drawing.Point(120, 156);
            lkpPadok.Name = "lkpPadok";
            lkpPadok.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Clear) });
            lkpPadok.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad", "Padok"), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Kapasite", "Kapasite"), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("HayvanSayisi", "İçindeki Hayvan") });
            lkpPadok.Properties.DisplayMember = "Ad";
            lkpPadok.Properties.NullText = "Padok yok";
            lkpPadok.Properties.ValueMember = "Id";
            lkpPadok.Size = new System.Drawing.Size(328, 28);
            lkpPadok.StyleController = layoutControl;
            lkpPadok.TabIndex = 4;
            lkpPadok.ButtonClick += Lookup_ButtonClick;
            // 
            // lkpRasyon
            // 
            lkpRasyon.Location = new System.Drawing.Point(120, 192);
            lkpRasyon.Name = "lkpRasyon";
            lkpRasyon.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Clear) });
            lkpRasyon.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad", "Rasyon"), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("HayvanBasiGunlukKg", "Günlük kg / hayvan"), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("HayvanBasiGunlukMaliyet", "Günlük TL / hayvan") });
            lkpRasyon.Properties.DisplayMember = "Ad";
            lkpRasyon.Properties.NullText = "Rasyon yok";
            lkpRasyon.Properties.ValueMember = "Id";
            lkpRasyon.Size = new System.Drawing.Size(328, 28);
            lkpRasyon.StyleController = layoutControl;
            lkpRasyon.TabIndex = 5;
            lkpRasyon.ButtonClick += Lookup_ButtonClick;
            // 
            // layoutRoot
            // 
            layoutRoot.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            layoutRoot.GroupBordersVisible = false;
            layoutRoot.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { itemKategori, itemTur, itemAd, itemAmac, itemPadok, itemRasyon, boslukAlt });
            layoutRoot.Name = "layoutRoot";
            layoutRoot.Size = new System.Drawing.Size(460, 246);
            layoutRoot.TextVisible = false;
            // 
            // itemKategori
            // 
            itemKategori.Control = cmbKategori;
            itemKategori.Location = new System.Drawing.Point(0, 0);
            itemKategori.Name = "itemKategori";
            itemKategori.Size = new System.Drawing.Size(440, 36);
            itemKategori.Text = "Kategori *";
            // 
            // itemTur
            // 
            itemTur.Control = lkpTur;
            itemTur.Location = new System.Drawing.Point(0, 36);
            itemTur.Name = "itemTur";
            itemTur.Size = new System.Drawing.Size(440, 36);
            itemTur.Text = "Hayvan Türü *";
            // 
            // itemAd
            // 
            itemAd.Control = txtAd;
            itemAd.Location = new System.Drawing.Point(0, 72);
            itemAd.Name = "itemAd";
            itemAd.Size = new System.Drawing.Size(440, 36);
            itemAd.Text = "Grup Amacı *";
            // 
            // itemAmac
            // 
            itemAmac.Control = cmbAmac;
            itemAmac.Location = new System.Drawing.Point(0, 108);
            itemAmac.Name = "itemAmac";
            itemAmac.Size = new System.Drawing.Size(440, 36);
            itemAmac.Text = "Amaç Türü *";
            // 
            // itemPadok
            // 
            itemPadok.Control = lkpPadok;
            itemPadok.Location = new System.Drawing.Point(0, 144);
            itemPadok.Name = "itemPadok";
            itemPadok.Size = new System.Drawing.Size(440, 36);
            itemPadok.Text = "Padok";
            // 
            // itemRasyon
            // 
            itemRasyon.Control = lkpRasyon;
            itemRasyon.Location = new System.Drawing.Point(0, 180);
            itemRasyon.Name = "itemRasyon";
            itemRasyon.Size = new System.Drawing.Size(440, 36);
            itemRasyon.Text = "Rasyon";
            // 
            // boslukAlt
            // 
            boslukAlt.Location = new System.Drawing.Point(0, 216);
            boslukAlt.Name = "boslukAlt";
            boslukAlt.Size = new System.Drawing.Size(440, 10);
            // 
            // GrupDuzenleForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(460, 298);
            Controls.Add(layoutControl);
            Name = "GrupDuzenleForm";
            Controls.SetChildIndex(layoutControl, 0);
            ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit();
            layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)cmbKategori.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lkpTur.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbAmac.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lkpPadok.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lkpRasyon.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutRoot).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemKategori).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemTur).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemAd).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemAmac).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemPadok).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemRasyon).EndInit();
            ((System.ComponentModel.ISupportInitialize)boslukAlt).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl;
        private DevExpress.XtraLayout.LayoutControlGroup layoutRoot;
        private DevExpress.XtraEditors.ImageComboBoxEdit cmbKategori;
        private DevExpress.XtraEditors.LookUpEdit lkpTur;
        private DevExpress.XtraEditors.TextEdit txtAd;
        private DevExpress.XtraEditors.ImageComboBoxEdit cmbAmac;
        private DevExpress.XtraEditors.LookUpEdit lkpPadok;
        private DevExpress.XtraEditors.LookUpEdit lkpRasyon;
        private DevExpress.XtraLayout.LayoutControlItem itemKategori;
        private DevExpress.XtraLayout.LayoutControlItem itemTur;
        private DevExpress.XtraLayout.LayoutControlItem itemAd;
        private DevExpress.XtraLayout.LayoutControlItem itemAmac;
        private DevExpress.XtraLayout.LayoutControlItem itemPadok;
        private DevExpress.XtraLayout.LayoutControlItem itemRasyon;
        private DevExpress.XtraLayout.EmptySpaceItem boslukAlt;
    }
}
