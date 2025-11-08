using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace ArelKutuphane
{
    public partial class MainForm : Form
    {
        private Panel mainPanel;
        private static bool isLoggedIn = false;
        private static string currentUser = "";
        private Image backgroundImage;

        public MainForm()
        {            
            InitializeForm();
        }

        private void InitializeForm()
        {
            // Form ayarları
            this.Text = "AREL Kütüphane";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;

            // Arka plan resmi yükleme
            try
            {
                // Kaynak dosya yolu
                string sourceImagePath = Path.Combine(Application.StartupPath, "..", "..", "..", "Resources", "background.jpg");
                
                // Hedef dosya yolu (bin klasörü)
                string targetDirectory = Path.Combine(Application.StartupPath, "Resources");
                string targetImagePath = Path.Combine(targetDirectory, "background.jpg");

                // Resources klasörünü oluştur
                if (!Directory.Exists(targetDirectory))
                {
                    Directory.CreateDirectory(targetDirectory);
                }

                // Eğer hedef dosya yoksa, kaynaktan kopyala
                if (File.Exists(sourceImagePath) && !File.Exists(targetImagePath))
                {
                    File.Copy(sourceImagePath, targetImagePath);
                }

                // Resmi yükle
                if (File.Exists(targetImagePath))
                {
                    using (var stream = new FileStream(targetImagePath, FileMode.Open, FileAccess.Read))
                    {
                        backgroundImage = Image.FromStream(stream);
                        this.BackgroundImage = backgroundImage;
                        this.BackgroundImageLayout = ImageLayout.Stretch;
                    }
                }
                else
                {
                    MessageBox.Show($"Arka plan resmi bulunamadı.\nAranan yol 1: {sourceImagePath}\nAranan yol 2: {targetImagePath}", 
                                  "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Arka plan resmi yüklenirken hata oluştu: {ex.Message}", 
                              "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Ana panel - Yarı şeffaf
            mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(150, 255, 255, 255)
            };
            this.Controls.Add(mainPanel);

            ShowMainMenu();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            if (backgroundImage != null)
            {
                e.Graphics.DrawImage(backgroundImage, ClientRectangle);
            }
        }

        private void ShowMainMenu()
        {
            ClearMainPanel();

            // Hoş geldiniz yazısı - Koyu renkli
            Label lblWelcome = new Label
            {
                Text = isLoggedIn ? $"Hoş Geldiniz, {currentUser}" : "AREL Kütüphane Sistemi",
                Font = new Font("Arial", 24, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(150, 255, 255, 255),
                ForeColor = Color.FromArgb(0, 0, 0) // Siyah yazı
            };
            mainPanel.Controls.Add(lblWelcome);

            // Butonlar için panel - Yarı şeffaf
            Panel buttonPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(100, 20, 100, 20),
                BackColor = Color.FromArgb(150, 255, 255, 255) // Daha şeffaf panel
            };
            mainPanel.Controls.Add(buttonPanel);

            if (!isLoggedIn)
            {
                CreateMenuButton("Giriş Yap", 100, () => {
                    var loginForm = new LoginForm(this);
                    loginForm.ShowDialog();
                }, buttonPanel);

                CreateMenuButton("Üye Ol", 160, () => {
                    var registerForm = new RegisterForm(this);
                    registerForm.ShowDialog();
                }, buttonPanel);
            }

            CreateMenuButton("Kitapları Görüntüle", 220, () => ShowFormInPanel(new KitaplarımızForm()), buttonPanel);
            CreateMenuButton("Duyurular", 280, () => ShowFormInPanel(new DuyurularForm()), buttonPanel);
            CreateMenuButton("Çalışma Saatleri", 340, () => ShowFormInPanel(new CalismaSaatleriForm()), buttonPanel);
            CreateMenuButton("İletişim", 400, () => ShowFormInPanel(new İletişimForm()), buttonPanel);

            if (isLoggedIn)
            {
                CreateMenuButton("Kitap Geçmişim", 460, () => ShowFormInPanel(new KitapGecmisiForm()), buttonPanel);
                
                Button btnLogout = new Button
                {
                    Text = "Çıkış Yap",
                    Size = new Size(100, 30),
                    Location = new Point(buttonPanel.Width - 120, 10),
                    Font = new Font("Arial", 9),
                    BackColor = Color.FromArgb(220, 255, 255, 255),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnLogout.Click += (s, e) => {
                    isLoggedIn = false;
                    currentUser = "";
                    ShowMainMenu();
                };
                buttonPanel.Controls.Add(btnLogout);
            }
        }

        private void CreateMenuButton(string text, int top, Action clickAction, Panel parent)
        {
            Button button = new Button
            {
                Text = text,
                Size = new Size(200, 45),
                Location = new Point((parent.ClientSize.Width - 200) / 2, top),
                Font = new Font("Arial", 12),
                BackColor = Color.FromArgb(220, 255, 255, 255),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderColor = Color.FromArgb(0, 70, 160);
            button.Click += (s, e) => clickAction();
            parent.Controls.Add(button);
        }

        private void ShowFormInPanel(Form form)
        {
            ClearMainPanel();

            // Geri butonu
            Button btnBack = new Button
            {
                Text = "← Ana Menü",
                Size = new Size(100, 30),
                Location = new Point(10, 10),
                Font = new Font("Arial", 10),
                BackColor = Color.FromArgb(220, 255, 255, 255),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(0, 70, 160);
            btnBack.Click += (s, e) => ShowMainMenu();
            mainPanel.Controls.Add(btnBack);

            // Form içeriğini panel olarak ekle
            Panel formPanel = new Panel
            {
                Location = new Point(0, 50),
                Size = new Size(mainPanel.Width, mainPanel.Height - 50),
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(240, 240, 240)
            };
            mainPanel.Controls.Add(formPanel);

            // Form kontrollerini panele taşı
            foreach (Control control in form.Controls)
            {
                formPanel.Controls.Add(control);
            }
        }

        private void ClearMainPanel()
        {
            mainPanel.Controls.Clear();
        }

        public void PerformLogin(string username)
        {
            isLoggedIn = true;
            currentUser = username;
            ShowMainMenu();
        }
    }
} 