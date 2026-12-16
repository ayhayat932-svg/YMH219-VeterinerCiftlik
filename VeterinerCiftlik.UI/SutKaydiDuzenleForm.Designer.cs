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
            spnSabahLt = new DevExpress.XtraEditors.SpinEdit();
            spnAksamLt = new DevExpress.XtraEditors.SpinEdit();
            layoutRoot = new DevExpress.XtraLayout.LayoutControlGroup();
            itemTarih = new DevExpress.XtraLayout.LayoutControlItem();
            itemSabahLt = new DevExpress.XtraLayout.LayoutControlItem();
            itemAksamLt = new DevExpress.XtraLayout.LayoutControlItem();
            boslukAlt = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit();
            layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnSabahLt.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnAksamLt.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutRoot).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemTarih).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemSabahLt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemAksamLt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)boslukAlt).BeginInit();
            SuspendLayout();
            // 
            // layoutControl
            // 
            layoutControl.AllowCustomization = false;
            layoutControl.Controls.Add(dtTarih);
            layoutControl.Controls.Add(spnSabahLt);
            layoutControl.Controls.Add(spnAksamLt);
            layoutControl.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutControl.Location = new System.Drawing.Point(0, 0);
            layoutControl.Name = "layoutControl";
            layoutControl.Root = layoutRoot;
            layoutControl.Size = new System.Drawing.Size(460, 138);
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
            // spnSabahLt
            // 
            spnSabahLt.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnSabahLt.Location = new System.Drawing.Point(120, 48);
            spnSabahLt.Name = "spnSabahLt";
            spnSabahLt.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnSabahLt.Properties.MaskSettings.Set("mask", "n2");
            spnSabahLt.Properties.MaxValue = new decimal(new int[] { 200, 0, 0, 0 });
            spnSabahLt.Properties.UseMaskAsDisplayFormat = true;
            spnSabahLt.Size = new System.Drawing.Size(328, 28);
            spnSabahLt.StyleController = layoutControl;
            spnSabahLt.TabIndex = 1;
            // 
            // spnAksamLt
            // 
            spnAksamLt.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnAksamLt.Location = new System.Drawing.Point(120, 84);
            spnAksamLt.Name = "spnAksamLt";
            spnAksamLt.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnAksamLt.Properties.MaskSettings.Set("mask", "n2");
            spnAksamLt.Properties.MaxValue = new decimal(new int[] { 200, 0, 0, 0 });
            spnAksamLt.Properties.UseMaskAsDisplayFormat = true;
            spnAksamLt.Size = new System.Drawing.Size(328, 28);
            spnAksamLt.StyleController = layoutControl;
            spnAksamLt.TabIndex = 2;
            // 
            // layoutRoot
            // 
            layoutRoot.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            layoutRoot.GroupBordersVisible = false;
            layoutRoot.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { itemTarih, itemSabahLt, itemAksamLt, boslukAlt });
            layoutRoot.Name = "layoutRoot";
            layoutRoot.Size = new System.Drawing.Size(460, 138);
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
            // itemSabahLt
            // 
            itemSabahLt.Control = spnSabahLt;
            itemSabahLt.Location = new System.Drawing.Point(0, 36);
            itemSabahLt.Name = "itemSabahLt";
            itemSabahLt.Size = new System.Drawing.Size(440, 36);
            itemSabahLt.Text = "Sabah Sütü (lt)";
            // 
            // itemAksamLt
            // 
            itemAksamLt.Control = spnAksamLt;
            itemAksamLt.Location = new System.Drawing.Point(0, 72);
            itemAksamLt.Name = "itemAksamLt";
            itemAksamLt.Size = new System.Drawing.Size(440, 36);
            itemAksamLt.Text = "Akşam Sütü (lt)";
            // 
            // boslukAlt
            // 
            boslukAlt.Location = new System.Drawing.Point(0, 108);
            boslukAlt.Name = "boslukAlt";
            boslukAlt.Size = new System.Drawing.Size(440, 10);
            // 
            // SutKaydiDuzenleForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(460, 190);
            Controls.Add(layoutControl);
            Name = "SutKaydiDuzenleForm";
            Controls.SetChildIndex(layoutControl, 0);
            ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit();
            layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnSabahLt.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnAksamLt.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutRoot).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemTarih).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemSabahLt).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemAksamLt).EndInit();
            ((System.ComponentModel.ISupportInitialize)boslukAlt).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl;
        private DevExpress.XtraLayout.LayoutControlGroup layoutRoot;
        private DevExpress.XtraEditors.DateEdit dtTarih;
        private DevExpress.XtraEditors.SpinEdit spnSabahLt;
        private DevExpress.XtraEditors.SpinEdit spnAksamLt;
        private DevExpress.XtraLayout.LayoutControlItem itemTarih;
        private DevExpress.XtraLayout.LayoutControlItem itemSabahLt;
        private DevExpress.XtraLayout.LayoutControlItem itemAksamLt;
        private DevExpress.XtraLayout.EmptySpaceItem boslukAlt;
    }
}
