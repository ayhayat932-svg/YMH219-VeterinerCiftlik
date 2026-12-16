namespace VeterinerCiftlik.UI
{
    partial class LaktasyonDuzenleForm
    {
        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            layoutControl = new DevExpress.XtraLayout.LayoutControl();
            spnNo = new DevExpress.XtraEditors.SpinEdit();
            dtBaslangic = new DevExpress.XtraEditors.DateEdit();
            dtBitis = new DevExpress.XtraEditors.DateEdit();
            spnKuruDonemGun = new DevExpress.XtraEditors.SpinEdit();
            layoutRoot = new DevExpress.XtraLayout.LayoutControlGroup();
            itemNo = new DevExpress.XtraLayout.LayoutControlItem();
            itemBaslangic = new DevExpress.XtraLayout.LayoutControlItem();
            itemBitis = new DevExpress.XtraLayout.LayoutControlItem();
            itemKuruDonemGun = new DevExpress.XtraLayout.LayoutControlItem();
            boslukAlt = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit();
            layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)spnNo.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtBaslangic.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtBaslangic.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtBitis.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtBitis.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnKuruDonemGun.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutRoot).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemNo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemBaslangic).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemBitis).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemKuruDonemGun).BeginInit();
            ((System.ComponentModel.ISupportInitialize)boslukAlt).BeginInit();
            SuspendLayout();
            // 
            // layoutControl
            // 
            layoutControl.AllowCustomization = false;
            layoutControl.Controls.Add(spnNo);
            layoutControl.Controls.Add(dtBaslangic);
            layoutControl.Controls.Add(dtBitis);
            layoutControl.Controls.Add(spnKuruDonemGun);
            layoutControl.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutControl.Location = new System.Drawing.Point(0, 0);
            layoutControl.Name = "layoutControl";
            layoutControl.Root = layoutRoot;
            layoutControl.Size = new System.Drawing.Size(460, 174);
            layoutControl.TabIndex = 0;
            // 
            // spnNo
            // 
            spnNo.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnNo.Location = new System.Drawing.Point(120, 12);
            spnNo.Name = "spnNo";
            spnNo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnNo.Properties.IsFloatValue = false;
            spnNo.Properties.MaskSettings.Set("mask", "n0");
            spnNo.Properties.MaxValue = new decimal(new int[] { 20, 0, 0, 0 });
            spnNo.Properties.UseMaskAsDisplayFormat = true;
            spnNo.Size = new System.Drawing.Size(328, 28);
            spnNo.StyleController = layoutControl;
            spnNo.TabIndex = 0;
            // 
            // dtBaslangic
            // 
            dtBaslangic.EditValue = null;
            dtBaslangic.Location = new System.Drawing.Point(120, 48);
            dtBaslangic.Name = "dtBaslangic";
            dtBaslangic.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtBaslangic.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtBaslangic.Size = new System.Drawing.Size(328, 28);
            dtBaslangic.StyleController = layoutControl;
            dtBaslangic.TabIndex = 1;
            // 
            // dtBitis
            // 
            dtBitis.EditValue = null;
            dtBitis.Location = new System.Drawing.Point(120, 84);
            dtBitis.Name = "dtBitis";
            dtBitis.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Clear) });
            dtBitis.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtBitis.Properties.NullText = "Devam ediyor";
            dtBitis.Size = new System.Drawing.Size(328, 28);
            dtBitis.StyleController = layoutControl;
            dtBitis.TabIndex = 2;
            dtBitis.ButtonClick += Lookup_ButtonClick;
            dtBitis.EditValueChanged += DtBitis_EditValueChanged;
            // 
            // spnKuruDonemGun
            // 
            spnKuruDonemGun.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnKuruDonemGun.Location = new System.Drawing.Point(120, 120);
            spnKuruDonemGun.Name = "spnKuruDonemGun";
            spnKuruDonemGun.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnKuruDonemGun.Properties.IsFloatValue = false;
            spnKuruDonemGun.Properties.MaskSettings.Set("mask", "n0");
            spnKuruDonemGun.Properties.MaxValue = new decimal(new int[] { 365, 0, 0, 0 });
            spnKuruDonemGun.Properties.UseMaskAsDisplayFormat = true;
            spnKuruDonemGun.Size = new System.Drawing.Size(328, 28);
            spnKuruDonemGun.StyleController = layoutControl;
            spnKuruDonemGun.TabIndex = 3;
            // 
            // layoutRoot
            // 
            layoutRoot.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            layoutRoot.GroupBordersVisible = false;
            layoutRoot.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { itemNo, itemBaslangic, itemBitis, itemKuruDonemGun, boslukAlt });
            layoutRoot.Name = "layoutRoot";
            layoutRoot.Size = new System.Drawing.Size(460, 174);
            layoutRoot.TextVisible = false;
            // 
            // itemNo
            // 
            itemNo.Control = spnNo;
            itemNo.Location = new System.Drawing.Point(0, 0);
            itemNo.Name = "itemNo";
            itemNo.Size = new System.Drawing.Size(440, 36);
            itemNo.Text = "Kaçıncı Laktasyon *";
            // 
            // itemBaslangic
            // 
            itemBaslangic.Control = dtBaslangic;
            itemBaslangic.Location = new System.Drawing.Point(0, 36);
            itemBaslangic.Name = "itemBaslangic";
            itemBaslangic.Size = new System.Drawing.Size(440, 36);
            itemBaslangic.Text = "Laktasyon Başlangıcı *";
            // 
            // itemBitis
            // 
            itemBitis.Control = dtBitis;
            itemBitis.Location = new System.Drawing.Point(0, 72);
            itemBitis.Name = "itemBitis";
            itemBitis.Size = new System.Drawing.Size(440, 36);
            itemBitis.Text = "Laktasyon Bitişi";
            // 
            // itemKuruDonemGun
            // 
            itemKuruDonemGun.Control = spnKuruDonemGun;
            itemKuruDonemGun.Location = new System.Drawing.Point(0, 108);
            itemKuruDonemGun.Name = "itemKuruDonemGun";
            itemKuruDonemGun.Size = new System.Drawing.Size(440, 36);
            itemKuruDonemGun.Text = "Kuru Dönem (gün)";
            // 
            // boslukAlt
            // 
            boslukAlt.Location = new System.Drawing.Point(0, 144);
            boslukAlt.Name = "boslukAlt";
            boslukAlt.Size = new System.Drawing.Size(440, 10);
            // 
            // LaktasyonDuzenleForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(460, 226);
            Controls.Add(layoutControl);
            Name = "LaktasyonDuzenleForm";
            Controls.SetChildIndex(layoutControl, 0);
            ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit();
            layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)spnNo.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtBaslangic.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtBaslangic.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtBitis.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtBitis.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnKuruDonemGun.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutRoot).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemNo).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemBaslangic).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemBitis).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemKuruDonemGun).EndInit();
            ((System.ComponentModel.ISupportInitialize)boslukAlt).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl;
        private DevExpress.XtraLayout.LayoutControlGroup layoutRoot;
        private DevExpress.XtraEditors.SpinEdit spnNo;
        private DevExpress.XtraEditors.DateEdit dtBaslangic;
        private DevExpress.XtraEditors.DateEdit dtBitis;
        private DevExpress.XtraEditors.SpinEdit spnKuruDonemGun;
        private DevExpress.XtraLayout.LayoutControlItem itemNo;
        private DevExpress.XtraLayout.LayoutControlItem itemBaslangic;
        private DevExpress.XtraLayout.LayoutControlItem itemBitis;
        private DevExpress.XtraLayout.LayoutControlItem itemKuruDonemGun;
        private DevExpress.XtraLayout.EmptySpaceItem boslukAlt;
    }
}
