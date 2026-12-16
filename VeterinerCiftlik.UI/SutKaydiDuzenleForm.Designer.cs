namespace VeterinerCiftlik.UI
{
    partial class SutKaydiDuzenleForm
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
            spnGunlukVerimLt = new DevExpress.XtraEditors.SpinEdit();
            layoutRoot = new DevExpress.XtraLayout.LayoutControlGroup();
            itemTarih = new DevExpress.XtraLayout.LayoutControlItem();
            itemGunlukVerimLt = new DevExpress.XtraLayout.LayoutControlItem();
            boslukAlt = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit();
            layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnGunlukVerimLt.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutRoot).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemTarih).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemGunlukVerimLt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)boslukAlt).BeginInit();
            SuspendLayout();
            // 
            // layoutControl
            // 
            layoutControl.AllowCustomization = false;
            layoutControl.Controls.Add(dtTarih);
            layoutControl.Controls.Add(spnGunlukVerimLt);
            layoutControl.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutControl.Location = new System.Drawing.Point(0, 0);
            layoutControl.Name = "layoutControl";
            layoutControl.Root = layoutRoot;
            layoutControl.Size = new System.Drawing.Size(460, 130);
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
            // 
            // spnGunlukVerimLt
            // 
            spnGunlukVerimLt.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnGunlukVerimLt.Location = new System.Drawing.Point(120, 48);
            spnGunlukVerimLt.Name = "spnGunlukVerimLt";
            spnGunlukVerimLt.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnGunlukVerimLt.Properties.MaskSettings.Set("mask", "n2");
            spnGunlukVerimLt.Properties.MaxValue = new decimal(new int[] { 100, 0, 0, 0 });
            spnGunlukVerimLt.Properties.UseMaskAsDisplayFormat = true;
            spnGunlukVerimLt.Size = new System.Drawing.Size(328, 28);
            spnGunlukVerimLt.StyleController = layoutControl;
            spnGunlukVerimLt.TabIndex = 1;
            // 
            // layoutRoot
            // 
            layoutRoot.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            layoutRoot.GroupBordersVisible = false;
            layoutRoot.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { itemTarih, itemGunlukVerimLt, boslukAlt });
            layoutRoot.Name = "layoutRoot";
            layoutRoot.Size = new System.Drawing.Size(460, 130);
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
            // itemGunlukVerimLt
            // 
            itemGunlukVerimLt.Control = spnGunlukVerimLt;
            itemGunlukVerimLt.Location = new System.Drawing.Point(0, 36);
            itemGunlukVerimLt.Name = "itemGunlukVerimLt";
            itemGunlukVerimLt.Size = new System.Drawing.Size(440, 36);
            itemGunlukVerimLt.Text = "Günlük Verim (lt) *";
            // 
            // boslukAlt
            // 
            boslukAlt.Location = new System.Drawing.Point(0, 72);
            boslukAlt.Name = "boslukAlt";
            boslukAlt.Size = new System.Drawing.Size(440, 10);
            // 
            // SutKaydiDuzenleForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(460, 182);
            Controls.Add(layoutControl);
            Name = "SutKaydiDuzenleForm";
            Controls.SetChildIndex(layoutControl, 0);
            ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit();
            layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnGunlukVerimLt.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutRoot).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemTarih).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemGunlukVerimLt).EndInit();
            ((System.ComponentModel.ISupportInitialize)boslukAlt).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl;
        private DevExpress.XtraLayout.LayoutControlGroup layoutRoot;
        private DevExpress.XtraEditors.DateEdit dtTarih;
        private DevExpress.XtraEditors.SpinEdit spnGunlukVerimLt;
        private DevExpress.XtraLayout.LayoutControlItem itemTarih;
        private DevExpress.XtraLayout.LayoutControlItem itemGunlukVerimLt;
        private DevExpress.XtraLayout.EmptySpaceItem boslukAlt;
    }
}
