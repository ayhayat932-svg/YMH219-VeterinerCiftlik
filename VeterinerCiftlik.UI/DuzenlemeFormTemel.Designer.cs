namespace VeterinerCiftlik.UI
{
    partial class DuzenlemeFormTemel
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
            components = new System.ComponentModel.Container();
            pnlAlt = new DevExpress.XtraEditors.PanelControl();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnIptal = new DevExpress.XtraEditors.SimpleButton();
            hataGosterici = new DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)pnlAlt).BeginInit();
            pnlAlt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)hataGosterici).BeginInit();
            SuspendLayout();
            //
            // pnlAlt
            //
            pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlAlt.Controls.Add(btnKaydet);
            pnlAlt.Controls.Add(btnIptal);
            pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlAlt.Location = new System.Drawing.Point(0, 148);
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Size = new System.Drawing.Size(460, 52);
            pnlAlt.TabIndex = 1;
            //
            // btnKaydet
            //
            btnKaydet.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnKaydet.Location = new System.Drawing.Point(234, 8);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new System.Drawing.Size(104, 32);
            btnKaydet.TabIndex = 0;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += BtnKaydet_Click;
            //
            // btnIptal
            //
            btnIptal.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnIptal.Location = new System.Drawing.Point(344, 8);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new System.Drawing.Size(104, 32);
            btnIptal.TabIndex = 1;
            btnIptal.Text = "İptal";
            //
            // hataGosterici
            //
            hataGosterici.ContainerControl = this;
            //
            // DuzenlemeFormTemel
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            CancelButton = btnIptal;
            ClientSize = new System.Drawing.Size(460, 200);
            Controls.Add(pnlAlt);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DuzenlemeFormTemel";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Kayıt";
            ((System.ComponentModel.ISupportInitialize)pnlAlt).EndInit();
            pnlAlt.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)hataGosterici).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlAlt;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
        private DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider hataGosterici;
    }
}
