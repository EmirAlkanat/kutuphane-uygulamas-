using System;
using System.Drawing;
using System.Windows.Forms;

namespace ArelKutuphane
{
    // İletişim formu - Kütüphane iletişim bilgilerini gösterir
    public class İletişimForm : Form
    {
        // Form yapıcı metodu
        public İletişimForm()
        {
            InitializeComponents();    // Form bileşenlerini başlat
        }

        // Form bileşenlerini oluşturma ve ayarlama
        private void InitializeComponents()
        {
            // Form ayarları
            this.Size = new Size(600, 500);
            this.BackColor = Color.White;

            // Başlık paneli
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(0, 70, 160)  // Koyu mavi
            };

            // Başlık etiketi
            Label lblTitle = new Label
            {
                Text = "İletişim Bilgileri",
                Font = new Font("Arial", 20, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };
            headerPanel.Controls.Add(lblTitle);
            this.Controls.Add(headerPanel);

            // Ana içerik paneli
            Panel contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20)
            };

            // İletişim bilgileri tablosu
            TableLayoutPanel infoTable = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 2,
                RowCount = 6,
                Height = 250,
                Padding = new Padding(10),
                CellBorderStyle = TableLayoutPanelCellBorderStyle.Single
            };

            // Tablo stil ayarları
            infoTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            infoTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));

            // İletişim bilgilerini ekle
            AddContactInfo(infoTable, "Telefon:", "(0212) 867 25 00", 0);
            AddContactInfo(infoTable, "Faks:", "(0212) 867 25 10", 1);
            AddContactInfo(infoTable, "E-posta:", "kutuphane@arel.edu.tr", 2);
            AddContactInfo(infoTable, "Adres:", "Türkoba Mahallesi Erguvan Sokak No:26/K", 3);
            AddContactInfo(infoTable, "İlçe/Şehir:", "Büyükçekmece / İSTANBUL", 4);
            AddContactInfo(infoTable, "Çalışma Saatleri:", "Hafta içi: 08:30 - 22:00\nHafta sonu: 09:00 - 17:00", 5);

            contentPanel.Controls.Add(infoTable);

            // Sosyal medya bağlantıları
            Label lblSocial = new Label
            {
                Text = "Sosyal Medya Hesaplarımız",
                Font = new Font("Arial", 12, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(30, 280),
                Size = new Size(300, 30)
            };
            contentPanel.Controls.Add(lblSocial);

            // Sosyal medya butonları
            AddSocialButton(contentPanel, "Facebook", new Point(30, 320));
            AddSocialButton(contentPanel, "Twitter", new Point(150, 320));
            AddSocialButton(contentPanel, "Instagram", new Point(270, 320));

            // Not bilgisi
            Label lblNote = new Label
            {
                Text = "* E-posta yoluyla iletişim tercih edilmektedir.",
                Font = new Font("Arial", 9, FontStyle.Italic),
                ForeColor = Color.Gray,
                Location = new Point(30, 370),
                Size = new Size(500, 20)
            };
            contentPanel.Controls.Add(lblNote);

            this.Controls.Add(contentPanel);
        }

        // İletişim bilgisi satırı ekleme yardımcı metodu
        private void AddContactInfo(TableLayoutPanel table, string label, string value, int row)
        {
            // Etiket
            Label lblInfo = new Label
            {
                Text = label,
                Font = new Font("Arial", 11, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Dock = DockStyle.Fill,
                Padding = new Padding(5)
            };
            table.Controls.Add(lblInfo, 0, row);

            // Değer
            Label lblValue = new Label
            {
                Text = value,
                Font = new Font("Arial", 11),
                TextAlign = ContentAlignment.MiddleLeft,
                Dock = DockStyle.Fill,
                Padding = new Padding(5)
            };
            table.Controls.Add(lblValue, 1, row);
        }

        // Sosyal medya butonu ekleme yardımcı metodu
        private void AddSocialButton(Panel parent, string platform, Point location)
        {
            Button btnSocial = new Button
            {
                Text = platform,
                Location = location,
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(0, 70, 160),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSocial.FlatAppearance.BorderSize = 0;
            btnSocial.Click += (s, e) => OpenSocialMedia(platform);
            parent.Controls.Add(btnSocial);
        }

        // Sosyal medya bağlantısını açma metodu
        private void OpenSocialMedia(string platform)
        {
            string url = platform.ToLower() switch
            {
                "facebook" => "https://www.facebook.com/ArelUniversitesi",
                "twitter" => "https://twitter.com/ArelUniversitesi",
                "instagram" => "https://www.instagram.com/areluniversitesi",
                _ => ""
            };

            if (!string.IsNullOrEmpty(url))
            {
                try
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = url,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Bağlantı açılırken bir hata oluştu: {ex.Message}", 
                                  "Hata", 
                                  MessageBoxButtons.OK, 
                                  MessageBoxIcon.Error);
                }
            }
        }
    }
} 