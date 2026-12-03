# YMH219 - ML.NET ile Görüntü Sınıflandırma (Meyve Tanıma)

Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C#, .NET 10, Windows Forms ve ML.NET kullanılarak geliştirilmiş görüntü sınıflandırma uygulamasıdır. Uygulama, etiketli meyve veri seti üzerinden transfer öğrenme (ResNetV250) ile model eğitir ve kullanıcının seçtiği görüntülerin hangi kategoriye (Elma, Muz, Portakal) ait olduğunu güven skorlarıyla birlikte tahmin eder.

- **Öğrenci Adı Soyadı:** Büşra Yeşilbulut
- **Öğrenci Numarası:** 240541094

## Kullanılan Teknolojiler ve NuGet Paketleri

- C# / .NET 10, Windows Forms
- `Microsoft.ML` (Makine öğrenmesi altyapısı ve model yönetimi)
- `Microsoft.ML.Vision` (`ImageClassificationTrainer` - ResNetV250 derin öğrenme mimarisi)
- `Microsoft.ML.ImageAnalytics` (Görüntü verilerinin bayt dizisi olarak yüklenmesi ve ön işlenmesi)
- `SciSharp.TensorFlow.Redist` (TensorFlow yerel çalışma zamanı kütüphanesi)
- `System.IO` (Dosya işlemleri ve `.txt` tahmin raporu dışa aktarma)

## Veri Seti ve Eğitim Ortamı

- **Kategoriler (3 Sınıf):** `Elma`, `Muz`, `Portakal`
- **Eğitim Ortamı:** Yerel İşlemci — Local CPU (ResNetV250 mimarisi, 20 Epoch, Batch Size: 10, Learning Rate: 0.01)
- **Model Çıktısı:** Eğitilen model `meyve_model.zip` olarak uygulama dizinine kaydedilir ve sonraki açılışlarda otomatik yüklenir.

## Proje Yapısı

| Dosya | Açıklama |
|---|---|
| `ImageData.cs` | Giriş görüntü verisi (`ImageData`, `InMemoryImageData`) ve tahmin çıktısı (`ImagePrediction`) sınıfları. |
| `Form1.cs` | Model eğitimi, eğitilmiş modelin yüklenmesi, görüntü seçimi, tahmin motoru ve rapor kaydetme işlemleri. |
| `Form1.Designer.cs` | PictureBox, butonlar, tahmin etiketi ve güven skorları listesini içeren arayüz tasarımı. |

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows işletim sistemi ve .NET 10 SDK (Visual Studio 2026, ".NET masaüstü geliştirme" iş yükü).

1. Depoyu klonlayın:
   ```bash
   git clone [https://github.com/busrayesilbulut1/YMH219-ImageClassifier.git](https://github.com/busrayesilbulut1/YMH219-ImageClassifier.git)
