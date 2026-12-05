namespace VeterinerCiftlik.UI
{
    partial class RasyonDuzenleForm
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
            memAciklama = new DevExpress.XtraEditors.MemoEdit();
            grdSatirlar = new DevExpress.XtraGrid.GridControl();
            gvSatirlar = new DevExpress.XtraGrid.Views.Grid.GridView();
            layoutRoot = new DevExpress.XtraLayout.LayoutControlGroup();
            itemAd = new DevExpress.XtraLayout.LayoutControlItem();
            itemAciklama = new DevExpress.XtraLayout.LayoutControlItem();
            itemSatirlar = new DevExpress.XtraLayout.LayoutControlItem();
            boslukAlt = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit();
            layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memAciklama.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grdSatirlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gvSatirlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutRoot).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemAd).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemAciklama).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemSatirlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)boslukAlt).BeginInit();
            SuspendLayout();
            // 
            // layoutControl
            // 
            layoutControl.AllowCustomization = false;
            layoutControl.Controls.Add(txtAd);
            layoutControl.Controls.Add(memAciklama);
            layoutControl.Controls.Add(grdSatirlar);
            layoutControl.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutControl.Location = new System.Drawing.Point(0, 0);
            layoutControl.Name = "layoutControl";
            layoutControl.Root = layoutRoot;
            layoutControl.Size = new System.Drawing.Size(460, 388);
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
            // memAciklama
            // 
            memAciklama.Location = new System.Drawing.Point(120, 48);
            memAciklama.Name = "memAciklama";
            memAciklama.Properties.MaxLength = 500;
            memAciklama.Size = new System.Drawing.Size(328, 64);
            memAciklama.StyleController = layoutControl;
            memAciklama.TabIndex = 1;
            // 
            // grdSatirlar
            // 
            grdSatirlar.Location = new System.Drawing.Point(12, 140);
            grdSatirlar.MainView = gvSatirlar;
            grdSatirlar.Name = "grdSatirlar";
            grdSatirlar.Size = new System.Drawing.Size(436, 220);
            grdSatirlar.TabIndex = 2;
            grdSatirlar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvSatirlar });
            // 
            // gvSatirlar
            // 
            gvSatirlar.GridControl = grdSatirlar;
            gvSatirlar.Name = "gvSatirlar";
            gvSatirlar.NewItemRowText = "Yeni satÄ±r eklemek iÃ§in buraya tÄ±klayÄ±n";
            gvSatirlar.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
            gvSatirlar.OptionsView.ShowGroupPanel = false;
            gvSatirlar.OptionsView.ShowFooter = true;
            // 
            // layoutRoot
            // 
            layoutRoot.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            layoutRoot.GroupBordersVisible = false;
            layoutRoot.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { itemAd, itemAciklama, itemSatirlar, boslukAlt });
            layoutRoot.Name = "layoutRoot";
            layoutRoot.Size = new System.Drawing.Size(460, 388);
            layoutRoot.TextVisible = false;
            // 
            // itemAd
            // 
            itemAd.Control = txtAd;
            itemAd.Location = new System.Drawing.Point(0, 0);
            itemAd.Name = "itemAd";
            itemAd.Size = new System.Drawing.Size(440, 36);
            itemAd.Text = "Rasyon AdÄ± *";
            // 
            // itemAciklama
            // 
            itemAciklama.Control = memAciklama;
            itemAciklama.Location = new System.Drawing.Point(0, 36);
            itemAciklama.Name = "itemAciklama";
            itemAciklama.Size = new System.Drawing.Size(440, 72);
            itemAciklama.Text = "AÃ§Ä±klama";
            // 
            // itemSatirlar
            // 
            itemSatirlar.Control = grdSatirlar;
            itemSatirlar.Location = new System.Drawing.Point(0, 108);
            itemSatirlar.Name = "itemSatirlar";
            itemSatirlar.Size = new System.Drawing.Size(440, 250);
            itemSatirlar.TextLocation = DevExpress.Utils.Locations.Top;
            itemSatirlar.Text = "Yemler (hayvan baÅŸÄ± gÃ¼nlÃ¼k) *";
            // 
            // boslukAlt
            // 
            boslukAlt.Location = new System.Drawing.Point(0, 358);
            boslukAlt.Name = "boslukAlt";
            boslukAlt.Size = new System.Drawing.Size(440, 10);
            // 
            // RasyonDuzenleForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(460, 440);
            Controls.Add(layoutControl);
            Name = "RasyonDuzenleForm";
            Controls.SetChildIndex(layoutControl, 0);
            ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit();
            layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)memAciklama.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grdSatirlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gvSatirlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutRoot).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemAd).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemAciklama).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemSatirlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)boslukAlt).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl;
        private DevExpress.XtraLayout.LayoutControlGroup layoutRoot;
        private DevExpress.XtraEditors.TextEdit txtAd;
        private DevExpress.XtraEditors.MemoEdit memAciklama;
        private DevExpress.XtraGrid.GridControl grdSatirlar;
        private DevExpress.XtraGrid.Views.Grid.GridView gvSatirlar;
        private DevExpress.XtraLayout.LayoutControlItem itemAd;
        private DevExpress.XtraLayout.LayoutControlItem itemAciklama;
        private DevExpress.XtraLayout.LayoutControlItem itemSatirlar;
        private DevExpress.XtraLayout.EmptySpaceItem boslukAlt;
    }
}
