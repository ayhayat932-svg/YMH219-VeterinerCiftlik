namespace VeterinerCiftlik.UI
{
    partial class TartimDuzenleForm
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
            lkpHayvan = new DevExpress.XtraEditors.LookUpEdit();
            dtTarih = new DevExpress.XtraEditors.DateEdit();
            spnKilo = new DevExpress.XtraEditors.SpinEdit();
            layoutRoot = new DevExpress.XtraLayout.LayoutControlGroup();
            itemKategori = new DevExpress.XtraLayout.LayoutControlItem();
            itemHayvan = new DevExpress.XtraLayout.LayoutControlItem();
            itemTarih = new DevExpress.XtraLayout.LayoutControlItem();
            itemKilo = new DevExpress.XtraLayout.LayoutControlItem();
            boslukAlt = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit();
            layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cmbKategori.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lkpHayvan.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnKilo.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutRoot).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemKategori).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemHayvan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemTarih).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemKilo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)boslukAlt).BeginInit();
            SuspendLayout();
            // 
            // layoutControl
            // 
            layoutControl.AllowCustomization = false;
            layoutControl.Controls.Add(cmbKategori);
            layoutControl.Controls.Add(lkpHayvan);
            layoutControl.Controls.Add(dtTarih);
            layoutControl.Controls.Add(spnKilo);
            layoutControl.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutControl.Location = new System.Drawing.Point(0, 0);
            layoutControl.Name = "layoutControl";
            layoutControl.Root = layoutRoot;
            layoutControl.Size = new System.Drawing.Size(460, 174);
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
            // lkpHayvan
            // 
            lkpHayvan.Location = new System.Drawing.Point(120, 48);
            lkpHayvan.Name = "lkpHayvan";
            lkpHayvan.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lkpHayvan.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("KupeNo", "Hayvan / Sürü"), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Irk", "Irk") });
            lkpHayvan.Properties.DisplayMember = "KupeNo";
            lkpHayvan.Properties.NullText = "Seçiniz";
            lkpHayvan.Properties.ValueMember = "Id";
            lkpHayvan.Size = new System.Drawing.Size(328, 28);
            lkpHayvan.StyleController = layoutControl;
            lkpHayvan.TabIndex = 1;
            lkpHayvan.EditValueChanged += LkpHayvan_EditValueChanged;
            // 
            // dtTarih
            // 
            dtTarih.EditValue = null;
            dtTarih.Location = new System.Drawing.Point(120, 84);
            dtTarih.Name = "dtTarih";
            dtTarih.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtTarih.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtTarih.Size = new System.Drawing.Size(328, 28);
            dtTarih.StyleController = layoutControl;
            dtTarih.TabIndex = 2;
            // 
            // spnKilo
            // 
            spnKilo.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnKilo.Location = new System.Drawing.Point(120, 120);
            spnKilo.Name = "spnKilo";
            spnKilo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnKilo.Properties.MaskSettings.Set("mask", "n2");
            spnKilo.Properties.MaxValue = new decimal(new int[] { 3000, 0, 0, 0 });
            spnKilo.Properties.UseMaskAsDisplayFormat = true;
            spnKilo.Size = new System.Drawing.Size(328, 28);
            spnKilo.StyleController = layoutControl;
            spnKilo.TabIndex = 3;
            // 
            // layoutRoot
            // 
            layoutRoot.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            layoutRoot.GroupBordersVisible = false;
            layoutRoot.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { itemKategori, itemHayvan, itemTarih, itemKilo, boslukAlt });
            layoutRoot.Name = "layoutRoot";
            layoutRoot.Size = new System.Drawing.Size(460, 174);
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
            // itemHayvan
            // 
            itemHayvan.Control = lkpHayvan;
            itemHayvan.Location = new System.Drawing.Point(0, 36);
            itemHayvan.Name = "itemHayvan";
            itemHayvan.Size = new System.Drawing.Size(440, 36);
            itemHayvan.Text = "Hayvan *";
            // 
            // itemTarih
            // 
            itemTarih.Control = dtTarih;
            itemTarih.Location = new System.Drawing.Point(0, 72);
            itemTarih.Name = "itemTarih";
            itemTarih.Size = new System.Drawing.Size(440, 36);
            itemTarih.Text = "Tartım Tarihi *";
            // 
            // itemKilo
            // 
            itemKilo.Control = spnKilo;
            itemKilo.Location = new System.Drawing.Point(0, 108);
            itemKilo.Name = "itemKilo";
            itemKilo.Size = new System.Drawing.Size(440, 36);
            itemKilo.Text = "Canlı Ağırlık (kg) *";
            // 
            // boslukAlt
            // 
            boslukAlt.Location = new System.Drawing.Point(0, 144);
            boslukAlt.Name = "boslukAlt";
            boslukAlt.Size = new System.Drawing.Size(440, 10);
            // 
            // TartimDuzenleForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(460, 226);
            Controls.Add(layoutControl);
            Name = "TartimDuzenleForm";
            Controls.SetChildIndex(layoutControl, 0);
            ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit();
            layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)cmbKategori.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lkpHayvan.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnKilo.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutRoot).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemKategori).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemHayvan).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemTarih).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemKilo).EndInit();
            ((System.ComponentModel.ISupportInitialize)boslukAlt).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl;
        private DevExpress.XtraLayout.LayoutControlGroup layoutRoot;
        private DevExpress.XtraEditors.ImageComboBoxEdit cmbKategori;
        private DevExpress.XtraEditors.LookUpEdit lkpHayvan;
        private DevExpress.XtraEditors.DateEdit dtTarih;
        private DevExpress.XtraEditors.SpinEdit spnKilo;
        private DevExpress.XtraLayout.LayoutControlItem itemKategori;
        private DevExpress.XtraLayout.LayoutControlItem itemHayvan;
        private DevExpress.XtraLayout.LayoutControlItem itemTarih;
        private DevExpress.XtraLayout.LayoutControlItem itemKilo;
        private DevExpress.XtraLayout.EmptySpaceItem boslukAlt;
    }
}
