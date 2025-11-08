using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ArelKutuphane
{
    // Kitap geçmişi formu - Kullanıcının ödünç aldığı kitapların geçmişini gösterir
    public class KitapGecmisiForm : Form
    {
        // Form kontrolleri için özel alanlar
        private ListView listViewHistory;      // Kitap geçmişini listeleyen görünüm
        private ComboBox cmbFilter;           // Durum filtresi (Tümü, İade Edildi, Devam Ediyor)
        private Label lblTotalBooks;          // Toplam kitap sayısı etiketi

        // Kitap geçmişi listesi
        private List<BorrowHistory> history;  // Tüm ödünç alma geçmişi

        // Form yapıcı metodu
        public KitapGecmisiForm()
        {
            InitializeComponents();           // Form bileşenlerini başlat
            LoadSampleHistory();             // Örnek geçmiş verilerini yükle
        }

        // Form bileşenlerini oluşturma ve ayarlama
        private void InitializeComponents()
        {
            // Form ayarları
            this.Size = new Size(800, 500);

            // Başlık
            Label lblTitle = new Label
            {
                Text = "Kitap Geçmişim",
                Font = new Font("Arial", 18, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 40
            };
            this.Controls.Add(lblTitle);

            // Durum filtresi
            Label lblFilter = new Label
            {
                Text = "Durum Filtresi:",
                Location = new Point(10, 10),
                Size = new Size(80, 20)
            };
            this.Controls.Add(lblFilter);

            cmbFilter = new ComboBox
            {
                Location = new Point(90, 10),
                Size = new Size(150, 20)
            };
            cmbFilter.Items.AddRange(new string[] { "Tümü", "İade Edildi", "Devam Ediyor" });
            cmbFilter.SelectedIndex = 0;
            cmbFilter.SelectedIndexChanged += FilterHistory;
            this.Controls.Add(cmbFilter);

            // Toplam kitap sayısı
            lblTotalBooks = new Label
            {
                Location = new Point(250, 10),
                Size = new Size(200, 20),
                TextAlign = ContentAlignment.MiddleLeft
            };
            this.Controls.Add(lblTotalBooks);

            // Kitap geçmişi listesi
            listViewHistory = new ListView
            {
                Location = new Point(10, 40),
                Size = new Size(760, 400),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true
            };
            listViewHistory.Columns.Add("Kitap Adı", 200);
            listViewHistory.Columns.Add("Yazar", 150);
            listViewHistory.Columns.Add("Alınma Tarihi", 100);
            listViewHistory.Columns.Add("İade Tarihi", 100);
            listViewHistory.Columns.Add("Durum", 100);
            listViewHistory.Columns.Add("Gecikme Bedeli", 100);
            this.Controls.Add(listViewHistory);
        }

        // Örnek geçmiş verilerini yükleme
        private void LoadSampleHistory()
        {
            history = new List<BorrowHistory>
            {
                new BorrowHistory 
                { 
                    BookTitle = "Suç ve Ceza",
                    Author = "Dostoyevski",
                    BorrowDate = DateTime.Now.AddDays(-30),
                    ReturnDate = DateTime.Now.AddDays(-25),
                    Status = "İade Edildi",
                    LateFee = 0
                },
                new BorrowHistory 
                { 
                    BookTitle = "1984",
                    Author = "George Orwell",
                    BorrowDate = DateTime.Now.AddDays(-15),
                    ReturnDate = null,
                    Status = "Devam Ediyor",
                    LateFee = 0
                },
                new BorrowHistory 
                { 
                    BookTitle = "Sefiller",
                    Author = "Victor Hugo",
                    BorrowDate = DateTime.Now.AddDays(-60),
                    ReturnDate = DateTime.Now.AddDays(-45),
                    Status = "İade Edildi",
                    LateFee = 10
                }
            };

            RefreshHistoryList();
        }

        // Geçmiş listesini yenileme
        private void RefreshHistoryList()
        {
            listViewHistory.Items.Clear();
            var filteredHistory = history;

            // Durum filtresini uygula
            if (cmbFilter.SelectedItem.ToString() != "Tümü")
            {
                filteredHistory = history.FindAll(h => h.Status == cmbFilter.SelectedItem.ToString());
            }

            // Listeyi doldur
            foreach (var item in filteredHistory)
            {
                var listItem = new ListViewItem(item.BookTitle);
                listItem.SubItems.Add(item.Author);
                listItem.SubItems.Add(item.BorrowDate.ToShortDateString());
                listItem.SubItems.Add(item.ReturnDate?.ToShortDateString() ?? "-");
                listItem.SubItems.Add(item.Status);
                listItem.SubItems.Add(item.LateFee > 0 ? $"{item.LateFee:C2}" : "-");

                // Devam eden ödünç almaları vurgula
                if (item.Status == "Devam Ediyor")
                {
                    listItem.BackColor = Color.LightYellow;
                }
                // Gecikmeli iadeleri kırmızı yap
                else if (item.LateFee > 0)
                {
                    listItem.ForeColor = Color.Red;
                }

                listViewHistory.Items.Add(listItem);
            }

            // Toplam kitap sayısını güncelle
            UpdateTotalBooks(filteredHistory.Count);
        }

        // Toplam kitap sayısını güncelleme
        private void UpdateTotalBooks(int count)
        {
            lblTotalBooks.Text = $"Toplam: {count} kitap";
        }

        // Durum filtresini uygulama
        private void FilterHistory(object sender, EventArgs e)
        {
            RefreshHistoryList();
        }
    }

    // Ödünç alma geçmişi sınıfı - Bir kitabın ödünç alma bilgilerini tutar
    public class BorrowHistory
    {
        public string BookTitle { get; set; }     // Kitap adı
        public string Author { get; set; }        // Yazar
        public DateTime BorrowDate { get; set; }  // Alınma tarihi
        public DateTime? ReturnDate { get; set; } // İade tarihi (null ise henüz iade edilmemiş)
        public string Status { get; set; }        // Durum (İade Edildi/Devam Ediyor)
        public decimal LateFee { get; set; }      // Gecikme bedeli
    }
} 