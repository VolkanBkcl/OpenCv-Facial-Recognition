// Gerekli kütüphaneleri ekliyoruz
using System;
using System.Drawing; // Bitmap için gerekli
using System.Windows.Forms;
using OpenCvSharp; // Ana OpenCV kütüphanesi
using OpenCvSharp.Extensions; // BitmapConverter için gerekli

namespace OpenCvNesneTanimlama
{
    public partial class Form1 : Form
    {
        // Yüz tanıma modelimizi (sınıflandırıcı) tutacak değişken
        private CascadeClassifier _faceCascade;

        // Form1'in kurucu metodu. Program ilk açıldığında çalışır.
        public Form1()
        {
            InitializeComponent(); // Formdaki buton, picturebox vb. kontrolleri hazırlar

            // Yüz tanıma modelini dosyadan yüklüyoruz.
            // Bu kod, formun Load (Yüklenme) olayına da yazılabilirdi.
            try
            {
                // Model dosyasının adını tam olarak yazıyoruz.
                // "Copy if newer" dediğimiz için dosya .exe'nin yanında olacaktır.
                _faceCascade = new CascadeClassifier("haarcascade_frontalface_default.xml");
            }
            catch (Exception ex)
            {
                // XML dosyası bulunamazsa veya bozuksa program çökmesin, uyarı versin.
                MessageBox.Show($"Kritik Hata: Model dosyası (haarcascade_frontalface_default.xml) yüklenemedi.\n\n" +
                                $"Hata Detayı: {ex.Message}\n\n" +
                                "Lütfen Bölüm 3, Adım 5'i kontrol edin (Copy to Output Directory).",
                                "Model Yükleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Uygulamayı güvenli bir şekilde kapat
                Environment.Exit(1);
            }
        }

        // "Resim Seç ve Yüzleri Bul" butonuna tıklandığında çalışacak kod
        private void btnResimSec_Click(object sender, EventArgs e)
        {
            // Kullanıcıya dosya seçme penceresini gösteriyoruz
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Kullanıcının seçtiği resmin tam dosya yolunu al
                string dosyaYolu = openFileDialog1.FileName;

                try
                {
                    // 'using' blokları, kod bittiğinde OpenCV nesnelerinin
                    // bellekte yer kaplamaması için otomatik olarak temizlenmesini sağlar.

                    // Adım 1: Resmi dosyadan yükle ve OpenCV Mat nesnesine çevir
                    using (Mat resim = new Mat(dosyaYolu, ImreadModes.Color))
                    {
                        // Adım 2: Yüz algılamayı hızlandırmak için resmin gri tonlamalı bir kopyasını oluştur
                        using (Mat grayResim = new Mat())
                        {
                            Cv2.CvtColor(resim, grayResim, ColorConversionCodes.BGR2GRAY);
                            Cv2.EqualizeHist(grayResim, grayResim); // Kontrastı artırarak algılamayı iyileştir

                            // Adım 3: Gri resim üzerinde yüzleri ara
                            // DetectMultiScale: Resimde farklı boyutlardaki yüzleri arar
                            Rect[] yuzler = _faceCascade.DetectMultiScale(
                                image: grayResim,
                                scaleFactor: 1.1,     // Algılama ölçeği
                                minNeighbors: 5,      // Bir yüzü "yüz" olarak kabul etmek için kaç komşu dikdörtgen gerektiği
                                flags: HaarDetectionTypes.ScaleImage,
                                minSize: new OpenCvSharp.Size(30, 30) // Minimum yüz boyutu (30x30 piksel)
                            );

                            // Adım 4: Bulunan her yüz için ORİJİNAL (renkli) resmin üzerine bir dikdörtgen çiz
                            foreach (Rect yuz in yuzler)
                            {
                                // (Çizilecek resim, Dikdörtgen, Renk [BGR formatı], Kalınlık)
                                Cv2.Rectangle(resim, yuz, new Scalar(0, 255, 0), 2); // Yeşil renkli kare
                            }
                        }

                        // Adım 5: İşlenmiş OpenCV Mat nesnesini, PictureBox'ın anlayacağı Bitmap nesnesine çevir
                        Bitmap islenmisBitmap = BitmapConverter.ToBitmap(resim);

                        // Adım 6: PictureBox'ta göster
                        // Önceki resmi bellekten temizle (hafıza sızıntısını önler)
                        pbResim.Image?.Dispose();
                        pbResim.Image = islenmisBitmap;

                        // Kullanıcıya bilgi ver
                        // MessageBox.Show($"İşlem tamamlandı. Resimde {yuzler.Length} adet yüz bulundu.",
                        //                "Sonuç", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Resim işlenirken bir hata oluştu: {ex.Message}",
                                    "İşlem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
