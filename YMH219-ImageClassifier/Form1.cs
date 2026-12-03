using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Vision;

namespace YMH219_ImageClassifier
{
    public partial class Form1 : Form
    {
        private readonly MLContext mlContext;
        private ITransformer? egitilmisModel;
        private DataViewSchema? modelSemasi;
        private readonly string modelYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "meyve_model.zip");
        private string sonSecilenDosya = string.Empty;

        public Form1()
        {
            InitializeComponent();
            mlContext = new MLContext(seed: 1);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (File.Exists(modelYolu))
            {
                ModeliYukle();
            }
            else
            {
                lblDurum.Text = "Model Durumu: Henüz eğitilmedi. '1. Modeli Eğit' butonuna basın.";
                lblDurum.ForeColor = Color.DarkRed;
            }
        }

        private void ModeliYukle()
        {
            try
            {
                egitilmisModel = mlContext.Model.Load(modelYolu, out modelSemasi);
                lblDurum.Text = "Model Durumu: Hazır (meyve_model.zip yüklendi)";
                lblDurum.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Model dosyası yüklenirken hata oluştu:\n{ex.Message}",
                    "Model Yükleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblDurum.Text = "Model Durumu: Hatalı / Bozuk model dosyası";
                lblDurum.ForeColor = Color.DarkRed;
            }
        }

        private async void btnModelEgit_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "İçinde kategori klasörleri (Elma, Muz, Portakal) bulunan VeriSeti klasörünü seçin";
                string masaustuVeriSeti = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "VeriSeti");
                if (Directory.Exists(masaustuVeriSeti))
                {
                    fbd.SelectedPath = masaustuVeriSeti;
                }

                if (fbd.ShowDialog() != DialogResult.OK)
                    return;

                string veriSetiKlasoru = fbd.SelectedPath;

                btnModelEgit.Enabled = false;
                btnGorselSec.Enabled = false;
                lblDurum.Text = "Model Durumu: Eğitim devam ediyor, lütfen bekleyin (15-40 sn)...";
                lblDurum.ForeColor = Color.DarkBlue;

                try
                {
                    await Task.Run(() => ModelEgitiminiCalistir(veriSetiKlasoru));
                    ModeliYukle();
                    MessageBox.Show("Model başarıyla eğitildi ve kaydedildi! Artık görüntü seçip tahmin yapabilirsiniz.",
                        "Eğitim Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    lblDurum.Text = "Model Durumu: Eğitim başarısız oldu.";
                    lblDurum.ForeColor = Color.DarkRed;
                    MessageBox.Show($"Eğitim sırasında hata oluştu:\n{ex.Message}",
                        "Eğitim Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    btnModelEgit.Enabled = true;
                    btnGorselSec.Enabled = true;
                }
            }
        }

        private void ModelEgitiminiCalistir(string veriSetiKlasoru)
        {
            string[] gecerliUzantilar = { ".jpg", ".jpeg", ".png" };
            var gorselListesi = new List<ImageData>();

            foreach (var klasor in Directory.GetDirectories(veriSetiKlasoru))
            {
                string etiket = Path.GetFileName(klasor);
                var dosyalar = Directory.GetFiles(klasor)
                    .Where(f => gecerliUzantilar.Contains(Path.GetExtension(f).ToLower()));

                foreach (var dosya in dosyalar)
                {
                    gorselListesi.Add(new ImageData
                    {
                        ImagePath = dosya,
                        Label = etiket
                    });
                }
            }

            if (gorselListesi.Count < 4)
            {
                throw new InvalidOperationException("Seçilen klasörde yeterli sayıda (.jpg/.png) etiketli görüntü bulunamadı.");
            }

            IDataView veri = mlContext.Data.LoadFromEnumerable(gorselListesi);
            veri = mlContext.Data.ShuffleRows(veri);

            var onIslemePipeline = mlContext.Transforms.Conversion.MapValueToKey(
                    inputColumnName: "Label",
                    outputColumnName: "LabelAsKey")
                .Append(mlContext.Transforms.LoadRawImageBytes(
                    outputColumnName: "Image",
                    imageFolder: veriSetiKlasoru,
                    inputColumnName: nameof(ImageData.ImagePath)));

            IDataView islenmisVeri = onIslemePipeline.Fit(veri).Transform(veri);

            var egitimSecenekleri = new ImageClassificationTrainer.Options()
            {
                FeatureColumnName = "Image",
                LabelColumnName = "LabelAsKey",
                Arch = ImageClassificationTrainer.Architecture.ResnetV250,
                Epoch = 20,
                BatchSize = 10,
                LearningRate = 0.01f,
                ReuseTrainSetBottleneckCachedValues = true
            };

            var egitimPipeline = mlContext.MulticlassClassification.Trainers.ImageClassification(egitimSecenekleri)
                .Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

            ITransformer model = egitimPipeline.Fit(islenmisVeri);
            mlContext.Model.Save(model, islenmisVeri.Schema, modelYolu);
        }

        private void btnGorselSec_Click(object sender, EventArgs e)
        {
            if (egitilmisModel == null)
            {
                MessageBox.Show("Önce '1. Modeli Eğit' butonuna basarak modeli eğitmelisiniz!",
                    "Model Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Görüntü Dosyaları (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                ofd.Title = "Sınıflandırılacak Meyve Görüntüsünü Seçin";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        sonSecilenDosya = ofd.FileName;

                        // PictureBox dosya kilitlemesini önlemek için bellekten yükle
                        byte[] gorselBaytlari = File.ReadAllBytes(sonSecilenDosya);
                        using (MemoryStream ms = new MemoryStream(gorselBaytlari))
                        {
                            pbGoruntu.Image = Image.FromStream(ms);
                        }

                        var girdi = new InMemoryImageData
                        {
                            Image = gorselBaytlari,
                            ImageFileName = Path.GetFileName(sonSecilenDosya)
                        };

                        var tahminMotoru = mlContext.Model.CreatePredictionEngine<InMemoryImageData, ImagePrediction>(egitilmisModel);
                        ImagePrediction sonuc = tahminMotoru.Predict(girdi);

                        float enYuksekSkor = sonuc.Score.Max() * 100f;
                        lblTahminSonuc.Text = $"{sonuc.PredictedLabel.ToUpper()}\n(Güven Oranı: %{enYuksekSkor:F2})";

                        // Tüm sınıfların güven skorlarını etiketleriyle eşleştirip listele
                        lstSkorlar.Items.Clear();
                        VBuffer<ReadOnlyMemory<char>> etiketBuffer = default;
                        tahminMotoru.OutputSchema["Score"].Annotations.GetValue("SlotNames", ref etiketBuffer);
                        var etiketler = etiketBuffer.DenseValues().Select(x => x.ToString()).ToArray();

                        var skorListesi = new List<(string Etiket, float Yuzde)>();
                        for (int i = 0; i < sonuc.Score.Length; i++)
                        {
                            string sinifAdi = i < etiketler.Length ? etiketler[i] : $"Sınıf {i + 1}";
                            skorListesi.Add((sinifAdi, sonuc.Score[i] * 100f));
                        }

                        foreach (var item in skorListesi.OrderByDescending(x => x.Yuzde))
                        {
                            lstSkorlar.Items.Add($"{item.Etiket}:  %{item.Yuzde:F2}");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Görüntü işlenirken hata oluştu:\n{ex.Message}",
                            "Tahmin Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnSonucKaydet_Click(object sender, EventArgs e)
        {
            if (lstSkorlar.Items.Count == 0)
            {
                MessageBox.Show("Kaydedilecek bir tahmin sonucu bulunmuyor. Önce bir görüntü seçin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Metin Dosyası (*.txt)|*.txt";
                sfd.Title = "Tahmin Sonucunu Kaydet";
                sfd.FileName = $"Tahmin_{Path.GetFileNameWithoutExtension(sonSecilenDosya)}";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (StreamWriter sw = new StreamWriter(sfd.FileName))
                        {
                            sw.WriteLine("YMH 219 - ML.NET Görüntü Sınıflandırma Raporu");
                            sw.WriteLine($"Tarih: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                            sw.WriteLine($"Dosya: {Path.GetFileName(sonSecilenDosya)}");
                            sw.WriteLine(new string('-', 45));
                            sw.WriteLine($"Ana Tahmin: {lblTahminSonuc.Text.Replace("\n", " ")}");
                            sw.WriteLine("\nTüm Sınıfların Güven Skorları:");
                            foreach (var item in lstSkorlar.Items)
                            {
                                sw.WriteLine($"- {item}");
                            }
                        }

                        MessageBox.Show("Tahmin raporu başarıyla kaydedildi!", "Başarılı",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Dosya kaydedilirken hata oluştu:\n{ex.Message}",
                            "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}