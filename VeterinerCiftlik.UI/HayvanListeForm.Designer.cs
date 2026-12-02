namespace VeterinerCiftlik.UI
{
    partial class HayvanListeForm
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
            btnYeni = new DevExpress.XtraEditors.SimpleButton();
            btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            btnYenile = new DevExpress.XtraEditors.SimpleButton();
            gridControl = new DevExpress.XtraGrid.GridControl();
            gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            colKupeNo = new DevExpress.XtraGrid.Columns.GridColumn();
            colTur = new DevExpress.XtraGrid.Columns.GridColumn();
            colIrk = new DevExpress.XtraGrid.Columns.GridColumn();
            colCinsiyet = new DevExpress.XtraGrid.Columns.GridColumn();
            colDogumTarihi = new DevExpress.XtraGrid.Columns.GridColumn();
            colYasAy = new DevExpress.XtraGrid.Columns.GridColumn();
            colGirisTarihi = new DevExpress.XtraGrid.Columns.GridColumn();
            colGirisKilosu = new DevExpress.XtraGrid.Columns.GridColumn();
            colGrup = new DevExpress.XtraGrid.Columns.GridColumn();
            colAnne = new DevExpress.XtraGrid.Columns.GridColumn();
            colDurum = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
            pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridControl).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
            SuspendLayout();
            //
            // pnlUst
            //
            pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlUst.Controls.Add(btnYeni);
            pnlUst.Controls.Add(btnDuzenle);
            pnlUst.Controls.Add(btnSil);
            pnlUst.Controls.Add(btnYenile);
            pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            pnlUst.Location = new System.Drawing.Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new System.Drawing.Size(1100, 52);
            pnlUst.TabIndex = 0;
            //
            // btnYeni
            //
            btnYeni.Location = new System.Drawing.Point(12, 10);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new System.Drawing.Size(100, 32);
            btnYeni.TabIndex = 0;
            btnYeni.Text = "Yeni";
            btnYeni.Click += BtnYeni_Click;
            //
            // btnDuzenle
            //
            btnDuzenle.Enabled = false;
            btnDuzenle.Location = new System.Drawing.Point(118, 10);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new System.Drawing.Size(100, 32);
            btnDuzenle.TabIndex = 1;
            btnDuzenle.Text = "Düzenle";
            btnDuzenle.Click += BtnDuzenle_Click;
            //
            // btnSil
            //
            btnSil.Enabled = false;
            btnSil.Location = new System.Drawing.Point(224, 10);
            btnSil.Name = "btnSil";
            btnSil.Size = new System.Drawing.Size(100, 32);
            btnSil.TabIndex = 2;
            btnSil.Text = "Sil";
            btnSil.Click += BtnSil_Click;
            //
            // btnYenile
            //
            btnYenile.Location = new System.Drawing.Point(330, 10);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new System.Drawing.Size(100, 32);
            btnYenile.TabIndex = 3;
            btnYenile.Text = "Yenile";
            btnYenile.Click += BtnYenile_Click;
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
            gridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colKupeNo, colTur, colIrk, colCinsiyet, colDogumTarihi, colYasAy, colGirisTarihi, colGirisKilosu, colGrup, colAnne, colDurum });
            gridView.GridControl = gridControl;
            gridView.GroupPanelText = "Gruplamak için bir sütun başlığını buraya sürükleyin";
            gridView.Name = "gridView";
            gridView.OptionsBehavior.Editable = false;
            gridView.OptionsFind.AlwaysVisible = true;
            gridView.OptionsFind.FindNullPrompt = "Aranacak metni yazın...";
            gridView.OptionsFind.ShowClearButton = false;
            gridView.OptionsFind.ShowCloseButton = false;
            gridView.OptionsFind.ShowFindButton = false;
            gridView.OptionsView.ShowFooter = true;
            gridView.FocusedRowObjectChanged += GridView_FocusedRowObjectChanged;
            gridView.DoubleClick += GridView_DoubleClick;
            //
            // colKupeNo
            //
            colKupeNo.Caption = "Küpe No";
            colKupeNo.FieldName = "KupeNo";
            colKupeNo.Name = "colKupeNo";
            colKupeNo.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] { new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "KupeNo", "Toplam: {0}") });
            colKupeNo.Visible = true;
            colKupeNo.VisibleIndex = 0;
            //
            // colTur
            //
            colTur.Caption = "Tür";
            colTur.FieldName = "HayvanTuru.Ad";
            colTur.Name = "colTur";
            colTur.Visible = true;
            colTur.VisibleIndex = 1;
            //
            // colIrk
            //
            colIrk.Caption = "Irk";
            colIrk.FieldName = "Irk";
            colIrk.Name = "colIrk";
            colIrk.Visible = true;
            colIrk.VisibleIndex = 2;
            //
            // colCinsiyet
            //
            colCinsiyet.Caption = "Cinsiyet";
            colCinsiyet.FieldName = "Cinsiyet";
            colCinsiyet.Name = "colCinsiyet";
            colCinsiyet.Visible = true;
            colCinsiyet.VisibleIndex = 3;
            //
            // colDogumTarihi
            //
            colDogumTarihi.Caption = "Doğum Tarihi";
            colDogumTarihi.DisplayFormat.FormatString = "dd.MM.yyyy";
            colDogumTarihi.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colDogumTarihi.FieldName = "DogumTarihi";
            colDogumTarihi.Name = "colDogumTarihi";
            colDogumTarihi.Visible = true;
            colDogumTarihi.VisibleIndex = 4;
            //
            // colYasAy
            //
            colYasAy.Caption = "Yaş (Ay)";
            colYasAy.FieldName = "YasAy";
            colYasAy.Name = "colYasAy";
            colYasAy.Visible = true;
            colYasAy.VisibleIndex = 5;
            //
            // colGirisTarihi
            //
            colGirisTarihi.Caption = "Giriş Tarihi";
            colGirisTarihi.DisplayFormat.FormatString = "dd.MM.yyyy";
            colGirisTarihi.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colGirisTarihi.FieldName = "GirisTarihi";
            colGirisTarihi.Name = "colGirisTarihi";
            colGirisTarihi.Visible = true;
            colGirisTarihi.VisibleIndex = 6;
            //
            // colGirisKilosu
            //
            colGirisKilosu.Caption = "Giriş Kilosu";
            colGirisKilosu.DisplayFormat.FormatString = "{0:n2} kg";
            colGirisKilosu.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            colGirisKilosu.FieldName = "GirisKilosu";
            colGirisKilosu.Name = "colGirisKilosu";
            colGirisKilosu.Visible = true;
            colGirisKilosu.VisibleIndex = 7;
            //
            // colGrup
            //
            colGrup.Caption = "Grup";
            colGrup.FieldName = "Grup.Ad";
            colGrup.Name = "colGrup";
            colGrup.Visible = true;
            colGrup.VisibleIndex = 8;
            //
            // colAnne
            //
            colAnne.Caption = "Anne Küpe No";
            colAnne.FieldName = "Anne.KupeNo";
            colAnne.Name = "colAnne";
            colAnne.Visible = true;
            colAnne.VisibleIndex = 9;
            //
            // colDurum
            //
            colDurum.Caption = "Durum";
            colDurum.FieldName = "Durum";
            colDurum.Name = "colDurum";
            colDurum.Visible = true;
            colDurum.VisibleIndex = 10;
            //
            // HayvanListeForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1100, 600);
            Controls.Add(gridControl);
            Controls.Add(pnlUst);
            Name = "HayvanListeForm";
            Text = "Hayvanlar";
            ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
            pnlUst.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridControl).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.SimpleButton btnYeni;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
        private DevExpress.XtraGrid.GridControl gridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView;
        private DevExpress.XtraGrid.Columns.GridColumn colKupeNo;
        private DevExpress.XtraGrid.Columns.GridColumn colTur;
        private DevExpress.XtraGrid.Columns.GridColumn colIrk;
        private DevExpress.XtraGrid.Columns.GridColumn colCinsiyet;
        private DevExpress.XtraGrid.Columns.GridColumn colDogumTarihi;
        private DevExpress.XtraGrid.Columns.GridColumn colYasAy;
        private DevExpress.XtraGrid.Columns.GridColumn colGirisTarihi;
        private DevExpress.XtraGrid.Columns.GridColumn colGirisKilosu;
        private DevExpress.XtraGrid.Columns.GridColumn colGrup;
        private DevExpress.XtraGrid.Columns.GridColumn colAnne;
        private DevExpress.XtraGrid.Columns.GridColumn colDurum;
    }
}
