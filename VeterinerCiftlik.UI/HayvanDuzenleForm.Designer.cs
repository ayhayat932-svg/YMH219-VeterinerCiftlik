namespace VeterinerCiftlik.UI
{
    partial class HayvanDuzenleForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            layoutControl = new DevExpress.XtraLayout.LayoutControl();
            txtKupeNo = new DevExpress.XtraEditors.TextEdit();
            lkpTur = new DevExpress.XtraEditors.LookUpEdit();
            txtIrk = new DevExpress.XtraEditors.TextEdit();
            cmbCinsiyet = new DevExpress.XtraEditors.ImageComboBoxEdit();
            dtDogumTarihi = new DevExpress.XtraEditors.DateEdit();
            dtGirisTarihi = new DevExpress.XtraEditors.DateEdit();
            spnGirisKilosu = new DevExpress.XtraEditors.SpinEdit();
            cmbDurum = new DevExpress.XtraEditors.ImageComboBoxEdit();
            lkpGrup = new DevExpress.XtraEditors.LookUpEdit();
            lkpAnne = new DevExpress.XtraEditors.LookUpEdit();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnIptal = new DevExpress.XtraEditors.SimpleButton();
            layoutRoot = new DevExpress.XtraLayout.LayoutControlGroup();
            itemKupeNo = new DevExpress.XtraLayout.LayoutControlItem();
            itemTur = new DevExpress.XtraLayout.LayoutControlItem();
            itemIrk = new DevExpress.XtraLayout.LayoutControlItem();
            itemCinsiyet = new DevExpress.XtraLayout.LayoutControlItem();
            itemDogumTarihi = new DevExpress.XtraLayout.LayoutControlItem();
            itemGirisTarihi = new DevExpress.XtraLayout.LayoutControlItem();
            itemGirisKilosu = new DevExpress.XtraLayout.LayoutControlItem();
            itemDurum = new DevExpress.XtraLayout.LayoutControlItem();
            itemGrup = new DevExpress.XtraLayout.LayoutControlItem();
            itemAnne = new DevExpress.XtraLayout.LayoutControlItem();
            boslukAlt = new DevExpress.XtraLayout.EmptySpaceItem();
            boslukSol = new DevExpress.XtraLayout.EmptySpaceItem();
            itemKaydet = new DevExpress.XtraLayout.LayoutControlItem();
            itemIptal = new DevExpress.XtraLayout.LayoutControlItem();
            hataGosterici = new DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit();
            layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtKupeNo.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lkpTur.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtIrk.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbCinsiyet.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtDogumTarihi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtDogumTarihi.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtGirisTarihi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtGirisTarihi.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnGirisKilosu.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbDurum.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lkpGrup.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lkpAnne.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutRoot).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemKupeNo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemTur).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemIrk).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemCinsiyet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemDogumTarihi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemGirisTarihi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemGirisKilosu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemDurum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemGrup).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemAnne).BeginInit();
            ((System.ComponentModel.ISupportInitialize)boslukAlt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)boslukSol).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemKaydet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemIptal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)hataGosterici).BeginInit();
            SuspendLayout();
            //
            // layoutControl
            //
            layoutControl.AllowCustomization = false;
            layoutControl.Controls.Add(txtKupeNo);
            layoutControl.Controls.Add(lkpTur);
            layoutControl.Controls.Add(txtIrk);
            layoutControl.Controls.Add(cmbCinsiyet);
            layoutControl.Controls.Add(dtDogumTarihi);
            layoutControl.Controls.Add(dtGirisTarihi);
            layoutControl.Controls.Add(spnGirisKilosu);
            layoutControl.Controls.Add(cmbDurum);
            layoutControl.Controls.Add(lkpGrup);
            layoutControl.Controls.Add(lkpAnne);
            layoutControl.Controls.Add(btnKaydet);
            layoutControl.Controls.Add(btnIptal);
            layoutControl.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutControl.Location = new System.Drawing.Point(0, 0);
            layoutControl.Name = "layoutControl";
            layoutControl.Root = layoutRoot;
            layoutControl.Size = new System.Drawing.Size(460, 450);
            layoutControl.TabIndex = 0;
            //
            // txtKupeNo
            //
            txtKupeNo.Location = new System.Drawing.Point(120, 12);
            txtKupeNo.Name = "txtKupeNo";
            txtKupeNo.Properties.MaxLength = 20;
            txtKupeNo.Size = new System.Drawing.Size(328, 28);
            txtKupeNo.StyleController = layoutControl;
            txtKupeNo.TabIndex = 0;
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
            // txtIrk
            //
            txtIrk.Location = new System.Drawing.Point(120, 84);
            txtIrk.Name = "txtIrk";
            txtIrk.Properties.MaxLength = 50;
            txtIrk.Size = new System.Drawing.Size(328, 28);
            txtIrk.StyleController = layoutControl;
            txtIrk.TabIndex = 2;
            //
            // cmbCinsiyet
            //
            cmbCinsiyet.Location = new System.Drawing.Point(120, 120);
            cmbCinsiyet.Name = "cmbCinsiyet";
            cmbCinsiyet.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbCinsiyet.Size = new System.Drawing.Size(328, 28);
            cmbCinsiyet.StyleController = layoutControl;
            cmbCinsiyet.TabIndex = 3;
            //
            // dtDogumTarihi
            //
            dtDogumTarihi.EditValue = null;
            dtDogumTarihi.Location = new System.Drawing.Point(120, 156);
            dtDogumTarihi.Name = "dtDogumTarihi";
            dtDogumTarihi.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtDogumTarihi.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtDogumTarihi.Properties.NullText = "Bilinmiyor";
            dtDogumTarihi.Size = new System.Drawing.Size(328, 28);
            dtDogumTarihi.StyleController = layoutControl;
            dtDogumTarihi.TabIndex = 4;
            //
            // dtGirisTarihi
            //
            dtGirisTarihi.EditValue = null;
            dtGirisTarihi.Location = new System.Drawing.Point(120, 192);
            dtGirisTarihi.Name = "dtGirisTarihi";
            dtGirisTarihi.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtGirisTarihi.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtGirisTarihi.Size = new System.Drawing.Size(328, 28);
            dtGirisTarihi.StyleController = layoutControl;
            dtGirisTarihi.TabIndex = 5;
            //
            // spnGirisKilosu
            //
            spnGirisKilosu.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnGirisKilosu.Location = new System.Drawing.Point(120, 228);
            spnGirisKilosu.Name = "spnGirisKilosu";
            spnGirisKilosu.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnGirisKilosu.Properties.MaskSettings.Set("mask", "n2");
            spnGirisKilosu.Properties.MaxValue = new decimal(new int[] { 2000, 0, 0, 0 });
            spnGirisKilosu.Properties.UseMaskAsDisplayFormat = true;
            spnGirisKilosu.Size = new System.Drawing.Size(328, 28);
            spnGirisKilosu.StyleController = layoutControl;
            spnGirisKilosu.TabIndex = 6;
            //
            // cmbDurum
            //
            cmbDurum.Location = new System.Drawing.Point(120, 264);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbDurum.Size = new System.Drawing.Size(328, 28);
            cmbDurum.StyleController = layoutControl;
            cmbDurum.TabIndex = 7;
            cmbDurum.EditValueChanged += CmbDurum_EditValueChanged;
            //
            // lkpGrup
            //
            lkpGrup.Location = new System.Drawing.Point(120, 300);
            lkpGrup.Name = "lkpGrup";
            lkpGrup.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Clear) });
            lkpGrup.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad", "Grup") });
            lkpGrup.Properties.DisplayMember = "Ad";
            lkpGrup.Properties.NullText = "Grup yok";
            lkpGrup.Properties.ValueMember = "Id";
            lkpGrup.Size = new System.Drawing.Size(328, 28);
            lkpGrup.StyleController = layoutControl;
            lkpGrup.TabIndex = 8;
            lkpGrup.ButtonClick += Lookup_ButtonClick;
            //
            // lkpAnne
            //
            lkpAnne.Location = new System.Drawing.Point(120, 336);
            lkpAnne.Name = "lkpAnne";
            lkpAnne.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Clear) });
            lkpAnne.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("KupeNo", "Küpe No"), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Irk", "Irk") });
            lkpAnne.Properties.DisplayMember = "KupeNo";
            lkpAnne.Properties.NullText = "Bilinmiyor";
            lkpAnne.Properties.ValueMember = "Id";
            lkpAnne.Size = new System.Drawing.Size(328, 28);
            lkpAnne.StyleController = layoutControl;
            lkpAnne.TabIndex = 9;
            lkpAnne.ButtonClick += Lookup_ButtonClick;
            //
            // btnKaydet
            //
            btnKaydet.Location = new System.Drawing.Point(232, 406);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new System.Drawing.Size(106, 32);
            btnKaydet.StyleController = layoutControl;
            btnKaydet.TabIndex = 10;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += BtnKaydet_Click;
            //
            // btnIptal
            //
            btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnIptal.Location = new System.Drawing.Point(342, 406);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new System.Drawing.Size(106, 32);
            btnIptal.StyleController = layoutControl;
            btnIptal.TabIndex = 11;
            btnIptal.Text = "İptal";
            //
            // layoutRoot
            //
            layoutRoot.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            layoutRoot.GroupBordersVisible = false;
            layoutRoot.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { itemKupeNo, itemTur, itemIrk, itemCinsiyet, itemDogumTarihi, itemGirisTarihi, itemGirisKilosu, itemDurum, itemGrup, itemAnne, boslukAlt, boslukSol, itemKaydet, itemIptal });
            layoutRoot.Name = "layoutRoot";
            layoutRoot.Size = new System.Drawing.Size(460, 450);
            layoutRoot.TextVisible = false;
            //
            // itemKupeNo
            //
            itemKupeNo.Control = txtKupeNo;
            itemKupeNo.Location = new System.Drawing.Point(0, 0);
            itemKupeNo.Name = "itemKupeNo";
            itemKupeNo.Size = new System.Drawing.Size(440, 36);
            itemKupeNo.Text = "Küpe No *";
            //
            // itemTur
            //
            itemTur.Control = lkpTur;
            itemTur.Location = new System.Drawing.Point(0, 36);
            itemTur.Name = "itemTur";
            itemTur.Size = new System.Drawing.Size(440, 36);
            itemTur.Text = "Tür *";
            //
            // itemIrk
            //
            itemIrk.Control = txtIrk;
            itemIrk.Location = new System.Drawing.Point(0, 72);
            itemIrk.Name = "itemIrk";
            itemIrk.Size = new System.Drawing.Size(440, 36);
            itemIrk.Text = "Irk";
            //
            // itemCinsiyet
            //
            itemCinsiyet.Control = cmbCinsiyet;
            itemCinsiyet.Location = new System.Drawing.Point(0, 108);
            itemCinsiyet.Name = "itemCinsiyet";
            itemCinsiyet.Size = new System.Drawing.Size(440, 36);
            itemCinsiyet.Text = "Cinsiyet *";
            //
            // itemDogumTarihi
            //
            itemDogumTarihi.Control = dtDogumTarihi;
            itemDogumTarihi.Location = new System.Drawing.Point(0, 144);
            itemDogumTarihi.Name = "itemDogumTarihi";
            itemDogumTarihi.Size = new System.Drawing.Size(440, 36);
            itemDogumTarihi.Text = "Doğum Tarihi";
            //
            // itemGirisTarihi
            //
            itemGirisTarihi.Control = dtGirisTarihi;
            itemGirisTarihi.Location = new System.Drawing.Point(0, 180);
            itemGirisTarihi.Name = "itemGirisTarihi";
            itemGirisTarihi.Size = new System.Drawing.Size(440, 36);
            itemGirisTarihi.Text = "Giriş Tarihi *";
            //
            // itemGirisKilosu
            //
            itemGirisKilosu.Control = spnGirisKilosu;
            itemGirisKilosu.Location = new System.Drawing.Point(0, 216);
            itemGirisKilosu.Name = "itemGirisKilosu";
            itemGirisKilosu.Size = new System.Drawing.Size(440, 36);
            itemGirisKilosu.Text = "Giriş Kilosu (kg) *";
            //
            // itemDurum
            //
            itemDurum.Control = cmbDurum;
            itemDurum.Location = new System.Drawing.Point(0, 252);
            itemDurum.Name = "itemDurum";
            itemDurum.Size = new System.Drawing.Size(440, 36);
            itemDurum.Text = "Durum *";
            //
            // itemGrup
            //
            itemGrup.Control = lkpGrup;
            itemGrup.Location = new System.Drawing.Point(0, 288);
            itemGrup.Name = "itemGrup";
            itemGrup.Size = new System.Drawing.Size(440, 36);
            itemGrup.Text = "Grup";
            //
            // itemAnne
            //
            itemAnne.Control = lkpAnne;
            itemAnne.Location = new System.Drawing.Point(0, 324);
            itemAnne.Name = "itemAnne";
            itemAnne.Size = new System.Drawing.Size(440, 36);
            itemAnne.Text = "Anne";
            //
            // boslukAlt
            //
            boslukAlt.Location = new System.Drawing.Point(0, 360);
            boslukAlt.Name = "boslukAlt";
            boslukAlt.Size = new System.Drawing.Size(440, 34);
            //
            // boslukSol
            //
            boslukSol.Location = new System.Drawing.Point(0, 394);
            boslukSol.Name = "boslukSol";
            boslukSol.Size = new System.Drawing.Size(220, 36);
            //
            // itemKaydet
            //
            itemKaydet.Control = btnKaydet;
            itemKaydet.Location = new System.Drawing.Point(220, 394);
            itemKaydet.Name = "itemKaydet";
            itemKaydet.Size = new System.Drawing.Size(110, 36);
            itemKaydet.TextVisible = false;
            //
            // itemIptal
            //
            itemIptal.Control = btnIptal;
            itemIptal.Location = new System.Drawing.Point(330, 394);
            itemIptal.Name = "itemIptal";
            itemIptal.Size = new System.Drawing.Size(110, 36);
            itemIptal.TextVisible = false;
            //
            // hataGosterici
            //
            hataGosterici.ContainerControl = this;
            //
            // HayvanDuzenleForm
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            CancelButton = btnIptal;
            ClientSize = new System.Drawing.Size(460, 450);
            Controls.Add(layoutControl);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "HayvanDuzenleForm";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Hayvan";
            ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit();
            layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)txtKupeNo.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lkpTur.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtIrk.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbCinsiyet.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtDogumTarihi.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtDogumTarihi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtGirisTarihi.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtGirisTarihi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnGirisKilosu.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbDurum.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lkpGrup.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lkpAnne.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutRoot).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemKupeNo).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemTur).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemIrk).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemCinsiyet).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemDogumTarihi).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemGirisTarihi).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemGirisKilosu).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemDurum).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemGrup).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemAnne).EndInit();
            ((System.ComponentModel.ISupportInitialize)boslukAlt).EndInit();
            ((System.ComponentModel.ISupportInitialize)boslukSol).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemKaydet).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemIptal).EndInit();
            ((System.ComponentModel.ISupportInitialize)hataGosterici).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl;
        private DevExpress.XtraLayout.LayoutControlGroup layoutRoot;
        private DevExpress.XtraEditors.TextEdit txtKupeNo;
        private DevExpress.XtraEditors.LookUpEdit lkpTur;
        private DevExpress.XtraEditors.TextEdit txtIrk;
        private DevExpress.XtraEditors.ImageComboBoxEdit cmbCinsiyet;
        private DevExpress.XtraEditors.DateEdit dtDogumTarihi;
        private DevExpress.XtraEditors.DateEdit dtGirisTarihi;
        private DevExpress.XtraEditors.SpinEdit spnGirisKilosu;
        private DevExpress.XtraEditors.ImageComboBoxEdit cmbDurum;
        private DevExpress.XtraEditors.LookUpEdit lkpGrup;
        private DevExpress.XtraEditors.LookUpEdit lkpAnne;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
        private DevExpress.XtraLayout.LayoutControlItem itemKupeNo;
        private DevExpress.XtraLayout.LayoutControlItem itemTur;
        private DevExpress.XtraLayout.LayoutControlItem itemIrk;
        private DevExpress.XtraLayout.LayoutControlItem itemCinsiyet;
        private DevExpress.XtraLayout.LayoutControlItem itemDogumTarihi;
        private DevExpress.XtraLayout.LayoutControlItem itemGirisTarihi;
        private DevExpress.XtraLayout.LayoutControlItem itemGirisKilosu;
        private DevExpress.XtraLayout.LayoutControlItem itemDurum;
        private DevExpress.XtraLayout.LayoutControlItem itemGrup;
        private DevExpress.XtraLayout.LayoutControlItem itemAnne;
        private DevExpress.XtraLayout.EmptySpaceItem boslukAlt;
        private DevExpress.XtraLayout.EmptySpaceItem boslukSol;
        private DevExpress.XtraLayout.LayoutControlItem itemKaydet;
        private DevExpress.XtraLayout.LayoutControlItem itemIptal;
        private DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider hataGosterici;
    }
}
