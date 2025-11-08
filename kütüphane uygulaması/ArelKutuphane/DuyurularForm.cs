using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ArelKutuphane
{
    // Duyuru sınıfı - Duyuru bilgilerini tutar
    public class Announcement
    {
        public string Title { get; set; }           // Duyuru başlığı
        public string Content { get; set; }         // Duyuru içeriği
        public DateTime Date { get; set; }          // Duyuru tarihi
        public string Category { get; set; }        // Duyuru kategorisi
        public bool IsImportant { get; set; }       // Önemli duyuru mu?
    }

    // Duyurular formu - Kütüphane duyurularını listeler
    public class DuyurularForm : Form
    {
        // Form kontrolleri için özel alanlar
        private ListView listViewAnnouncements;     // Duyuruları listeleyen görünüm
        private ComboBox cmbCategories;            // Kategori filtresi
        private CheckBox chkImportantOnly;         // Sadece önemli duyurular filtresi
        private Button btnDetails;                 // Detay görüntüleme butonu

        // Duyuru listesi
        private List<Announcement> announcements;   // Tüm duyuruların listesi

        // Form yapıcı metodu
        public DuyurularForm()
        {
            InitializeComponents();                // Form bileşenlerini başlat
            LoadSampleAnnouncements();            // Örnek duyuruları yükle
        }

        // Form bileşenlerini oluşturma ve ayarlama
        private void InitializeComponents()
        {
            // Form ayarları
            this.Size = new Size(800, 500);

            // Kategori filtresi
            Label lblCategory = new Label
            {
                Text = "Kategori:",
                Location = new Point(10, 10),
                Size = new Size(60, 20)
            };
            this.Controls.Add(lblCategory);

            cmbCategories = new ComboBox
            {
                Location = new Point(70, 10),
                Size = new Size(150, 20)
            };
            cmbCategories.Items.AddRange(new string[] { "Tüm Kategoriler", "Genel", "Etkinlik", "Kütüphane", "Akademik" });
            cmbCategories.SelectedIndex = 0;
            cmbCategories.SelectedIndexChanged += FilterAnnouncements;
            this.Controls.Add(cmbCategories);

            // Önemli duyurular filtresi
            chkImportantOnly = new CheckBox
            {
                Text = "Sadece Önemli Duyurular",
                Location = new Point(230, 10),
                Size = new Size(150, 20)
            };
            chkImportantOnly.CheckedChanged += FilterAnnouncements;
            this.Controls.Add(chkImportantOnly);

            // Duyuru listesi görünümü
            listViewAnnouncements = new ListView
            {
                Location = new Point(10, 40),
                Size = new Size(600, 400),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true
            };
            listViewAnnouncements.Columns.Add("Tarih", 100);
            listViewAnnouncements.Columns.Add("Başlık", 250);
            listViewAnnouncements.Columns.Add("Kategori", 100);
            listViewAnnouncements.Columns.Add("Önem", 80);
            listViewAnnouncements.SelectedIndexChanged += UpdateButtonStates;
            this.Controls.Add(listViewAnnouncements);

            // Detay butonu
            btnDetails = new Button
            {
                Text = "Detayları Göster",
                Location = new Point(620, 40),
                Size = new Size(150, 30),
                Enabled = false
            };
            btnDetails.Click += ShowAnnouncementDetails;
            this.Controls.Add(btnDetails);
        }

        // Örnek duyuruları yükleme
        private void LoadSampleAnnouncements()
        {
            announcements = new List<Announcement>
            {
                new Announcement 
                { 
                    Title = "Yeni Veritabanı Erişimi", 
                    Content = "IEEE Xplore Digital Library veritabanına erişim sağlanmıştır. Tüm öğrencilerimiz kampüs içinden veya uzaktan erişim ile faydalanabilir.",
                    Date = DateTime.Now.AddDays(-1),
                    Category = "Kütüphane",
                    IsImportant = true
                },
                new Announcement 
                { 
                    Title = "Çalışma Saatleri Değişikliği", 
                    Content = "Final dönemi boyunca kütüphane 7/24 hizmet verecektir.",
                    Date = DateTime.Now.AddDays(-3),
                    Category = "Genel",
                    IsImportant = true
                },
                new Announcement 
                { 
                    Title = "Kitap Okuma Etkinliği", 
                    Content = "Her ayın son Çarşamba günü düzenlenen kitap okuma etkinliğimiz bu ay 'Dünya Klasikleri' teması ile gerçekleşecektir.",
                    Date = DateTime.Now.AddDays(-5),
                    Category = "Etkinlik",
                    IsImportant = false
                }
                // Daha fazla örnek duyuru eklenebilir
            };

            RefreshAnnouncementList();
        }

        // Duyuru listesini yenileme
        private void RefreshAnnouncementList()
        {
            listViewAnnouncements.Items.Clear();

            var filteredAnnouncements = announcements;

            // Kategori filtresi uygula
            if (cmbCategories.SelectedItem.ToString() != "Tüm Kategoriler")
            {
                filteredAnnouncements = announcements.FindAll(a => 
                    a.Category == cmbCategories.SelectedItem.ToString());
            }

            // Önemli duyuru filtresi uygula
            if (chkImportantOnly.Checked)
            {
                filteredAnnouncements = filteredAnnouncements.FindAll(a => a.IsImportant);
            }

            // Duyuruları listele
            foreach (var announcement in filteredAnnouncements)
            {
                var item = new ListViewItem(announcement.Date.ToShortDateString());
                item.SubItems.Add(announcement.Title);
                item.SubItems.Add(announcement.Category);
                item.SubItems.Add(announcement.IsImportant ? "⚠ Önemli" : "");
                item.Tag = announcement;

                // Önemli duyuruları kırmızı renkle göster
                if (announcement.IsImportant)
                {
                    item.ForeColor = Color.Red;
                }

                listViewAnnouncements.Items.Add(item);
            }

            UpdateButtonStates(null, null);
        }

        // Buton durumlarını güncelleme
        private void UpdateButtonStates(object sender, EventArgs e)
        {
            btnDetails.Enabled = listViewAnnouncements.SelectedItems.Count > 0;
        }

        // Duyuru filtreleme
        private void FilterAnnouncements(object sender, EventArgs e)
        {
            RefreshAnnouncementList();
        }

        // Duyuru detaylarını gösterme
        private void ShowAnnouncementDetails(object sender, EventArgs e)
        {
            if (listViewAnnouncements.SelectedItems.Count > 0)
            {
                var announcement = (Announcement)listViewAnnouncements.SelectedItems[0].Tag;
                
                MessageBox.Show(
                    $"Başlık: {announcement.Title}\n\n" +
                    $"Tarih: {announcement.Date.ToLongDateString()}\n" +
                    $"Kategori: {announcement.Category}\n" +
                    $"Önem: {(announcement.IsImportant ? "Önemli Duyuru" : "Normal Duyuru")}\n\n" +
                    $"İçerik:\n{announcement.Content}",
                    "Duyuru Detayları",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
    }
} 