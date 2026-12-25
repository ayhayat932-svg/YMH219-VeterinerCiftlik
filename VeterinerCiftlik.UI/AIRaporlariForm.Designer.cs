namespace VeterinerCiftlik.UI
{
    partial class AIRaporlariForm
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
            pnlUst = new DevExpress.XtraEditors.PanelControl();
            btnGenel = new DevExpress.XtraEditors.SimpleButton();
            lkpHayvan = new DevExpress.XtraEditors.LookUpEdit();
            btnHayvan = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            btnKopyala = new DevExpress.XtraEditors.SimpleButton();
            lblBilgi = new DevExpress.XtraEditors.LabelControl();
            bolunmus = new DevExpress.XtraEditors.SplitContainerControl();
            gridControl = new DevExpress.XtraGrid.GridControl();
            gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            memIcerik = new DevExpress.XtraEditors.MemoEdit();
            ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
            pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)lkpHayvan.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bolunmus).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bolunmus.Panel1).BeginInit();
            bolunmus.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bolunmus.Panel2).BeginInit();
            bolunmus.Panel2.SuspendLayout();
            bolunmus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridControl).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memIcerik.Properties).BeginInit();
            SuspendLayout();
            //
            // pnlUst
            //
            pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlUst.Controls.Add(btnGenel);
            pnlUst.Controls.Add(lkpHayvan);
            pnlUst.Controls.Add(btnHayvan);
            pnlUst.Controls.Add(btnSil);
            pnlUst.Controls.Add(btnKopyala);
            pnlUst.Controls.Add(lblBilgi);
            pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            pnlUst.Location = new System.Drawing.Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new System.Drawing.Size(1100, 80);
            pnlUst.TabIndex = 0;
            //
            // btnGenel
            //
            btnGenel.Location = new System.Drawing.Point(12, 10);
            btnGenel.Name = "btnGenel";
            btnGenel.Size = new System.Drawing.Size(224, 32);
            btnGenel.TabIndex = 0;
            btnGenel.Text = "Haftalık Genel Rapor Oluştur";
            btnGenel.Click += BtnGenel_Click;
            //
            // lkpHayvan
            //
            lkpHayvan.Location = new System.Drawing.Point(254, 14);
            lkpHayvan.Name = "lkpHayvan";
            lkpHayvan.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Clear) });
            lkpHayvan.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("KupeNo", "Hayvan / Sürü"), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Irk", "Irk") });
            lkpHayvan.Properties.DisplayMember = "KupeNo";
            lkpHayvan.Properties.NullText = "Hayvan seçin";
            lkpHayvan.Properties.ValueMember = "Id";
            lkpHayvan.Size = new System.Drawing.Size(160, 24);
            lkpHayvan.TabIndex = 1;
            lkpHayvan.EditValueChanged += LkpHayvan_EditValueChanged;
            lkpHayvan.ButtonClick += LkpHayvan_ButtonClick;
            //
            // btnHayvan
            //
            btnHayvan.Location = new System.Drawing.Point(420, 10);
            btnHayvan.Name = "btnHayvan";
            btnHayvan.Size = new System.Drawing.Size(190, 32);
            btnHayvan.TabIndex = 2;
            btnHayvan.Text = "Hayvan Raporu Oluştur";
            btnHayvan.Click += BtnHayvan_Click;
            //
            // btnSil
            //
            btnSil.Location = new System.Drawing.Point(628, 10);
            btnSil.Name = "btnSil";
            btnSil.Size = new System.Drawing.Size(90, 32);
            btnSil.TabIndex = 3;
            btnSil.Text = "Sil";
            btnSil.Click += BtnSil_Click;
            //
            // btnKopyala
            //
            btnKopyala.Location = new System.Drawing.Point(724, 10);
            btnKopyala.Name = "btnKopyala";
            btnKopyala.Size = new System.Drawing.Size(146, 32);
            btnKopyala.TabIndex = 4;
            btnKopyala.Text = "Panoya Kopyala";
            btnKopyala.Click += BtnKopyala_Click;
            //
            // lblBilgi
            //
            lblBilgi.Appearance.ForeColor = System.Drawing.Color.Gray;
            lblBilgi.Appearance.Options.UseForeColor = true;
            lblBilgi.Location = new System.Drawing.Point(14, 54);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new System.Drawing.Size(60, 13);
            lblBilgi.TabIndex = 5;
            lblBilgi.Text = "Yapay zeka";
            //
            // bolunmus
            //
            bolunmus.Dock = System.Windows.Forms.DockStyle.Fill;
            bolunmus.Location = new System.Drawing.Point(0, 80);
            bolunmus.Name = "bolunmus";
            bolunmus.Panel1.Controls.Add(gridControl);
            bolunmus.Panel1.Text = "Raporlar";
            bolunmus.Panel2.Controls.Add(memIcerik);
            bolunmus.Panel2.Text = "Rapor";
            bolunmus.Size = new System.Drawing.Size(1100, 520);
            bolunmus.SplitterPosition = 320;
            bolunmus.TabIndex = 1;
            //
            // gridControl
            //
            gridControl.Dock = System.Windows.Forms.DockStyle.Fill;
            gridControl.Location = new System.Drawing.Point(0, 0);
            gridControl.MainView = gridView;
            gridControl.Name = "gridControl";
            gridControl.Size = new System.Drawing.Size(320, 520);
            gridControl.TabIndex = 0;
            gridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView });
            //
            // gridView
            //
            gridView.GridControl = gridControl;
            gridView.Name = "gridView";
            gridView.OptionsBehavior.Editable = false;
            gridView.OptionsView.ShowGroupPanel = false;
            //
            // memIcerik
            //
            memIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            memIcerik.Location = new System.Drawing.Point(0, 0);
            memIcerik.Name = "memIcerik";
            memIcerik.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            memIcerik.Properties.Appearance.Options.UseFont = true;
            memIcerik.Properties.ReadOnly = true;
            memIcerik.Properties.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            memIcerik.Size = new System.Drawing.Size(770, 520);
            memIcerik.TabIndex = 0;
            //
            // AIRaporlariForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1100, 600);
            Controls.Add(bolunmus);
            Controls.Add(pnlUst);
            Name = "AIRaporlariForm";
            Text = "AI Raporları";
            ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)lkpHayvan.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)bolunmus.Panel1).EndInit();
            bolunmus.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)bolunmus.Panel2).EndInit();
            bolunmus.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)bolunmus).EndInit();
            bolunmus.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridControl).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)memIcerik.Properties).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.SimpleButton btnGenel;
        private DevExpress.XtraEditors.LookUpEdit lkpHayvan;
        private DevExpress.XtraEditors.SimpleButton btnHayvan;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnKopyala;
        private DevExpress.XtraEditors.LabelControl lblBilgi;
        private DevExpress.XtraEditors.SplitContainerControl bolunmus;
        private DevExpress.XtraGrid.GridControl gridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView;
        private DevExpress.XtraEditors.MemoEdit memIcerik;
    }
}
