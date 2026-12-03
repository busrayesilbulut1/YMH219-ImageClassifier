namespace YMH219_ImageClassifier
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pbGoruntu = new System.Windows.Forms.PictureBox();
            this.btnModelEgit = new System.Windows.Forms.Button();
            this.btnGorselSec = new System.Windows.Forms.Button();
            this.btnSonucKaydet = new System.Windows.Forms.Button();
            this.lblDurum = new System.Windows.Forms.Label();
            this.lblTahminBaslik = new System.Windows.Forms.Label();
            this.lblTahminSonuc = new System.Windows.Forms.Label();
            this.lblSkorlarBaslik = new System.Windows.Forms.Label();
            this.lstSkorlar = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbGoruntu)).BeginInit();
            this.SuspendLayout();

            // pbGoruntu
            this.pbGoruntu.BackColor = System.Drawing.Color.FromArgb(240, 242, 245);
            this.pbGoruntu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbGoruntu.Location = new System.Drawing.Point(25, 25);
            this.pbGoruntu.Name = "pbGoruntu";
            this.pbGoruntu.Size = new System.Drawing.Size(420, 380);
            this.pbGoruntu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbGoruntu.TabIndex = 0;
            this.pbGoruntu.TabStop = false;

            // btnModelEgit
            this.btnModelEgit.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnModelEgit.ForeColor = System.Drawing.Color.White;
            this.btnModelEgit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnModelEgit.Location = new System.Drawing.Point(25, 425);
            this.btnModelEgit.Name = "btnModelEgit";
            this.btnModelEgit.Size = new System.Drawing.Size(200, 42);
            this.btnModelEgit.Text = "1. Modeli Eğit (VeriSeti)";
            this.btnModelEgit.UseVisualStyleBackColor = false;
            this.btnModelEgit.Click += new System.EventHandler(this.btnModelEgit_Click);

            // btnGorselSec
            this.btnGorselSec.BackColor = System.Drawing.Color.FromArgb(21, 101, 192);
            this.btnGorselSec.ForeColor = System.Drawing.Color.White;
            this.btnGorselSec.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGorselSec.Location = new System.Drawing.Point(245, 425);
            this.btnGorselSec.Name = "btnGorselSec";
            this.btnGorselSec.Size = new System.Drawing.Size(200, 42);
            this.btnGorselSec.Text = "2. Görüntü Seç ve Tahmin Et";
            this.btnGorselSec.UseVisualStyleBackColor = false;
            this.btnGorselSec.Click += new System.EventHandler(this.btnGorselSec_Click);

            // lblDurum
            this.lblDurum.AutoSize = true;
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblDurum.ForeColor = System.Drawing.Color.DimGray;
            this.lblDurum.Location = new System.Drawing.Point(25, 480);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(220, 15);
            this.lblDurum.Text = "Model Durumu: Kontrol ediliyor...";

            // lblTahminBaslik
            this.lblTahminBaslik.AutoSize = true;
            this.lblTahminBaslik.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTahminBaslik.Location = new System.Drawing.Point(475, 25);
            this.lblTahminBaslik.Name = "lblTahminBaslik";
            this.lblTahminBaslik.Size = new System.Drawing.Size(145, 19);
            this.lblTahminBaslik.Text = "Tahmin Edilen Sınıf:";

            // lblTahminSonuc
            this.lblTahminSonuc.BackColor = System.Drawing.Color.FromArgb(232, 245, 233);
            this.lblTahminSonuc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTahminSonuc.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTahminSonuc.ForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
            this.lblTahminSonuc.Location = new System.Drawing.Point(475, 52);
            this.lblTahminSonuc.Name = "lblTahminSonuc";
            this.lblTahminSonuc.Size = new System.Drawing.Size(380, 65);
            this.lblTahminSonuc.Text = "Henüz tahmin yapılmadı";
            this.lblTahminSonuc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblSkorlarBaslik
            this.lblSkorlarBaslik.AutoSize = true;
            this.lblSkorlarBaslik.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblSkorlarBaslik.Location = new System.Drawing.Point(475, 140);
            this.lblSkorlarBaslik.Name = "lblSkorlarBaslik";
            this.lblSkorlarBaslik.Size = new System.Drawing.Size(215, 19);
            this.lblSkorlarBaslik.Text = "Tüm Sınıfların Güven Skorları:";

            // lstSkorlar
            this.lstSkorlar.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lstSkorlar.FormattingEnabled = true;
            this.lstSkorlar.ItemHeight = 20;
            this.lstSkorlar.Location = new System.Drawing.Point(475, 168);
            this.lstSkorlar.Name = "lstSkorlar";
            this.lstSkorlar.Size = new System.Drawing.Size(380, 237);

            // btnSonucKaydet
            this.btnSonucKaydet.BackColor = System.Drawing.Color.FromArgb(94, 53, 177);
            this.btnSonucKaydet.ForeColor = System.Drawing.Color.White;
            this.btnSonucKaydet.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSonucKaydet.Location = new System.Drawing.Point(475, 425);
            this.btnSonucKaydet.Name = "btnSonucKaydet";
            this.btnSonucKaydet.Size = new System.Drawing.Size(380, 42);
            this.btnSonucKaydet.Text = "Tahmin Sonucunu Dosyaya Kaydet (.txt)";
            this.btnSonucKaydet.UseVisualStyleBackColor = false;
            this.btnSonucKaydet.Click += new System.EventHandler(this.btnSonucKaydet_Click);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(885, 515);
            this.Controls.Add(this.btnSonucKaydet);
            this.Controls.Add(this.lstSkorlar);
            this.Controls.Add(this.lblSkorlarBaslik);
            this.Controls.Add(this.lblTahminSonuc);
            this.Controls.Add(this.lblTahminBaslik);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.btnGorselSec);
            this.Controls.Add(this.btnModelEgit);
            this.Controls.Add(this.pbGoruntu);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH 219 - ML.NET Görüntü Sınıflandırma (Meyve Tanıma)";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbGoruntu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.PictureBox pbGoruntu;
        private System.Windows.Forms.Button btnModelEgit;
        private System.Windows.Forms.Button btnGorselSec;
        private System.Windows.Forms.Button btnSonucKaydet;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Label lblTahminBaslik;
        private System.Windows.Forms.Label lblTahminSonuc;
        private System.Windows.Forms.Label lblSkorlarBaslik;
        private System.Windows.Forms.ListBox lstSkorlar;
    }
}