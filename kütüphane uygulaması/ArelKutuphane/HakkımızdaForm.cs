using System;
using System.Drawing;
using System.Windows.Forms;

namespace ArelKutuphane
{
    public partial class HakkımızdaForm : Form
    {
        public HakkımızdaForm()
        {
            InitializeComponent();
            this.Text = "Hakkımızda";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            // Başlık
            Label lblTitle = new Label
            {
                Text = "AREL Üniversitesi Kütüphanesi",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 60
            };
            this.Controls.Add(lblTitle);

            // İçerik Panel
            Panel contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20)
            };

            // Kütüphane Bilgileri
            RichTextBox rtbInfo = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 12)
            };

            rtbInfo.Text = @"AREL Üniversitesi Kütüphanesi, öğrencilerimiz ve akademik personelimiz için zengin bir bilgi kaynağı sunmaktadır.

Çalışma Saatleri:
Pazartesi - Cuma: 08:30 - 20:00
Cumartesi: 09:00 - 17:00
Pazar: Kapalı

Koleksiyonumuz:
• 50,000+ basılı kitap
• 100+ elektronik dergi
• 20,000+ e-kitap
• Çeşitli veritabanları

Hizmetlerimiz:
• Kitap ödünç alma
• Elektronik kaynaklara erişim
• Çalışma alanları
• Fotokopi ve tarama hizmetleri
• Danışma hizmetleri

Misyonumuz:
AREL Üniversitesi Kütüphanesi olarak, üniversitemizin eğitim ve araştırma misyonunu desteklemek için gerekli bilgi kaynaklarını sağlamak ve bu kaynaklara erişimi kolaylaştırmak için çalışıyoruz.

Vizyonumuz:
Bilgi çağının gereksinimlerini karşılayan, teknolojik altyapısı güçlü, kullanıcı odaklı hizmet anlayışıyla örnek bir akademik kütüphane olmak.";

            contentPanel.Controls.Add(rtbInfo);
            this.Controls.Add(contentPanel);
        }
    }
} 