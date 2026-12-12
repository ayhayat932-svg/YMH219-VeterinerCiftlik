namespace VeterinerCiftlik.UI
{
    partial class AsistanForm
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
            lblSaglayici = new DevExpress.XtraEditors.LabelControl();
            btnTemizle = new DevExpress.XtraEditors.SimpleButton();
            memGecmis = new DevExpress.XtraEditors.MemoEdit();
            pnlAlt = new DevExpress.XtraEditors.PanelControl();
            memSoru = new DevExpress.XtraEditors.MemoEdit();
            btnGonder = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
            pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)memGecmis.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlAlt).BeginInit();
            pnlAlt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)memSoru.Properties).BeginInit();
            SuspendLayout();
            //
            // pnlUst
            //
            pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlUst.Controls.Add(lblSaglayici);
            pnlUst.Controls.Add(btnTemizle);
            pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            pnlUst.Location = new System.Drawing.Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            pnlUst.Size = new System.Drawing.Size(1000, 52);
            pnlUst.TabIndex = 0;
            //
            // lblSaglayici
            //
            lblSaglayici.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblSaglayici.Dock = System.Windows.Forms.DockStyle.Fill;
            lblSaglayici.Appearance.Options.UseTextOptions = true;
            lblSaglayici.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            lblSaglayici.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblSaglayici.Location = new System.Drawing.Point(10, 8);
            lblSaglayici.Name = "lblSaglayici";
            lblSaglayici.Size = new System.Drawing.Size(820, 36);
            lblSaglayici.TabIndex = 0;
            lblSaglayici.Text = "Yapay zeka";
            //
            // btnTemizle
            //
            btnTemizle.Dock = System.Windows.Forms.DockStyle.Right;
            btnTemizle.Location = new System.Drawing.Point(830, 8);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new System.Drawing.Size(160, 36);
            btnTemizle.TabIndex = 1;
            btnTemizle.Text = "Geçmişi Temizle";
            btnTemizle.Click += BtnTemizle_Click;
            //
            // memGecmis
            //
            memGecmis.Dock = System.Windows.Forms.DockStyle.Fill;
            memGecmis.Location = new System.Drawing.Point(0, 52);
            memGecmis.Name = "memGecmis";
            memGecmis.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            memGecmis.Properties.Appearance.Options.UseFont = true;
            memGecmis.Properties.ReadOnly = true;
            memGecmis.Properties.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            memGecmis.Size = new System.Drawing.Size(1000, 448);
            memGecmis.TabIndex = 1;
            //
            // pnlAlt
            //
            pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlAlt.Controls.Add(memSoru);
            pnlAlt.Controls.Add(btnGonder);
            pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlAlt.Location = new System.Drawing.Point(0, 500);
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Padding = new System.Windows.Forms.Padding(10);
            pnlAlt.Size = new System.Drawing.Size(1000, 100);
            pnlAlt.TabIndex = 2;
            //
            // memSoru
            //
            memSoru.Dock = System.Windows.Forms.DockStyle.Fill;
            memSoru.Location = new System.Drawing.Point(10, 10);
            memSoru.Name = "memSoru";
            memSoru.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            memSoru.Properties.Appearance.Options.UseFont = true;
            memSoru.Properties.MaxLength = 2000;
            memSoru.Properties.NullValuePrompt = "Sorunuzu yazın (göndermek için Ctrl+Enter)...";
            memSoru.Size = new System.Drawing.Size(860, 80);
            memSoru.TabIndex = 0;
            memSoru.KeyDown += MemSoru_KeyDown;
            //
            // btnGonder
            //
            btnGonder.Dock = System.Windows.Forms.DockStyle.Right;
            btnGonder.Location = new System.Drawing.Point(870, 10);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new System.Drawing.Size(120, 80);
            btnGonder.TabIndex = 1;
            btnGonder.Text = "Gönder";
            btnGonder.Click += BtnGonder_Click;
            //
            // AsistanForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1000, 600);
            Controls.Add(memGecmis);
            Controls.Add(pnlAlt);
            Controls.Add(pnlUst);
            Name = "AsistanForm";
            Text = "Veteriner Asistanı";
            ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
            pnlUst.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)memGecmis.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlAlt).EndInit();
            pnlAlt.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)memSoru.Properties).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.LabelControl lblSaglayici;
        private DevExpress.XtraEditors.SimpleButton btnTemizle;
        private DevExpress.XtraEditors.MemoEdit memGecmis;
        private DevExpress.XtraEditors.PanelControl pnlAlt;
        private DevExpress.XtraEditors.MemoEdit memSoru;
        private DevExpress.XtraEditors.SimpleButton btnGonder;
    }
}
