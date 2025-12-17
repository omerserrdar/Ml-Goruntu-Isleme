# 🧠 AI Powered Image Classifier (Yapay Zeka Destekli Görüntü Sınıflandırma)

![Language](https://img.shields.io/badge/Language-C%23-blue)
![Framework](https://img.shields.io/badge/Framework-.NET%20%7C%20ML.NET-purple)
![AI Model](https://img.shields.io/badge/Model-Deep%20Learning-orange)
![Status](https://img.shields.io/badge/Status-Offline%20AI-green)

Bu proje, Microsoft'un **ML.NET** teknolojisi kullanılarak geliştirilmiş, çevrimdışı (offline) çalışan bir **Görüntü Sınıflandırma (Image Classification)** uygulamasıdır.

Uygulama, önceden eğitilmiş bir makine öğrenmesi modelini kullanarak, kullanıcının yüklediği fotoğrafları analiz eder ve fotoğraftaki nesnenin ne olduğunu **Güven Skoru (Confidence Score)** ile birlikte tahmin eder. Python veya bulut API'lerine ihtiyaç duymadan, tamamen C# ve .NET ekosistemi içinde yerel olarak çalışır.

---

## 🚀 Özellikler

* **🖼️ Görüntü Analizi:** `.jpg`, `.png`, `.bmp` formatındaki görselleri işleyebilir.
* **🧠 Yerel Yapay Zeka:** İnternet bağlantısına ihtiyaç duymadan, bilgisayarın işlemci gücünü kullanarak tahmin yapar.
* **📊 Güven Skoru:** Yapay zekanın tahmininden ne kadar emin olduğunu yüzdesel olarak gösterir (Örn: %98.5 Kedi).
* **⚡ Model Entegrasyonu:** Visual Studio Model Builder ile eğitilen `.mlnet` modeli projeye entegre edilmiştir.
* **🛠️ x64 Mimarisi:** TensorFlow/Onnx tabanlı kütüphanelerle uyumlu çalışabilmesi için 64-bit mimaride optimize edilmiştir.

---

## 🛠️ Nasıl Çalışır? (Teknik Mantık)

Proje, **Transfer Learning (Transfer Öğrenme)** yöntemini temel alır.

1.  **Veri Hazırlığı:** Kullanıcı bir resim seçer.
2.  **Preprocessing (Ön İşleme):** Resim, modelin anlayabileceği matematiksel formata (Byte dizisi veya Bitmap) dönüştürülür ve yeniden boyutlandırılır.
3.  **Tahmin Motoru (Prediction Engine):** `MLModel1.consumption.cs` sınıfı, eğitilmiş modeli (`.mlnet` dosyası) hafızaya yükler.
4.  **Sınıflandırma:** Girdi verisi modelden geçirilir ve en yüksek olasılığa sahip etiket (Label) ve skor (Score) döndürülür.
5.  **Sonuç:** Tahmin edilen nesne ve güven oranı kullanıcı arayüzüne (UI) yansıtılır.

---

## 💻 Örnek Kod Parçası

Modelin yüklenmesi ve tahmin yapılması aşaması:

```csharp
// 1. Girdi verisini hazırla (Resmi byte dizisine çevir)
var inputData = new MLModel1.ModelInput()
{
    ImageSource = File.ReadAllBytes(secilenResimYolu)
};

// 2. Tahmin Motorunu Çalıştır
var result = MLModel1.Predict(inputData);

// 3. Güven Oranını Hesapla
float guvenSkoru = result.Score.Max() * 100;

// 4. Sonucu Yazdır
lblResult.Text = $"Tahmin: {result.PredictedLabel} (%{guvenSkoru:0.00})";
