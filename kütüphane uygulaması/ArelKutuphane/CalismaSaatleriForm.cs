using System;
using System.Drawing;
using System.Windows.Forms;

namespace ArelKutuphane
{
    // Çalışma saatlerini gösteren form sınıfı
    public class CalismaSaatleriForm : Form
    {
        // Form kontrolleri için özel alanlar
        private TableLayoutPanel tableLayout;    // Tablo düzeni paneli
        private Label lblTitle;                  // Başlık etiketi

        // Form yapıcı metodu
        public CalismaSaatleriForm()
        {
            InitializeComponents();              // Form bileşenlerini başlat
        }

        // Form bileşenlerini oluşturma ve ayarlama
        private void InitializeComponents()
        {
            // Form ayarları
            this.Size = new Size(600, 400);
            this.BackColor = Color.White;

            // Başlık etiketi
            lblTitle = new Label
            {
                Text = "Kütüphane Çalışma Saatleri",
                Font = new Font("Arial", 16, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 50
            };
            this.Controls.Add(lblTitle);

            // Tablo düzeni paneli
            tableLayout = new TableLayoutPanel
            {
                ColumnCount = 2,                 // 2 sütun: Gün ve Saat
                RowCount = 8,                    // 7 gün + başlık satırı
                Dock = DockStyle.Fill,
                CellBorderStyle = TableLayoutPanelCellBorderStyle.Single,
                BackColor = Color.White
            };

            // Sütun genişliklerini ayarla
            tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));  // Gün sütunu
            tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));  // Saat sütunu

            // Tablo başlıklarını ekle
            AddTableHeader("Gün", 0);
            AddTableHeader("Çalışma Saatleri", 1);

            // Günlük çalışma saatlerini ekle
            AddWorkingHours("Pazartesi", "09:00 - 22:00", 1);
            AddWorkingHours("Salı", "09:00 - 22:00", 2);
            AddWorkingHours("Çarşamba", "09:00 - 22:00", 3);
            AddWorkingHours("Perşembe", "09:00 - 22:00", 4);
            AddWorkingHours("Cuma", "09:00 - 22:00", 5);
            AddWorkingHours("Cumartesi", "10:00 - 20:00", 6);
            AddWorkingHours("Pazar", "10:00 - 18:00", 7);

            // Not bilgisi ekle
            Label lblNote = new Label
            {
                Text = "* Resmi tatillerde çalışma saatleri değişiklik gösterebilir.",
                Font = new Font("Arial", 9, FontStyle.Italic),
                ForeColor = Color.Red,
                TextAlign = ContentAlignment.MiddleLeft,
                Dock = DockStyle.Bottom,
                Height = 30,
                Padding = new Padding(10, 0, 0, 0)
            };

            // Kontrolleri forma ekle
            this.Controls.Add(tableLayout);
            this.Controls.Add(lblNote);
        }

        // Tablo başlığı ekleme yardımcı metodu
        private void AddTableHeader(string text, int column)
        {
            Label label = new Label
            {
                Text = text,
                Font = new Font("Arial", 12, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                BackColor = Color.LightGray
            };
            tableLayout.Controls.Add(label, column, 0);
        }

        // Çalışma saati satırı ekleme yardımcı metodu
        private void AddWorkingHours(string day, string hours, int row)
        {
            // Gün etiketi
            Label lblDay = new Label
            {
                Text = day,
                Font = new Font("Arial", 11),
                TextAlign = ContentAlignment.MiddleLeft,
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 0, 0, 0)
            };

            // Saat etiketi
            Label lblHours = new Label
            {
                Text = hours,
                Font = new Font("Arial", 11),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };

            // Hafta sonu günlerini vurgula
            if (day == "Cumartesi" || day == "Pazar")
            {
                lblDay.ForeColor = Color.Navy;
                lblHours.ForeColor = Color.Navy;
            }

            // Etiketleri tabloya ekle
            tableLayout.Controls.Add(lblDay, 0, row);
            tableLayout.Controls.Add(lblHours, 1, row);
        }
    }
} 