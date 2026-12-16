namespace VeterinerCiftlik.UI
{
    partial class AsiKaydiDuzenleForm
    {
        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            layoutControl = new DevExpress.XtraLayout.LayoutControl();
            lkpHayvan = new DevExpress.XtraEditors.LookUpEdit();
            cmbAsiAdi = new DevExpress.XtraEditors.ComboBoxEdit();
            dtTarih = new DevExpress.XtraEditors.DateEdit();
            dtSonrakiAsiTarihi = new DevExpress.XtraEditors.DateEdit();
            layoutRoot = new DevExpress.XtraLayout.LayoutControlGroup();
            itemHayvan = new DevExpress.XtraLayout.LayoutControlItem();
            itemAsiAdi = new DevExpress.XtraLayout.LayoutControlItem();
            itemTarih = new DevExpress.XtraLayout.LayoutControlItem();
            itemSonrakiAsiTarihi = new DevExpress.XtraLayout.LayoutControlItem();
            boslukAlt = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit();
            layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)lkpHayvan.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbAsiAdi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtSonrakiAsiTarihi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtSonrakiAsiTarihi.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutRoot).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemHayvan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemAsiAdi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemTarih).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemSonrakiAsiTarihi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)boslukAlt).BeginInit();
            SuspendLayout();
            // 
            // layoutControl
            // 
            layoutControl.AllowCustomization = false;
            layoutControl.Controls.Add(lkpHayvan);
            layoutControl.Controls.Add(cmbAsiAdi);
            layoutControl.Controls.Add(dtTarih);
            layoutControl.Controls.Add(dtSonrakiAsiTarihi);
            layoutControl.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutControl.Location = new System.Drawing.Point(0, 0);
            layoutControl.Name = "layoutControl";
            layoutControl.Root = layoutRoot;
            layoutControl.Size = new System.Drawing.Size(460, 174);
            layoutControl.TabIndex = 0;
            // 
            // lkpHayvan
            // 
            lkpHayvan.Location = new System.Drawing.Point(120, 12);
            lkpHayvan.Name = "lkpHayvan";
            lkpHayvan.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lkpHayvan.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("KupeNo", "Hayvan / Sürü"), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Irk", "Irk") });
            lkpHayvan.Properties.DisplayMember = "KupeNo";
            lkpHayvan.Properties.NullText = "Seçiniz";
            lkpHayvan.Properties.ValueMember = "Id";
            lkpHayvan.Size = new System.Drawing.Size(328, 28);
            lkpHayvan.StyleController = layoutControl;
            lkpHayvan.TabIndex = 0;
            // 
            // cmbAsiAdi
            // 
            cmbAsiAdi.Location = new System.Drawing.Point(120, 48);
            cmbAsiAdi.Name = "cmbAsiAdi";
            cmbAsiAdi.Properties.MaxLength = 100;
            cmbAsiAdi.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbAsiAdi.Size = new System.Drawing.Size(328, 28);
            cmbAsiAdi.StyleController = layoutControl;
            cmbAsiAdi.TabIndex = 1;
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
            // dtSonrakiAsiTarihi
            // 
            dtSonrakiAsiTarihi.EditValue = null;
            dtSonrakiAsiTarihi.Location = new System.Drawing.Point(120, 120);
            dtSonrakiAsiTarihi.Name = "dtSonrakiAsiTarihi";
            dtSonrakiAsiTarihi.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtSonrakiAsiTarihi.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtSonrakiAsiTarihi.Properties.NullText = "Tek doz (yok)";
            dtSonrakiAsiTarihi.Size = new System.Drawing.Size(328, 28);
            dtSonrakiAsiTarihi.StyleController = layoutControl;
            dtSonrakiAsiTarihi.TabIndex = 3;
            // 
            // layoutRoot
            // 
            layoutRoot.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            layoutRoot.GroupBordersVisible = false;
            layoutRoot.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { itemHayvan, itemAsiAdi, itemTarih, itemSonrakiAsiTarihi, boslukAlt });
            layoutRoot.Name = "layoutRoot";
            layoutRoot.Size = new System.Drawing.Size(460, 174);
            layoutRoot.TextVisible = false;
            // 
            // itemHayvan
            // 
            itemHayvan.Control = lkpHayvan;
            itemHayvan.Location = new System.Drawing.Point(0, 0);
            itemHayvan.Name = "itemHayvan";
            itemHayvan.Size = new System.Drawing.Size(440, 36);
            itemHayvan.Text = "Hayvan *";
            // 
            // itemAsiAdi
            // 
            itemAsiAdi.Control = cmbAsiAdi;
            itemAsiAdi.Location = new System.Drawing.Point(0, 36);
            itemAsiAdi.Name = "itemAsiAdi";
            itemAsiAdi.Size = new System.Drawing.Size(440, 36);
            itemAsiAdi.Text = "Aşı Adı *";
            // 
            // itemTarih
            // 
            itemTarih.Control = dtTarih;
            itemTarih.Location = new System.Drawing.Point(0, 72);
            itemTarih.Name = "itemTarih";
            itemTarih.Size = new System.Drawing.Size(440, 36);
            itemTarih.Text = "Aşı Tarihi *";
            // 
            // itemSonrakiAsiTarihi
            // 
            itemSonrakiAsiTarihi.Control = dtSonrakiAsiTarihi;
            itemSonrakiAsiTarihi.Location = new System.Drawing.Point(0, 108);
            itemSonrakiAsiTarihi.Name = "itemSonrakiAsiTarihi";
            itemSonrakiAsiTarihi.Size = new System.Drawing.Size(440, 36);
            itemSonrakiAsiTarihi.Text = "Sonraki Doz";
            // 
            // boslukAlt
            // 
            boslukAlt.Location = new System.Drawing.Point(0, 144);
            boslukAlt.Name = "boslukAlt";
            boslukAlt.Size = new System.Drawing.Size(440, 10);
            // 
            // AsiKaydiDuzenleForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(460, 226);
            Controls.Add(layoutControl);
            Name = "AsiKaydiDuzenleForm";
            Controls.SetChildIndex(layoutControl, 0);
            ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit();
            layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)lkpHayvan.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbAsiAdi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtSonrakiAsiTarihi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtSonrakiAsiTarihi.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutRoot).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemHayvan).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemAsiAdi).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemTarih).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemSonrakiAsiTarihi).EndInit();
            ((System.ComponentModel.ISupportInitialize)boslukAlt).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl;
        private DevExpress.XtraLayout.LayoutControlGroup layoutRoot;
        private DevExpress.XtraEditors.LookUpEdit lkpHayvan;
        private DevExpress.XtraEditors.ComboBoxEdit cmbAsiAdi;
        private DevExpress.XtraEditors.DateEdit dtTarih;
        private DevExpress.XtraEditors.DateEdit dtSonrakiAsiTarihi;
        private DevExpress.XtraLayout.LayoutControlItem itemHayvan;
        private DevExpress.XtraLayout.LayoutControlItem itemAsiAdi;
        private DevExpress.XtraLayout.LayoutControlItem itemTarih;
        private DevExpress.XtraLayout.LayoutControlItem itemSonrakiAsiTarihi;
        private DevExpress.XtraLayout.EmptySpaceItem boslukAlt;
    }
}
