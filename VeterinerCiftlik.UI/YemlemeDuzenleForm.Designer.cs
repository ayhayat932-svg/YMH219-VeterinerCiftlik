namespace VeterinerCiftlik.UI
{
    partial class YemlemeDuzenleForm
    {
        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            layoutControl = new DevExpress.XtraLayout.LayoutControl();
            dtTarih = new DevExpress.XtraEditors.DateEdit();
            lkpGrup = new DevExpress.XtraEditors.LookUpEdit();
            lkpYem = new DevExpress.XtraEditors.LookUpEdit();
            txtHayvanSayisi = new DevExpress.XtraEditors.TextEdit();
            spnToplamKg = new DevExpress.XtraEditors.SpinEdit();
            layoutRoot = new DevExpress.XtraLayout.LayoutControlGroup();
            itemTarih = new DevExpress.XtraLayout.LayoutControlItem();
            itemGrup = new DevExpress.XtraLayout.LayoutControlItem();
            itemYem = new DevExpress.XtraLayout.LayoutControlItem();
            itemHayvanSayisi = new DevExpress.XtraLayout.LayoutControlItem();
            itemToplamKg = new DevExpress.XtraLayout.LayoutControlItem();
            boslukAlt = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit();
            layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lkpGrup.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lkpYem.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtHayvanSayisi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnToplamKg.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutRoot).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemTarih).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemGrup).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemYem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemHayvanSayisi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemToplamKg).BeginInit();
            ((System.ComponentModel.ISupportInitialize)boslukAlt).BeginInit();
            SuspendLayout();
            // 
            // layoutControl
            // 
            layoutControl.AllowCustomization = false;
            layoutControl.Controls.Add(dtTarih);
            layoutControl.Controls.Add(lkpGrup);
            layoutControl.Controls.Add(lkpYem);
            layoutControl.Controls.Add(txtHayvanSayisi);
            layoutControl.Controls.Add(spnToplamKg);
            layoutControl.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutControl.Location = new System.Drawing.Point(0, 0);
            layoutControl.Name = "layoutControl";
            layoutControl.Root = layoutRoot;
            layoutControl.Size = new System.Drawing.Size(460, 210);
            layoutControl.TabIndex = 0;
            // 
            // dtTarih
            // 
            dtTarih.EditValue = null;
            dtTarih.Location = new System.Drawing.Point(120, 12);
            dtTarih.Name = "dtTarih";
            dtTarih.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtTarih.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtTarih.Size = new System.Drawing.Size(328, 28);
            dtTarih.StyleController = layoutControl;
            dtTarih.TabIndex = 0;
            dtTarih.EditValueChanged += Secim_EditValueChanged;
            // 
            // lkpGrup
            // 
            lkpGrup.Location = new System.Drawing.Point(120, 48);
            lkpGrup.Name = "lkpGrup";
            lkpGrup.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lkpGrup.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad", "Grup") });
            lkpGrup.Properties.DisplayMember = "Ad";
            lkpGrup.Properties.NullText = "Seçiniz";
            lkpGrup.Properties.ValueMember = "Id";
            lkpGrup.Size = new System.Drawing.Size(328, 28);
            lkpGrup.StyleController = layoutControl;
            lkpGrup.TabIndex = 1;
            lkpGrup.EditValueChanged += Secim_EditValueChanged;
            // 
            // lkpYem
            // 
            lkpYem.Location = new System.Drawing.Point(120, 84);
            lkpYem.Name = "lkpYem";
            lkpYem.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lkpYem.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad", "Yem"), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("KategoriAdi", "Hayvan Kategorisi"), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Stok", "Stok (kg)") });
            lkpYem.Properties.DisplayMember = "Ad";
            lkpYem.Properties.NullText = "Seçiniz";
            lkpYem.Properties.ValueMember = "Id";
            lkpYem.Size = new System.Drawing.Size(328, 28);
            lkpYem.StyleController = layoutControl;
            lkpYem.TabIndex = 2;
            // 
            // txtHayvanSayisi
            // 
            txtHayvanSayisi.Location = new System.Drawing.Point(120, 120);
            txtHayvanSayisi.Name = "txtHayvanSayisi";
            txtHayvanSayisi.Properties.MaxLength = 20;
            txtHayvanSayisi.Properties.ReadOnly = true;
            txtHayvanSayisi.Size = new System.Drawing.Size(328, 28);
            txtHayvanSayisi.StyleController = layoutControl;
            txtHayvanSayisi.TabIndex = 3;
            // 
            // spnToplamKg
            // 
            spnToplamKg.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnToplamKg.Location = new System.Drawing.Point(120, 156);
            spnToplamKg.Name = "spnToplamKg";
            spnToplamKg.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnToplamKg.Properties.MaskSettings.Set("mask", "n2");
            spnToplamKg.Properties.MaxValue = new decimal(new int[] { 1000000, 0, 0, 0 });
            spnToplamKg.Properties.UseMaskAsDisplayFormat = true;
            spnToplamKg.Size = new System.Drawing.Size(328, 28);
            spnToplamKg.StyleController = layoutControl;
            spnToplamKg.TabIndex = 4;
            // 
            // layoutRoot
            // 
            layoutRoot.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            layoutRoot.GroupBordersVisible = false;
            layoutRoot.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { itemTarih, itemGrup, itemYem, itemHayvanSayisi, itemToplamKg, boslukAlt });
            layoutRoot.Name = "layoutRoot";
            layoutRoot.Size = new System.Drawing.Size(460, 210);
            layoutRoot.TextVisible = false;
            // 
            // itemTarih
            // 
            itemTarih.Control = dtTarih;
            itemTarih.Location = new System.Drawing.Point(0, 0);
            itemTarih.Name = "itemTarih";
            itemTarih.Size = new System.Drawing.Size(440, 36);
            itemTarih.Text = "Tarih *";
            // 
            // itemGrup
            // 
            itemGrup.Control = lkpGrup;
            itemGrup.Location = new System.Drawing.Point(0, 36);
            itemGrup.Name = "itemGrup";
            itemGrup.Size = new System.Drawing.Size(440, 36);
            itemGrup.Text = "Grup *";
            // 
            // itemYem
            // 
            itemYem.Control = lkpYem;
            itemYem.Location = new System.Drawing.Point(0, 72);
            itemYem.Name = "itemYem";
            itemYem.Size = new System.Drawing.Size(440, 36);
            itemYem.Text = "Yem *";
            // 
            // itemHayvanSayisi
            // 
            itemHayvanSayisi.Control = txtHayvanSayisi;
            itemHayvanSayisi.Location = new System.Drawing.Point(0, 108);
            itemHayvanSayisi.Name = "itemHayvanSayisi";
            itemHayvanSayisi.Size = new System.Drawing.Size(440, 36);
            itemHayvanSayisi.Text = "Gruptaki Hayvan";
            // 
            // itemToplamKg
            // 
            itemToplamKg.Control = spnToplamKg;
            itemToplamKg.Location = new System.Drawing.Point(0, 144);
            itemToplamKg.Name = "itemToplamKg";
            itemToplamKg.Size = new System.Drawing.Size(440, 36);
            itemToplamKg.Text = "Verilen Toplam (kg) *";
            // 
            // boslukAlt
            // 
            boslukAlt.Location = new System.Drawing.Point(0, 180);
            boslukAlt.Name = "boslukAlt";
            boslukAlt.Size = new System.Drawing.Size(440, 10);
            // 
            // YemlemeDuzenleForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(460, 262);
            Controls.Add(layoutControl);
            Name = "YemlemeDuzenleForm";
            Controls.SetChildIndex(layoutControl, 0);
            ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit();
            layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lkpGrup.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lkpYem.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtHayvanSayisi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnToplamKg.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutRoot).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemTarih).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemGrup).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemYem).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemHayvanSayisi).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemToplamKg).EndInit();
            ((System.ComponentModel.ISupportInitialize)boslukAlt).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl;
        private DevExpress.XtraLayout.LayoutControlGroup layoutRoot;
        private DevExpress.XtraEditors.DateEdit dtTarih;
        private DevExpress.XtraEditors.LookUpEdit lkpGrup;
        private DevExpress.XtraEditors.LookUpEdit lkpYem;
        private DevExpress.XtraEditors.TextEdit txtHayvanSayisi;
        private DevExpress.XtraEditors.SpinEdit spnToplamKg;
        private DevExpress.XtraLayout.LayoutControlItem itemTarih;
        private DevExpress.XtraLayout.LayoutControlItem itemGrup;
        private DevExpress.XtraLayout.LayoutControlItem itemYem;
        private DevExpress.XtraLayout.LayoutControlItem itemHayvanSayisi;
        private DevExpress.XtraLayout.LayoutControlItem itemToplamKg;
        private DevExpress.XtraLayout.EmptySpaceItem boslukAlt;
    }
}
