namespace VeterinerCiftlik.UI
{
    partial class UyariListeForm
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
            btnKurallar = new DevExpress.XtraEditors.SimpleButton();
            btnOkundu = new DevExpress.XtraEditors.SimpleButton();
            btnTumunuOkundu = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            chkOkunanlar = new DevExpress.XtraEditors.CheckEdit();
            btnYorum = new DevExpress.XtraEditors.SimpleButton();
            gridControl = new DevExpress.XtraGrid.GridControl();
            gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
            pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chkOkunanlar.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridControl).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
            SuspendLayout();
            //
            // pnlUst
            //
            pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlUst.Controls.Add(btnKurallar);
            pnlUst.Controls.Add(btnOkundu);
            pnlUst.Controls.Add(btnTumunuOkundu);
            pnlUst.Controls.Add(btnSil);
            pnlUst.Controls.Add(chkOkunanlar);
            pnlUst.Controls.Add(btnYorum);
            pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            pnlUst.Location = new System.Drawing.Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new System.Drawing.Size(1100, 52);
            pnlUst.TabIndex = 0;
            //
            // btnKurallar
            //
            btnKurallar.Location = new System.Drawing.Point(12, 10);
            btnKurallar.Name = "btnKurallar";
            btnKurallar.Size = new System.Drawing.Size(150, 32);
            btnKurallar.TabIndex = 0;
            btnKurallar.Text = "Kuralları Çalıştır";
            btnKurallar.Click += BtnKurallar_Click;
            //
            // btnOkundu
            //
            btnOkundu.Enabled = false;
            btnOkundu.Location = new System.Drawing.Point(168, 10);
            btnOkundu.Name = "btnOkundu";
            btnOkundu.Size = new System.Drawing.Size(146, 32);
            btnOkundu.TabIndex = 1;
            btnOkundu.Text = "Okundu İşaretle";
            btnOkundu.Click += BtnOkundu_Click;
            //
            // btnTumunuOkundu
            //
            btnTumunuOkundu.Location = new System.Drawing.Point(320, 10);
            btnTumunuOkundu.Name = "btnTumunuOkundu";
            btnTumunuOkundu.Size = new System.Drawing.Size(168, 32);
            btnTumunuOkundu.TabIndex = 2;
            btnTumunuOkundu.Text = "Tümünü Okundu Yap";
            btnTumunuOkundu.Click += BtnTumunuOkundu_Click;
            //
            // btnSil
            //
            btnSil.Enabled = false;
            btnSil.Location = new System.Drawing.Point(494, 10);
            btnSil.Name = "btnSil";
            btnSil.Size = new System.Drawing.Size(90, 32);
            btnSil.TabIndex = 3;
            btnSil.Text = "Sil";
            btnSil.Click += BtnSil_Click;
            //
            // chkOkunanlar
            //
            chkOkunanlar.Location = new System.Drawing.Point(600, 15);
            chkOkunanlar.Name = "chkOkunanlar";
            chkOkunanlar.Properties.Caption = "Okunanları da göster";
            chkOkunanlar.Size = new System.Drawing.Size(150, 22);
            chkOkunanlar.TabIndex = 4;
            chkOkunanlar.CheckedChanged += ChkOkunanlar_CheckedChanged;
            //
            // btnYorum
            //
            btnYorum.Location = new System.Drawing.Point(760, 10);
            btnYorum.Name = "btnYorum";
            btnYorum.Size = new System.Drawing.Size(180, 32);
            btnYorum.TabIndex = 5;
            btnYorum.Text = "Yapay Zeka Yorumu Al";
            btnYorum.Click += BtnYorum_Click;
            //
            // gridControl
            //
            gridControl.Dock = System.Windows.Forms.DockStyle.Fill;
            gridControl.Location = new System.Drawing.Point(0, 52);
            gridControl.MainView = gridView;
            gridControl.Name = "gridControl";
            gridControl.Size = new System.Drawing.Size(1100, 548);
            gridControl.TabIndex = 1;
            gridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView });
            //
            // gridView
            //
            gridView.GridControl = gridControl;
            gridView.GroupPanelText = "Gruplamak için bir sütun başlığını buraya sürükleyin";
            gridView.Name = "gridView";
            gridView.OptionsBehavior.AutoExpandAllGroups = true;
            gridView.OptionsBehavior.Editable = false;
            gridView.OptionsSelection.MultiSelect = true;
            gridView.OptionsView.ColumnAutoWidth = false;
            gridView.OptionsView.RowAutoHeight = true;
            //
            // UyariListeForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1100, 600);
            Controls.Add(gridControl);
            Controls.Add(pnlUst);
            Name = "UyariListeForm";
            Text = "Uyarılar";
            ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
            pnlUst.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chkOkunanlar.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridControl).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.SimpleButton btnKurallar;
        private DevExpress.XtraEditors.SimpleButton btnOkundu;
        private DevExpress.XtraEditors.SimpleButton btnTumunuOkundu;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.CheckEdit chkOkunanlar;
        private DevExpress.XtraEditors.SimpleButton btnYorum;
        private DevExpress.XtraGrid.GridControl gridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView;
    }
}
