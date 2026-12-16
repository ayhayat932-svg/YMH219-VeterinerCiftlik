namespace VeterinerCiftlik.UI
{
    partial class SaglikKaydiDuzenleForm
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
            memTeshis = new DevExpress.XtraEditors.MemoEdit();
            memTedavi = new DevExpress.XtraEditors.MemoEdit();
            memNot = new DevExpress.XtraEditors.MemoEdit();
            layoutRoot = new DevExpress.XtraLayout.LayoutControlGroup();
            itemTarih = new DevExpress.XtraLayout.LayoutControlItem();
            itemGrup = new DevExpress.XtraLayout.LayoutControlItem();
            itemTeshis = new DevExpress.XtraLayout.LayoutControlItem();
            itemTedavi = new DevExpress.XtraLayout.LayoutControlItem();
            itemNot = new DevExpress.XtraLayout.LayoutControlItem();
            boslukAlt = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit();
            layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lkpGrup.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memTeshis.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memTedavi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memNot.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutRoot).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemTarih).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemGrup).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemTeshis).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemTedavi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemNot).BeginInit();
            ((System.ComponentModel.ISupportInitialize)boslukAlt).BeginInit();
            SuspendLayout();
            // 
            // layoutControl
            // 
            layoutControl.AllowCustomization = false;
            layoutControl.Controls.Add(dtTarih);
            layoutControl.Controls.Add(lkpGrup);
            layoutControl.Controls.Add(memTeshis);
            layoutControl.Controls.Add(memTedavi);
            layoutControl.Controls.Add(memNot);
            layoutControl.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutControl.Location = new System.Drawing.Point(0, 0);
            layoutControl.Name = "layoutControl";
            layoutControl.Root = layoutRoot;
            layoutControl.Size = new System.Drawing.Size(460, 282);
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
            dtTarih.EditValueChanged += DtTarih_EditValueChanged;
            // 
            // lkpGrup
            // 
            lkpGrup.Location = new System.Drawing.Point(120, 48);
            lkpGrup.Name = "lkpGrup";
            lkpGrup.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Clear) });
            lkpGrup.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad", "Grup Amacı") });
            lkpGrup.Properties.DisplayMember = "Ad";
            lkpGrup.Properties.NullText = "Grup yok";
            lkpGrup.Properties.ValueMember = "Id";
            lkpGrup.Size = new System.Drawing.Size(328, 28);
            lkpGrup.StyleController = layoutControl;
            lkpGrup.TabIndex = 1;
            lkpGrup.ButtonClick += Lookup_ButtonClick;
            // 
            // memTeshis
            // 
            memTeshis.Location = new System.Drawing.Point(120, 84);
            memTeshis.Name = "memTeshis";
            memTeshis.Properties.MaxLength = 500;
            memTeshis.Size = new System.Drawing.Size(328, 56);
            memTeshis.StyleController = layoutControl;
            memTeshis.TabIndex = 2;
            // 
            // memTedavi
            // 
            memTedavi.Location = new System.Drawing.Point(120, 148);
            memTedavi.Name = "memTedavi";
            memTedavi.Properties.MaxLength = 500;
            memTedavi.Size = new System.Drawing.Size(328, 44);
            memTedavi.StyleController = layoutControl;
            memTedavi.TabIndex = 3;
            // 
            // memNot
            // 
            memNot.Location = new System.Drawing.Point(120, 200);
            memNot.Name = "memNot";
            memNot.Properties.MaxLength = 1000;
            memNot.Size = new System.Drawing.Size(328, 56);
            memNot.StyleController = layoutControl;
            memNot.TabIndex = 4;
            // 
            // layoutRoot
            // 
            layoutRoot.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            layoutRoot.GroupBordersVisible = false;
            layoutRoot.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { itemTarih, itemGrup, itemTeshis, itemTedavi, itemNot, boslukAlt });
            layoutRoot.Name = "layoutRoot";
            layoutRoot.Size = new System.Drawing.Size(460, 282);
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
            itemGrup.Text = "Grup";
            // 
            // itemTeshis
            // 
            itemTeshis.Control = memTeshis;
            itemTeshis.Location = new System.Drawing.Point(0, 72);
            itemTeshis.Name = "itemTeshis";
            itemTeshis.Size = new System.Drawing.Size(440, 64);
            itemTeshis.Text = "Teşhis *";
            // 
            // itemTedavi
            // 
            itemTedavi.Control = memTedavi;
            itemTedavi.Location = new System.Drawing.Point(0, 136);
            itemTedavi.Name = "itemTedavi";
            itemTedavi.Size = new System.Drawing.Size(440, 52);
            itemTedavi.Text = "Tedavi";
            // 
            // itemNot
            // 
            itemNot.Control = memNot;
            itemNot.Location = new System.Drawing.Point(0, 188);
            itemNot.Name = "itemNot";
            itemNot.Size = new System.Drawing.Size(440, 64);
            itemNot.Text = "Not";
            // 
            // boslukAlt
            // 
            boslukAlt.Location = new System.Drawing.Point(0, 252);
            boslukAlt.Name = "boslukAlt";
            boslukAlt.Size = new System.Drawing.Size(440, 10);
            // 
            // SaglikKaydiDuzenleForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(460, 334);
            Controls.Add(layoutControl);
            Name = "SaglikKaydiDuzenleForm";
            Controls.SetChildIndex(layoutControl, 0);
            ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit();
            layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lkpGrup.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)memTeshis.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)memTedavi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)memNot.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutRoot).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemTarih).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemGrup).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemTeshis).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemTedavi).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemNot).EndInit();
            ((System.ComponentModel.ISupportInitialize)boslukAlt).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl;
        private DevExpress.XtraLayout.LayoutControlGroup layoutRoot;
        private DevExpress.XtraEditors.DateEdit dtTarih;
        private DevExpress.XtraEditors.LookUpEdit lkpGrup;
        private DevExpress.XtraEditors.MemoEdit memTeshis;
        private DevExpress.XtraEditors.MemoEdit memTedavi;
        private DevExpress.XtraEditors.MemoEdit memNot;
        private DevExpress.XtraLayout.LayoutControlItem itemTarih;
        private DevExpress.XtraLayout.LayoutControlItem itemGrup;
        private DevExpress.XtraLayout.LayoutControlItem itemTeshis;
        private DevExpress.XtraLayout.LayoutControlItem itemTedavi;
        private DevExpress.XtraLayout.LayoutControlItem itemNot;
        private DevExpress.XtraLayout.EmptySpaceItem boslukAlt;
    }
}
