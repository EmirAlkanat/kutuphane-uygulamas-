using System;
using System.Drawing;
using System.Windows.Forms;

namespace ArelKutuphane
{
    // Kullanıcı kaydı için form sınıfı
    public class RegisterForm : Form
    {
        // Form kontrolleri için özel alanlar
        private TextBox txtUsername;        // Kullanıcı adı giriş kutusu
        private TextBox txtPassword;        // Şifre giriş kutusu
        private TextBox txtConfirmPassword; // Şifre tekrar giriş kutusu
        private TextBox txtEmail;           // E-posta giriş kutusu
        private Button btnRegister;         // Kayıt butonu
        private MainForm mainForm;          // Ana form referansı

        // Form yapıcı metodu
        public RegisterForm(MainForm mainForm)
        {
            this.mainForm = mainForm;       // Ana form referansını sakla
            InitializeComponents();         // Form bileşenlerini başlat
        }

        // Form bileşenlerini oluşturma ve ayarlama
        private void InitializeComponents()
        {
            // Form ayarları
            this.Text = "Üye Ol";
            this.Size = new Size(350, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Kullanıcı adı etiketi ve giriş kutusu
            Label lblUsername = new Label
            {
                Text = "Kullanıcı Adı:",
                Location = new Point(30, 30),
                Size = new Size(100, 20)
            };
            this.Controls.Add(lblUsername);

            txtUsername = new TextBox
            {
                Location = new Point(140, 30),
                Size = new Size(170, 20)
            };
            this.Controls.Add(txtUsername);

            // E-posta etiketi ve giriş kutusu
            Label lblEmail = new Label
            {
                Text = "E-posta:",
                Location = new Point(30, 70),
                Size = new Size(100, 20)
            };
            this.Controls.Add(lblEmail);

            txtEmail = new TextBox
            {
                Location = new Point(140, 70),
                Size = new Size(170, 20)
            };
            this.Controls.Add(txtEmail);

            // Şifre etiketi ve giriş kutusu
            Label lblPassword = new Label
            {
                Text = "Şifre:",
                Location = new Point(30, 110),
                Size = new Size(100, 20)
            };
            this.Controls.Add(lblPassword);

            txtPassword = new TextBox
            {
                Location = new Point(140, 110),
                Size = new Size(170, 20),
                PasswordChar = '*'          // Şifreyi yıldızlarla gizle
            };
            this.Controls.Add(txtPassword);

            // Şifre tekrar etiketi ve giriş kutusu
            Label lblConfirmPassword = new Label
            {
                Text = "Şifre Tekrar:",
                Location = new Point(30, 150),
                Size = new Size(100, 20)
            };
            this.Controls.Add(lblConfirmPassword);

            txtConfirmPassword = new TextBox
            {
                Location = new Point(140, 150),
                Size = new Size(170, 20),
                PasswordChar = '*'          // Şifreyi yıldızlarla gizle
            };
            this.Controls.Add(txtConfirmPassword);

            // Kayıt butonu
            btnRegister = new Button
            {
                Text = "Üye Ol",
                Location = new Point(140, 200),
                Size = new Size(100, 30)
            };
            btnRegister.Click += BtnRegister_Click;  // Tıklama olayını bağla
            this.Controls.Add(btnRegister);

            // Enter tuşu ile kayıt yapılabilmesi için
            this.AcceptButton = btnRegister;
        }

        // Kayıt butonu tıklama olayı
        private void BtnRegister_Click(object sender, EventArgs e)
        {
            // Form alanlarının boş olup olmadığını kontrol et
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.", 
                              "Uyarı", 
                              MessageBoxButtons.OK, 
                              MessageBoxIcon.Warning);
                return;
            }

            // E-posta formatını kontrol et
            if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
            {
                MessageBox.Show("Lütfen geçerli bir e-posta adresi giriniz.", 
                              "Uyarı", 
                              MessageBoxButtons.OK, 
                              MessageBoxIcon.Warning);
                return;
            }

            // Şifrelerin eşleşip eşleşmediğini kontrol et
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Şifreler eşleşmiyor.", 
                              "Hata", 
                              MessageBoxButtons.OK, 
                              MessageBoxIcon.Error);
                return;
            }

            // Kayıt başarılı mesajı göster ve formu kapat
            MessageBox.Show("Kayıt başarıyla tamamlandı!", 
                          "Başarılı", 
                          MessageBoxButtons.OK, 
                          MessageBoxIcon.Information);
            
            mainForm.PerformLogin(txtUsername.Text);  // Otomatik giriş yap
            this.Close();                            // Kayıt formunu kapat
        }
    }
} 