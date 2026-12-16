namespace VeterinerCiftlik.UI
{
    partial class AsiProgramiDuzenleForm
    {
        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            layoutControl = new DevExpress.XtraLayout.LayoutControl();
            lkpTur = new DevExpress.XtraEditors.LookUpEdit();
            cmbAsiAdi = new DevExpress.XtraEditors.ComboBoxEdit();
            spnTekrarGun = new DevExpress.XtraEditors.SpinEdit();
            layoutRoot = new DevExpress.XtraLayout.LayoutControlGroup();
            itemTur = new DevExpress.XtraLayout.LayoutControlItem();
            itemAsiAdi = new DevExpress.XtraLayout.LayoutControlItem();
            itemTekrarGun = new DevExpress.XtraLayout.LayoutControlItem();
            boslukAlt = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit();
            layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)lkpTur.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbAsiAdi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnTekrarGun.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutRoot).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemTur).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemAsiAdi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemTekrarGun).BeginInit();
            ((System.ComponentModel.ISupportInitialize)boslukAlt).BeginInit();
            SuspendLayout();
            // 
            // layoutControl
            // 
            layoutControl.AllowCustomization = false;
            layoutControl.Controls.Add(lkpTur);
            layoutControl.Controls.Add(cmbAsiAdi);
            layoutControl.Controls.Add(spnTekrarGun);
            layoutControl.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutControl.Location = new System.Drawing.Point(0, 0);
            layoutControl.Name = "layoutControl";
            layoutControl.Root = layoutRoot;
            layoutControl.Size = new System.Drawing.Size(460, 138);
            layoutControl.TabIndex = 0;
            // 
            // lkpTur
            // 
            lkpTur.Location = new System.Drawing.Point(120, 12);
            lkpTur.Name = "lkpTur";
            lkpTur.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lkpTur.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad", "Tür") });
            lkpTur.Properties.DisplayMember = "Ad";
            lkpTur.Properties.NullText = "Seçiniz";
            lkpTur.Properties.ValueMember = "Id";
            lkpTur.Size = new System.Drawing.Size(328, 28);
            lkpTur.StyleController = layoutControl;
            lkpTur.TabIndex = 0;
            lkpTur.EditValueChanged += LkpTur_EditValueChanged;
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
            // spnTekrarGun
            // 
            spnTekrarGun.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnTekrarGun.Location = new System.Drawing.Point(120, 84);
            spnTekrarGun.Name = "spnTekrarGun";
            spnTekrarGun.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnTekrarGun.Properties.IsFloatValue = false;
            spnTekrarGun.Properties.MaskSettings.Set("mask", "n0");
            spnTekrarGun.Properties.MaxValue = new decimal(new int[] { 1095, 0, 0, 0 });
            spnTekrarGun.Properties.UseMaskAsDisplayFormat = true;
            spnTekrarGun.Size = new System.Drawing.Size(328, 28);
            spnTekrarGun.StyleController = layoutControl;
            spnTekrarGun.TabIndex = 2;
            // 
            // layoutRoot
            // 
            layoutRoot.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            layoutRoot.GroupBordersVisible = false;
            layoutRoot.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { itemTur, itemAsiAdi, itemTekrarGun, boslukAlt });
            layoutRoot.Name = "layoutRoot";
            layoutRoot.Size = new System.Drawing.Size(460, 138);
            layoutRoot.TextVisible = false;
            // 
            // itemTur
            // 
            itemTur.Control = lkpTur;
            itemTur.Location = new System.Drawing.Point(0, 0);
            itemTur.Name = "itemTur";
            itemTur.Size = new System.Drawing.Size(440, 36);
            itemTur.Text = "Hayvan Türü *";
            // 
            // itemAsiAdi
            // 
            itemAsiAdi.Control = cmbAsiAdi;
            itemAsiAdi.Location = new System.Drawing.Point(0, 36);
            itemAsiAdi.Name = "itemAsiAdi";
            itemAsiAdi.Size = new System.Drawing.Size(440, 36);
            itemAsiAdi.Text = "Aşı Adı *";
            // 
            // itemTekrarGun
            // 
            itemTekrarGun.Control = spnTekrarGun;
            itemTekrarGun.Location = new System.Drawing.Point(0, 72);
            itemTekrarGun.Name = "itemTekrarGun";
            itemTekrarGun.Size = new System.Drawing.Size(440, 36);
            itemTekrarGun.Text = "Kaç Günde Bir *";
            // 
            // boslukAlt
            // 
            boslukAlt.Location = new System.Drawing.Point(0, 108);
            boslukAlt.Name = "boslukAlt";
            boslukAlt.Size = new System.Drawing.Size(440, 10);
            // 
            // AsiProgramiDuzenleForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(460, 190);
            Controls.Add(layoutControl);
            Name = "AsiProgramiDuzenleForm";
            Controls.SetChildIndex(layoutControl, 0);
            ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit();
            layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)lkpTur.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbAsiAdi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnTekrarGun.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutRoot).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemTur).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemAsiAdi).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemTekrarGun).EndInit();
            ((System.ComponentModel.ISupportInitialize)boslukAlt).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl;
        private DevExpress.XtraLayout.LayoutControlGroup layoutRoot;
        private DevExpress.XtraEditors.LookUpEdit lkpTur;
        private DevExpress.XtraEditors.ComboBoxEdit cmbAsiAdi;
        private DevExpress.XtraEditors.SpinEdit spnTekrarGun;
        private DevExpress.XtraLayout.LayoutControlItem itemTur;
        private DevExpress.XtraLayout.LayoutControlItem itemAsiAdi;
        private DevExpress.XtraLayout.LayoutControlItem itemTekrarGun;
        private DevExpress.XtraLayout.EmptySpaceItem boslukAlt;
    }
}
