using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace ArelKutuphane
{
    // Kitap sınıfı - Kitap bilgilerini tutar
    public class Book
    {
        public string Title { get; set; }           // Kitap başlığı
        public string Author { get; set; }          // Yazar
        public string Category { get; set; }        // Kategori
        public bool IsAvailable { get; set; }       // Ödünç alınabilir mi?
        public string ISBN { get; set; }            // ISBN numarası
        public string Description { get; set; }     // Kitap açıklaması
    }

    // Kitaplar formu - Kütüphanedeki kitapları listeler ve yönetir
    public class KitaplarımızForm : Form
    {
        // Form kontrolleri
        private ListView listViewBooks;         // Kitapları listeleyen görünüm
        private TextBox txtSearch;             // Arama kutusu
        private ComboBox cmbCategories;        // Kategori filtresi
        private Button btnBorrow;              // Ödünç alma butonu
        private Button btnReturn;              // İade butonu
        private Button btnDetails;             // Detay butonu
        private Button btnFavorite;            // Favori butonu

        // Kitap listesi ve favori kitaplar
        private List<Book> allBooks;           // Tüm kitapların listesi
        private List<Book> favoriteBooks;      // Favori kitapların listesi

        // Form yapıcı metodu
        public KitaplarımızForm()
        {
            InitializeComponents();    // Form bileşenlerini başlat
            LoadSampleBooks();         // Örnek kitapları yükle
        }

        // Form bileşenlerini oluşturma ve ayarlama
        private void InitializeComponents()
        {
            this.Size = new Size(800, 600);

            // Arama kutusu
            txtSearch = new TextBox
            {
                Location = new Point(10, 10),
                Size = new Size(200, 20),
                PlaceholderText = "Kitap ara..."
            };
            txtSearch.TextChanged += TxtSearch_TextChanged;
            this.Controls.Add(txtSearch);

            // Kategori filtresi
            cmbCategories = new ComboBox
            {
                Location = new Point(220, 10),
                Size = new Size(150, 20)
            };
            cmbCategories.Items.AddRange(new string[] { "Tüm Kategoriler", "Roman", "Bilim", "Tarih", "Felsefe" });
            cmbCategories.SelectedIndex = 0;
            cmbCategories.SelectedIndexChanged += CmbCategories_SelectedIndexChanged;
            this.Controls.Add(cmbCategories);

            // Kitap listesi görünümü
            listViewBooks = new ListView
            {
                Location = new Point(10, 40),
                Size = new Size(600, 500),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true
            };
            listViewBooks.Columns.Add("Başlık", 200);
            listViewBooks.Columns.Add("Yazar", 150);
            listViewBooks.Columns.Add("Kategori", 100);
            listViewBooks.Columns.Add("Durum", 100);
            listViewBooks.SelectedIndexChanged += ListViewBooks_SelectedIndexChanged;
            this.Controls.Add(listViewBooks);

            // İşlem butonları
            btnBorrow = new Button
            {
                Text = "Ödünç Al",
                Location = new Point(620, 40),
                Size = new Size(150, 30),
                Enabled = false
            };
            btnBorrow.Click += BtnBorrow_Click;
            this.Controls.Add(btnBorrow);

            btnReturn = new Button
            {
                Text = "İade Et",
                Location = new Point(620, 80),
                Size = new Size(150, 30),
                Enabled = false
            };
            btnReturn.Click += BtnReturn_Click;
            this.Controls.Add(btnReturn);

            btnDetails = new Button
            {
                Text = "Detaylar",
                Location = new Point(620, 120),
                Size = new Size(150, 30),
                Enabled = false
            };
            btnDetails.Click += BtnDetails_Click;
            this.Controls.Add(btnDetails);

            btnFavorite = new Button
            {
                Text = "Favorilere Ekle",
                Location = new Point(620, 160),
                Size = new Size(150, 30),
                Enabled = false
            };
            btnFavorite.Click += BtnFavorite_Click;
            this.Controls.Add(btnFavorite);
        }

        // Örnek kitapları yükleme
        private void LoadSampleBooks()
        {
            allBooks = new List<Book>
            {
                new Book { Title = "Suç ve Ceza", Author = "Dostoyevski", Category = "Roman", IsAvailable = true, 
                          ISBN = "978-975-08-0135-3", Description = "Rus edebiyatının başyapıtlarından..." },
                new Book { Title = "Evren", Author = "Carl Sagan", Category = "Bilim", IsAvailable = true,
                          ISBN = "978-975-403-615-5", Description = "Kozmosun derinliklerine yolculuk..." },
                new Book { Title = "Nutuk", Author = "Mustafa Kemal Atatürk", Category = "Tarih", IsAvailable = true,
                          ISBN = "978-975-16-0017-5", Description = "Türkiye Cumhuriyeti'nin kuruluş öyküsü..." },
                // Daha fazla örnek kitap eklenebilir
            };

            favoriteBooks = new List<Book>();
            RefreshBookList();
        }

        // Kitap listesini yenileme
        private void RefreshBookList(string searchText = "", string category = "Tüm Kategoriler")
        {
            listViewBooks.Items.Clear();

            var filteredBooks = allBooks
                .Where(b => (searchText == "" || 
                           b.Title.ToLower().Contains(searchText.ToLower()) || 
                           b.Author.ToLower().Contains(searchText.ToLower())) &&
                           (category == "Tüm Kategoriler" || b.Category == category))
                .ToList();

            foreach (var book in filteredBooks)
            {
                var item = new ListViewItem(book.Title);
                item.SubItems.Add(book.Author);
                item.SubItems.Add(book.Category);
                item.SubItems.Add(book.IsAvailable ? "Mevcut" : "Ödünç Verildi");
                item.Tag = book;
                listViewBooks.Items.Add(item);
            }

            UpdateButtonStates();
        }

        // Buton durumlarını güncelleme
        private void UpdateButtonStates()
        {
            bool isItemSelected = listViewBooks.SelectedItems.Count > 0;
            btnBorrow.Enabled = isItemSelected;
            btnReturn.Enabled = isItemSelected;
            btnDetails.Enabled = isItemSelected;
            btnFavorite.Enabled = isItemSelected;

            if (isItemSelected)
            {
                var selectedBook = (Book)listViewBooks.SelectedItems[0].Tag;
                btnBorrow.Enabled = selectedBook.IsAvailable;
                btnReturn.Enabled = !selectedBook.IsAvailable;
                btnFavorite.Text = favoriteBooks.Contains(selectedBook) ? "Favorilerden Çıkar" : "Favorilere Ekle";
            }
        }

        // Olay işleyicileri
        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshBookList(txtSearch.Text, cmbCategories.Text);
        }

        private void CmbCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshBookList(txtSearch.Text, cmbCategories.Text);
        }

        private void ListViewBooks_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();
        }

        private void BtnBorrow_Click(object sender, EventArgs e)
        {
            if (listViewBooks.SelectedItems.Count > 0)
            {
                var selectedBook = (Book)listViewBooks.SelectedItems[0].Tag;
                selectedBook.IsAvailable = false;
                RefreshBookList(txtSearch.Text, cmbCategories.Text);
                MessageBox.Show($"{selectedBook.Title} başarıyla ödünç alındı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnReturn_Click(object sender, EventArgs e)
        {
            if (listViewBooks.SelectedItems.Count > 0)
            {
                var selectedBook = (Book)listViewBooks.SelectedItems[0].Tag;
                selectedBook.IsAvailable = true;
                RefreshBookList(txtSearch.Text, cmbCategories.Text);
                MessageBox.Show($"{selectedBook.Title} başarıyla iade edildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDetails_Click(object sender, EventArgs e)
        {
            if (listViewBooks.SelectedItems.Count > 0)
            {
                var selectedBook = (Book)listViewBooks.SelectedItems[0].Tag;
                MessageBox.Show(
                    $"Başlık: {selectedBook.Title}\n" +
                    $"Yazar: {selectedBook.Author}\n" +
                    $"Kategori: {selectedBook.Category}\n" +
                    $"ISBN: {selectedBook.ISBN}\n" +
                    $"Durum: {(selectedBook.IsAvailable ? "Mevcut" : "Ödünç Verildi")}\n\n" +
                    $"Açıklama:\n{selectedBook.Description}",
                    "Kitap Detayları",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void BtnFavorite_Click(object sender, EventArgs e)
        {
            if (listViewBooks.SelectedItems.Count > 0)
            {
                var selectedBook = (Book)listViewBooks.SelectedItems[0].Tag;
                if (favoriteBooks.Contains(selectedBook))
                {
                    favoriteBooks.Remove(selectedBook);
                    MessageBox.Show($"{selectedBook.Title} favorilerden çıkarıldı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    favoriteBooks.Add(selectedBook);
                    MessageBox.Show($"{selectedBook.Title} favorilere eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                UpdateButtonStates();
            }
        }
    }
} 