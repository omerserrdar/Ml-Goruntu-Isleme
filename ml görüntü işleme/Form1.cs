using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Linq;
using MLModel1 = Ml_görüntü_işleme.MLModel1;

namespace ml_görüntü_işleme
{
    public partial class Form1 : Form
    {
        string secilenResimYolu = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                secilenResimYolu = ofd.FileName;
                pbxInput.Image = Image.FromFile(secilenResimYolu);
                lblResult.Text = "Resim yüklendi. Analiz bekleniyor...";
            }

        }

        private void btnAnalyze_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(secilenResimYolu))
            {
                MessageBox.Show("Lütfen önce bir resim seçin!");
                return;
            }

            try
            {
                // 1. Modelin beklediği veriyi hazırla
                // Model Builder genellikle resimleri byte dizisi (byte[]) olarak ister.
                var inputData = new MLModel1.ModelInput()
                {
                    ImageSource = File.ReadAllBytes(secilenResimYolu)
                };

                // 2. Tahmin Yap (Predict)
                var result = MLModel1.Predict(inputData);

                // 3. Güven Oranını Hesapla (En yüksek skoru bul ve 100 ile çarp)
                // Eğer result.Score hata verirse sadece result.PredictedLabel yazdırırız.
                float guven = result.Score.Max() * 100;

                // 4. Sonucu Yazdır
                lblResult.Text = $"Tahmin: {result.PredictedLabel}\nGüven: %{guven:0.00}";

                // Opsiyonel: Renkli uyarı
                if (guven > 80) lblResult.ForeColor = Color.Green;
                else lblResult.ForeColor = Color.Red;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }

        }
    }
}
