namespace VeterinerCiftlik.UI
{
    partial class AnaForm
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
            ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            btnAnaSayfa = new DevExpress.XtraBars.BarButtonItem();
            btnHayvanlar = new DevExpress.XtraBars.BarButtonItem();
            btnGruplar = new DevExpress.XtraBars.BarButtonItem();
            btnPadoklar = new DevExpress.XtraBars.BarButtonItem();
            btnHayvanTurleri = new DevExpress.XtraBars.BarButtonItem();
            btnTartimlar = new DevExpress.XtraBars.BarButtonItem();
            btnYemlemeler = new DevExpress.XtraBars.BarButtonItem();
            btnLaktasyonlar = new DevExpress.XtraBars.BarButtonItem();
            btnTohumlamalar = new DevExpress.XtraBars.BarButtonItem();
            btnAsiProgrami = new DevExpress.XtraBars.BarButtonItem();
            btnAsiHatirlatmalari = new DevExpress.XtraBars.BarButtonItem();
            btnVeterinerGirisi = new DevExpress.XtraBars.BarButtonItem();
            btnSifreDegistir = new DevExpress.XtraBars.BarButtonItem();
            grpVeteriner = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            btnSutKayitlari = new DevExpress.XtraBars.BarButtonItem();
            btnYemler = new DevExpress.XtraBars.BarButtonItem();
            btnRasyonlar = new DevExpress.XtraBars.BarButtonItem();
            btnSaglikKayitlari = new DevExpress.XtraBars.BarButtonItem();
            btnAsiKayitlari = new DevExpress.XtraBars.BarButtonItem();
            btnAsistan = new DevExpress.XtraBars.BarButtonItem();
            btnUyarilar = new DevExpress.XtraBars.BarButtonItem();
            btnRaporlar = new DevExpress.XtraBars.BarButtonItem();
            btnBesiPerformansi = new DevExpress.XtraBars.BarButtonItem();
            lblDurum = new DevExpress.XtraBars.BarStaticItem();
            lblTarih = new DevExpress.XtraBars.BarStaticItem();
            pageKayitlar = new DevExpress.XtraBars.Ribbon.RibbonPage();
            grpGenel = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grpHayvan = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            pageBesi = new DevExpress.XtraBars.Ribbon.RibbonPage();
            grpBesiTakibi = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grpYemRasyon = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grpAnaliz = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            pageSut = new DevExpress.XtraBars.Ribbon.RibbonPage();
            grpSut = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            pageSaglik = new DevExpress.XtraBars.Ribbon.RibbonPage();
            grpSaglik = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            pageYapayZeka = new DevExpress.XtraBars.Ribbon.RibbonPage();
            grpYapayZeka = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            tabbedMdiManager = new DevExpress.XtraTabbedMdi.XtraTabbedMdiManager(components);
            ((System.ComponentModel.ISupportInitialize)ribbon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tabbedMdiManager).BeginInit();
            SuspendLayout();
            //
            // ribbon
            //
            ribbon.ExpandCollapseItem.Id = 0;
            ribbon.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbon.ExpandCollapseItem, btnHayvanlar, btnGruplar, btnPadoklar, btnHayvanTurleri, btnTartimlar, btnYemlemeler, btnSutKayitlari, btnYemler, btnRasyonlar, btnSaglikKayitlari, btnAsiKayitlari, btnAsistan, btnUyarilar, btnRaporlar, lblDurum, lblTarih, btnBesiPerformansi, btnLaktasyonlar, btnTohumlamalar, btnAsiProgrami, btnAsiHatirlatmalari, btnVeterinerGirisi, btnSifreDegistir, btnAnaSayfa });
            ribbon.Location = new System.Drawing.Point(0, 0);
            ribbon.MaxItemId = 25;
            ribbon.Name = "ribbon";
            ribbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { pageKayitlar, pageBesi, pageSut, pageSaglik, pageYapayZeka });
            ribbon.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
            ribbon.Size = new System.Drawing.Size(1200, 158);
            ribbon.StatusBar = ribbonStatusBar;
            ribbon.ItemClick += Ribbon_ItemClick;
            //
            // btnAnaSayfa
            //
            btnAnaSayfa.Caption = "Ana Sayfa";
            btnAnaSayfa.Id = 24;
            btnAnaSayfa.Name = "btnAnaSayfa";
            btnAnaSayfa.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            //
            // btnHayvanlar
            //
            btnHayvanlar.Caption = "Hayvanlar";
            btnHayvanlar.Id = 1;
            btnHayvanlar.Name = "btnHayvanlar";
            btnHayvanlar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            //
            // btnGruplar
            //
            btnGruplar.Caption = "Gruplar";
            btnGruplar.Id = 2;
            btnGruplar.Name = "btnGruplar";
            btnGruplar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            //
            // btnPadoklar
            //
            btnPadoklar.Caption = "Padoklar";
            btnPadoklar.Id = 3;
            btnPadoklar.Name = "btnPadoklar";
            btnPadoklar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            //
            // btnHayvanTurleri
            //
            btnHayvanTurleri.Caption = "Hayvan Türleri";
            btnHayvanTurleri.Id = 4;
            btnHayvanTurleri.Name = "btnHayvanTurleri";
            btnHayvanTurleri.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            //
            // btnTartimlar
            //
            btnTartimlar.Caption = "Tartımlar";
            btnTartimlar.Id = 5;
            btnTartimlar.Name = "btnTartimlar";
            btnTartimlar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            //
            // btnYemlemeler
            //
            btnYemlemeler.Caption = "Yemleme Kayıtları";
            btnYemlemeler.Id = 6;
            btnYemlemeler.Name = "btnYemlemeler";
            btnYemlemeler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            //
            // btnLaktasyonlar
            //
            btnLaktasyonlar.Caption = "Laktasyonlar";
            btnLaktasyonlar.Id = 18;
            btnLaktasyonlar.Name = "btnLaktasyonlar";
            btnLaktasyonlar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            //
            // btnSutKayitlari
            //
            btnSutKayitlari.Caption = "Süt Kayıtları";
            btnSutKayitlari.Id = 7;
            btnSutKayitlari.Name = "btnSutKayitlari";
            btnSutKayitlari.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            //
            // btnYemler
            //
            btnYemler.Caption = "Yemler";
            btnYemler.Id = 8;
            btnYemler.Name = "btnYemler";
            btnYemler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            //
            // btnRasyonlar
            //
            btnRasyonlar.Caption = "Rasyonlar";
            btnRasyonlar.Id = 9;
            btnRasyonlar.Name = "btnRasyonlar";
            btnRasyonlar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            //
            // btnSaglikKayitlari
            //
            btnSaglikKayitlari.Caption = "Sağlık Kayıtları";
            btnSaglikKayitlari.Id = 10;
            btnSaglikKayitlari.Name = "btnSaglikKayitlari";
            btnSaglikKayitlari.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            //
            // btnTohumlamalar
            // 
            btnTohumlamalar.Caption = "Tohumlamalar";
            btnTohumlamalar.Id = 19;
            btnTohumlamalar.Name = "btnTohumlamalar";
            btnTohumlamalar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            // 
            // btnAsiProgrami
            // 
            btnAsiProgrami.Caption = "Aşı Programı";
            btnAsiProgrami.Id = 20;
            btnAsiProgrami.Name = "btnAsiProgrami";
            btnAsiProgrami.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            // 
            // btnAsiHatirlatmalari
            // 
            btnAsiHatirlatmalari.Caption = "Aşı Hatırlatmaları";
            btnAsiHatirlatmalari.Id = 21;
            btnAsiHatirlatmalari.Name = "btnAsiHatirlatmalari";
            btnAsiHatirlatmalari.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            // 
            // btnVeterinerGirisi
            // 
            btnVeterinerGirisi.Caption = "Veteriner Girişi";
            btnVeterinerGirisi.Id = 22;
            btnVeterinerGirisi.Name = "btnVeterinerGirisi";
            btnVeterinerGirisi.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            // 
            // btnSifreDegistir
            // 
            btnSifreDegistir.Caption = "Şifre Değiştir";
            btnSifreDegistir.Enabled = false;
            btnSifreDegistir.Id = 23;
            btnSifreDegistir.Name = "btnSifreDegistir";
            btnSifreDegistir.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            // 
            // btnAsiKayitlari
            //
            btnAsiKayitlari.Caption = "Aşı Kayıtları";
            btnAsiKayitlari.Id = 11;
            btnAsiKayitlari.Name = "btnAsiKayitlari";
            btnAsiKayitlari.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            //
            // btnAsistan
            //
            btnAsistan.Caption = "Veteriner Asistanı";
            btnAsistan.Id = 12;
            btnAsistan.Name = "btnAsistan";
            btnAsistan.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            //
            // btnUyarilar
            //
            btnUyarilar.Caption = "Uyarılar";
            btnUyarilar.Id = 13;
            btnUyarilar.Name = "btnUyarilar";
            btnUyarilar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            //
            // btnRaporlar
            //
            btnRaporlar.Caption = "AI Raporları";
            btnRaporlar.Id = 14;
            btnRaporlar.Name = "btnRaporlar";
            btnRaporlar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            //
            // btnBesiPerformansi
            //
            btnBesiPerformansi.Caption = "Besi Performansı";
            btnBesiPerformansi.Id = 17;
            btnBesiPerformansi.Name = "btnBesiPerformansi";
            btnBesiPerformansi.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            //
            // lblDurum
            //
            lblDurum.Caption = "Hazır";
            lblDurum.Id = 15;
            lblDurum.Name = "lblDurum";
            //
            // lblTarih
            //
            lblTarih.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            lblTarih.Caption = "Tarih";
            lblTarih.Id = 16;
            lblTarih.Name = "lblTarih";
            //
            // pageKayitlar
            //
            pageKayitlar.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { grpGenel, grpHayvan });
            pageKayitlar.Name = "pageKayitlar";
            pageKayitlar.Text = "Kayıtlar";
            //
            // grpGenel
            //
            grpGenel.ItemLinks.Add(btnAnaSayfa);
            grpGenel.Name = "grpGenel";
            grpGenel.Text = "Genel";
            //
            // grpHayvan
            //
            grpHayvan.ItemLinks.Add(btnHayvanlar);
            grpHayvan.ItemLinks.Add(btnGruplar);
            grpHayvan.ItemLinks.Add(btnPadoklar);
            grpHayvan.ItemLinks.Add(btnHayvanTurleri);
            grpHayvan.Name = "grpHayvan";
            grpHayvan.Text = "Hayvan Yönetimi";
            //
            // pageBesi
            //
            pageBesi.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { grpBesiTakibi, grpYemRasyon, grpAnaliz });
            pageBesi.Name = "pageBesi";
            pageBesi.Text = "Besi";
            //
            // grpBesiTakibi
            //
            grpBesiTakibi.ItemLinks.Add(btnTartimlar);
            grpBesiTakibi.ItemLinks.Add(btnYemlemeler);
            grpBesiTakibi.Name = "grpBesiTakibi";
            grpBesiTakibi.Text = "Besi Takibi";
            //
            // grpYemRasyon
            //
            grpYemRasyon.ItemLinks.Add(btnYemler);
            grpYemRasyon.ItemLinks.Add(btnRasyonlar);
            grpYemRasyon.Name = "grpYemRasyon";
            grpYemRasyon.Text = "Yem ve Rasyon";
            //
            // grpAnaliz
            //
            grpAnaliz.ItemLinks.Add(btnBesiPerformansi);
            grpAnaliz.Name = "grpAnaliz";
            grpAnaliz.Text = "Analiz";
            //
            // pageSut
            //
            pageSut.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { grpSut });
            pageSut.Name = "pageSut";
            pageSut.Text = "Süt";
            //
            // grpSut
            //
            grpSut.ItemLinks.Add(btnLaktasyonlar);
            grpSut.ItemLinks.Add(btnSutKayitlari);
            grpSut.Name = "grpSut";
            grpSut.Text = "Süt Takibi";
            //
            // pageSaglik
            //
            pageSaglik.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { grpSaglik, grpVeteriner });
            pageSaglik.Name = "pageSaglik";
            pageSaglik.Text = "Sağlık";
            //
            // grpSaglik
            //
            grpSaglik.ItemLinks.Add(btnSaglikKayitlari);
            grpSaglik.ItemLinks.Add(btnAsiKayitlari);
            grpSaglik.ItemLinks.Add(btnAsiProgrami);
            grpSaglik.ItemLinks.Add(btnAsiHatirlatmalari);
            grpSaglik.ItemLinks.Add(btnTohumlamalar);
            grpSaglik.Name = "grpSaglik";
            grpSaglik.Text = "Sağlık Takibi";
            // 
            // grpVeteriner
            // 
            grpVeteriner.ItemLinks.Add(btnVeterinerGirisi);
            grpVeteriner.ItemLinks.Add(btnSifreDegistir);
            grpVeteriner.Name = "grpVeteriner";
            grpVeteriner.Text = "Veteriner Hekim";
            //
            // pageYapayZeka
            //
            pageYapayZeka.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { grpYapayZeka });
            pageYapayZeka.Name = "pageYapayZeka";
            pageYapayZeka.Text = "Yapay Zeka";
            //
            // grpYapayZeka
            //
            grpYapayZeka.ItemLinks.Add(btnAsistan);
            grpYapayZeka.ItemLinks.Add(btnUyarilar);
            grpYapayZeka.ItemLinks.Add(btnRaporlar);
            grpYapayZeka.Name = "grpYapayZeka";
            grpYapayZeka.Text = "Yapay Zeka";
            //
            // ribbonStatusBar
            //
            ribbonStatusBar.ItemLinks.Add(lblDurum);
            ribbonStatusBar.ItemLinks.Add(lblTarih);
            ribbonStatusBar.Location = new System.Drawing.Point(0, 676);
            ribbonStatusBar.Name = "ribbonStatusBar";
            ribbonStatusBar.Ribbon = ribbon;
            ribbonStatusBar.Size = new System.Drawing.Size(1200, 24);
            //
            // tabbedMdiManager
            //
            tabbedMdiManager.MdiParent = this;
            //
            // AnaForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1200, 700);
            Controls.Add(ribbonStatusBar);
            Controls.Add(ribbon);
            IsMdiContainer = true;
            Name = "AnaForm";
            Ribbon = ribbon;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            StatusBar = ribbonStatusBar;
            Text = "Veteriner Çiftlik Yönetim Sistemi";
            WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)ribbon).EndInit();
            ((System.ComponentModel.ISupportInitialize)tabbedMdiManager).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
        private DevExpress.XtraTabbedMdi.XtraTabbedMdiManager tabbedMdiManager;

        private DevExpress.XtraBars.Ribbon.RibbonPage pageKayitlar;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpHayvan;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpGenel;
        private DevExpress.XtraBars.BarButtonItem btnAnaSayfa;
        private DevExpress.XtraBars.BarButtonItem btnHayvanlar;
        private DevExpress.XtraBars.BarButtonItem btnGruplar;
        private DevExpress.XtraBars.BarButtonItem btnPadoklar;
        private DevExpress.XtraBars.BarButtonItem btnHayvanTurleri;

        private DevExpress.XtraBars.Ribbon.RibbonPage pageBesi;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpBesiTakibi;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpYemRasyon;
        private DevExpress.XtraBars.BarButtonItem btnTartimlar;
        private DevExpress.XtraBars.BarButtonItem btnYemlemeler;

        private DevExpress.XtraBars.Ribbon.RibbonPage pageSut;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpSut;
        private DevExpress.XtraBars.BarButtonItem btnLaktasyonlar;
        private DevExpress.XtraBars.BarButtonItem btnTohumlamalar;
        private DevExpress.XtraBars.BarButtonItem btnAsiProgrami;
        private DevExpress.XtraBars.BarButtonItem btnAsiHatirlatmalari;
        private DevExpress.XtraBars.BarButtonItem btnVeterinerGirisi;
        private DevExpress.XtraBars.BarButtonItem btnSifreDegistir;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpVeteriner;
        private DevExpress.XtraBars.BarButtonItem btnSutKayitlari;
        private DevExpress.XtraBars.BarButtonItem btnYemler;
        private DevExpress.XtraBars.BarButtonItem btnRasyonlar;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpAnaliz;
        private DevExpress.XtraBars.BarButtonItem btnBesiPerformansi;

        private DevExpress.XtraBars.Ribbon.RibbonPage pageSaglik;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpSaglik;
        private DevExpress.XtraBars.BarButtonItem btnSaglikKayitlari;
        private DevExpress.XtraBars.BarButtonItem btnAsiKayitlari;

        private DevExpress.XtraBars.Ribbon.RibbonPage pageYapayZeka;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpYapayZeka;
        private DevExpress.XtraBars.BarButtonItem btnAsistan;
        private DevExpress.XtraBars.BarButtonItem btnUyarilar;
        private DevExpress.XtraBars.BarButtonItem btnRaporlar;

        private DevExpress.XtraBars.BarStaticItem lblDurum;
        private DevExpress.XtraBars.BarStaticItem lblTarih;
    }
}
