namespace VeterinerCiftlik.UI
{
    partial class BesiPerformansForm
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
            lblBaslangic = new DevExpress.XtraEditors.LabelControl();
            dtBaslangic = new DevExpress.XtraEditors.DateEdit();
            lblBitis = new DevExpress.XtraEditors.LabelControl();
            dtBitis = new DevExpress.XtraEditors.DateEdit();
            lblGrup = new DevExpress.XtraEditors.LabelControl();
            lkpGrup = new DevExpress.XtraEditors.LookUpEdit();
            btnHesapla = new DevExpress.XtraEditors.SimpleButton();
            btnExcel = new DevExpress.XtraEditors.SimpleButton();
            btnRapor = new DevExpress.XtraEditors.SimpleButton();
            gridControl = new DevExpress.XtraGrid.GridControl();
            gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
            pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtBaslangic.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtBaslangic.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtBitis.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtBitis.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lkpGrup.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridControl).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
            SuspendLayout();
            //
            // pnlUst
            //
            pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlUst.Controls.Add(lblBaslangic);
            pnlUst.Controls.Add(dtBaslangic);
            pnlUst.Controls.Add(lblBitis);
            pnlUst.Controls.Add(dtBitis);
            pnlUst.Controls.Add(lblGrup);
            pnlUst.Controls.Add(lkpGrup);
            pnlUst.Controls.Add(btnHesapla);
            pnlUst.Controls.Add(btnExcel);
            pnlUst.Controls.Add(btnRapor);
            pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            pnlUst.Location = new System.Drawing.Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new System.Drawing.Size(1100, 52);
            pnlUst.TabIndex = 0;
            //
            // lblBaslangic
            //
            lblBaslangic.Location = new System.Drawing.Point(12, 19);
            lblBaslangic.Name = "lblBaslangic";
            lblBaslangic.Size = new System.Drawing.Size(55, 13);
            lblBaslangic.TabIndex = 0;
            lblBaslangic.Text = "Başlangıç:";
            //
            // dtBaslangic
            //
            dtBaslangic.EditValue = null;
            dtBaslangic.Location = new System.Drawing.Point(74, 14);
            dtBaslangic.Name = "dtBaslangic";
            dtBaslangic.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtBaslangic.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtBaslangic.Size = new System.Drawing.Size(120, 24);
            dtBaslangic.TabIndex = 1;
            //
            // lblBitis
            //
            lblBitis.Location = new System.Drawing.Point(210, 19);
            lblBitis.Name = "lblBitis";
            lblBitis.Size = new System.Drawing.Size(30, 13);
            lblBitis.TabIndex = 2;
            lblBitis.Text = "Bitiş:";
            //
            // dtBitis
            //
            dtBitis.EditValue = null;
            dtBitis.Location = new System.Drawing.Point(246, 14);
            dtBitis.Name = "dtBitis";
            dtBitis.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtBitis.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtBitis.Size = new System.Drawing.Size(120, 24);
            dtBitis.TabIndex = 3;
            //
            // lblGrup
            //
            lblGrup.Location = new System.Drawing.Point(382, 19);
            lblGrup.Name = "lblGrup";
            lblGrup.Size = new System.Drawing.Size(30, 13);
            lblGrup.TabIndex = 4;
            lblGrup.Text = "Grup:";
            //
            // lkpGrup
            //
            lkpGrup.Location = new System.Drawing.Point(418, 14);
            lkpGrup.Name = "lkpGrup";
            lkpGrup.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Clear) });
            lkpGrup.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad", "Grup") });
            lkpGrup.Properties.DisplayMember = "Ad";
            lkpGrup.Properties.NullText = "Tüm gruplar";
            lkpGrup.Properties.ValueMember = "Id";
            lkpGrup.Size = new System.Drawing.Size(180, 24);
            lkpGrup.TabIndex = 5;
            lkpGrup.ButtonClick += LkpGrup_ButtonClick;
            //
            // btnHesapla
            //
            btnHesapla.Location = new System.Drawing.Point(616, 10);
            btnHesapla.Name = "btnHesapla";
            btnHesapla.Size = new System.Drawing.Size(100, 32);
            btnHesapla.TabIndex = 6;
            btnHesapla.Text = "Hesapla";
            btnHesapla.Click += BtnHesapla_Click;
            //
            // btnExcel
            //
            btnExcel.Enabled = false;
            btnExcel.Location = new System.Drawing.Point(722, 10);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new System.Drawing.Size(130, 32);
            btnExcel.TabIndex = 7;
            btnExcel.Text = "Excel'e Aktar";
            btnExcel.Click += BtnExcel_Click;
            //
            // btnRapor
            //
            btnRapor.Enabled = false;
            btnRapor.Location = new System.Drawing.Point(858, 10);
            btnRapor.Name = "btnRapor";
            btnRapor.Size = new System.Drawing.Size(110, 32);
            btnRapor.TabIndex = 8;
            btnRapor.Text = "Rapor";
            btnRapor.Click += BtnRapor_Click;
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
            gridView.OptionsView.ColumnAutoWidth = false;
            gridView.OptionsView.ShowFooter = true;
            //
            // BesiPerformansForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1100, 600);
            Controls.Add(gridControl);
            Controls.Add(pnlUst);
            Name = "BesiPerformansForm";
            Text = "Besi Performansı";
            ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dtBaslangic.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtBaslangic.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtBitis.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtBitis.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lkpGrup.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridControl).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.LabelControl lblBaslangic;
        private DevExpress.XtraEditors.DateEdit dtBaslangic;
        private DevExpress.XtraEditors.LabelControl lblBitis;
        private DevExpress.XtraEditors.DateEdit dtBitis;
        private DevExpress.XtraEditors.LabelControl lblGrup;
        private DevExpress.XtraEditors.LookUpEdit lkpGrup;
        private DevExpress.XtraEditors.SimpleButton btnHesapla;
        private DevExpress.XtraEditors.SimpleButton btnExcel;
        private DevExpress.XtraEditors.SimpleButton btnRapor;
        private DevExpress.XtraGrid.GridControl gridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView;
    }
}
