namespace VeterinerCiftlik.UI
{
    partial class PadokDuzenleForm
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
            spnKapasite = new DevExpress.XtraEditors.SpinEdit();
            layoutRoot = new DevExpress.XtraLayout.LayoutControlGroup();
            itemAd = new DevExpress.XtraLayout.LayoutControlItem();
            itemKapasite = new DevExpress.XtraLayout.LayoutControlItem();
            boslukAlt = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit();
            layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnKapasite.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutRoot).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemAd).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemKapasite).BeginInit();
            ((System.ComponentModel.ISupportInitialize)boslukAlt).BeginInit();
            SuspendLayout();
            // 
            // layoutControl
            // 
            layoutControl.AllowCustomization = false;
            layoutControl.Controls.Add(txtAd);
            layoutControl.Controls.Add(spnKapasite);
            layoutControl.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutControl.Location = new System.Drawing.Point(0, 0);
            layoutControl.Name = "layoutControl";
            layoutControl.Root = layoutRoot;
            layoutControl.Size = new System.Drawing.Size(460, 102);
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
            // spnKapasite
            // 
            spnKapasite.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnKapasite.Location = new System.Drawing.Point(120, 48);
            spnKapasite.Name = "spnKapasite";
            spnKapasite.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnKapasite.Properties.IsFloatValue = false;
            spnKapasite.Properties.MaskSettings.Set("mask", "n0");
            spnKapasite.Properties.MaxValue = new decimal(new int[] { 10000, 0, 0, 0 });
            spnKapasite.Properties.UseMaskAsDisplayFormat = true;
            spnKapasite.Size = new System.Drawing.Size(328, 28);
            spnKapasite.StyleController = layoutControl;
            spnKapasite.TabIndex = 1;
            // 
            // layoutRoot
            // 
            layoutRoot.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            layoutRoot.GroupBordersVisible = false;
            layoutRoot.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { itemAd, itemKapasite, boslukAlt });
            layoutRoot.Name = "layoutRoot";
            layoutRoot.Size = new System.Drawing.Size(460, 102);
            layoutRoot.TextVisible = false;
            // 
            // itemAd
            // 
            itemAd.Control = txtAd;
            itemAd.Location = new System.Drawing.Point(0, 0);
            itemAd.Name = "itemAd";
            itemAd.Size = new System.Drawing.Size(440, 36);
            itemAd.Text = "Padok Adı *";
            // 
            // itemKapasite
            // 
            itemKapasite.Control = spnKapasite;
            itemKapasite.Location = new System.Drawing.Point(0, 36);
            itemKapasite.Name = "itemKapasite";
            itemKapasite.Size = new System.Drawing.Size(440, 36);
            itemKapasite.Text = "Kapasite (hayvan) *";
            // 
            // boslukAlt
            // 
            boslukAlt.Location = new System.Drawing.Point(0, 72);
            boslukAlt.Name = "boslukAlt";
            boslukAlt.Size = new System.Drawing.Size(440, 10);
            // 
            // PadokDuzenleForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(460, 154);
            Controls.Add(layoutControl);
            Name = "PadokDuzenleForm";
            Controls.SetChildIndex(layoutControl, 0);
            ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit();
            layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnKapasite.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutRoot).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemAd).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemKapasite).EndInit();
            ((System.ComponentModel.ISupportInitialize)boslukAlt).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl;
        private DevExpress.XtraLayout.LayoutControlGroup layoutRoot;
        private DevExpress.XtraEditors.TextEdit txtAd;
        private DevExpress.XtraEditors.SpinEdit spnKapasite;
        private DevExpress.XtraLayout.LayoutControlItem itemAd;
        private DevExpress.XtraLayout.LayoutControlItem itemKapasite;
        private DevExpress.XtraLayout.EmptySpaceItem boslukAlt;
    }
}
