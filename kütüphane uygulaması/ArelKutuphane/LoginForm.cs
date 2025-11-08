using System;
using System.Drawing;
using System.Windows.Forms;

namespace ArelKutuphane
{
    // Kullanıcı girişi için form sınıfı
    public class LoginForm : Form
    {
        // Form kontrolleri için özel alanlar
        private TextBox txtUsername;        // Kullanıcı adı giriş kutusu
        private TextBox txtPassword;        // Şifre giriş kutusu
        private Button btnLogin;            // Giriş butonu
        private MainForm mainForm;          // Ana form referansı

        // Form yapıcı metodu
        public LoginForm(MainForm mainForm)
        {
            this.mainForm = mainForm;       // Ana form referansını sakla
            InitializeComponents();         // Form bileşenlerini başlat
        }

        // Form bileşenlerini oluşturma ve ayarlama
        private void InitializeComponents()
        {
            // Form ayarları
            this.Text = "Giriş Yap";
            this.Size = new Size(300, 200);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Kullanıcı adı etiketi
            Label lblUsername = new Label
            {
                Text = "Kullanıcı Adı:",
                Location = new Point(20, 20),
                Size = new Size(100, 20)
            };
            this.Controls.Add(lblUsername);

            // Kullanıcı adı giriş kutusu
            txtUsername = new TextBox
            {
                Location = new Point(120, 20),
                Size = new Size(150, 20)
            };
            this.Controls.Add(txtUsername);

            // Şifre etiketi
            Label lblPassword = new Label
            {
                Text = "Şifre:",
                Location = new Point(20, 50),
                Size = new Size(100, 20)
            };
            this.Controls.Add(lblPassword);

            // Şifre giriş kutusu
            txtPassword = new TextBox
            {
                Location = new Point(120, 50),
                Size = new Size(150, 20),
                PasswordChar = '*'          // Şifreyi yıldızlarla gizle
            };
            this.Controls.Add(txtPassword);

            // Giriş butonu
            btnLogin = new Button
            {
                Text = "Giriş Yap",
                Location = new Point(120, 90),
                Size = new Size(100, 30)
            };
            btnLogin.Click += BtnLogin_Click;  // Tıklama olayını bağla
            this.Controls.Add(btnLogin);

            // Enter tuşu ile giriş yapılabilmesi için
            this.AcceptButton = btnLogin;
        }

        // Giriş butonu tıklama olayı
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            // Kullanıcı adı ve şifre kontrolü (Örnek kontrol)
            if (txtUsername.Text == "admin" && txtPassword.Text == "1234")
            {
                mainForm.PerformLogin(txtUsername.Text);  // Ana formda giriş işlemini gerçekleştir
                this.Close();                            // Giriş formunu kapat
            }
            else
            {
                MessageBox.Show("Hatalı kullanıcı adı veya şifre!", 
                              "Hata", 
                              MessageBoxButtons.OK, 
                              MessageBoxIcon.Error);
            }
        }
    }
} 