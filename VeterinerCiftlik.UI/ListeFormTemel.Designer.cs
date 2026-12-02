namespace VeterinerCiftlik.UI
{
    partial class ListeFormTemel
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
            gridView.GridControl = gridControl;
            gridView.GroupPanelText = "Gruplamak için bir sütun başlığını buraya sürükleyin";
            gridView.Name = "gridView";
            gridView.OptionsBehavior.AutoExpandAllGroups = true;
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
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            // ListeFormTemel
            //
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1100, 600);
            Controls.Add(gridControl);
            Controls.Add(pnlUst);
            Name = "ListeFormTemel";
            Text = "Liste";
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
    }
}
