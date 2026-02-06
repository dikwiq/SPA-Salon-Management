using SPA_Salon_Management1.Models;
using SPA_Salon_Management1.Properties;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SPA_Salon_Management
{
    public class MainForm : Form
    {
        private User currentUser;

        public MainForm(User user)
        {
            currentUser = user;
            InitializeForm();  // Вызываем инициализацию
            CreateControls();   // Создаем элементы
        }

        private void InitializeForm()
        {
            // Настройки формы ДО добавления элементов
            this.Text = $"СПА-Салон - {currentUser.FullName}";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Устанавливаем фон из ресурсов
            SetFormBackground();

            this.FormBorderStyle = FormBorderStyle.FixedSingle;
        }

        private void SetFormBackground()
        {
            try
            {
                // Устанавливаем фон из вашего ресурса
                this.BackgroundImage = global::SPA_Salon_Management1.Properties.Resources.efe5a113013211f193f03249a262a063_1;
                this.BackgroundImageLayout = ImageLayout.Stretch;

                // Делаем элементы полупрозрачными для лучшей читаемости
                this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            }
            catch (Exception ex)
            {
                // Если ресурс не найден, создаем градиентный фон
                MessageBox.Show($"Фон не загружен: {ex.Message}\nБудет использован стандартный фон.",
                              "Информация",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information);

                CreateGradientBackground();
            }
        }

        private void CreateGradientBackground()
        {
            Bitmap bmp = new Bitmap(this.Width, this.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                new Point(0, 0),
                new Point(this.Width, this.Height),
                Color.FromArgb(255, 245, 250),  // Светло-розовый
                Color.FromArgb(230, 240, 250))) // Светло-голубой
            {
                g.FillRectangle(brush, 0, 0, this.Width, this.Height);
            }
            this.BackgroundImage = bmp;
            this.BackgroundImageLayout = ImageLayout.Stretch;
        }

        private void CreateControls()
        {
            // Создаем полупрозрачную панель для заголовка
            Panel titlePanel = new Panel();
            titlePanel.Location = new Point(0, 0);
            titlePanel.Size = new Size(900, 120);
            titlePanel.BackColor = Color.FromArgb(220, 255, 255, 255); // Полупрозрачный белый
            titlePanel.BorderStyle = BorderStyle.None;

            // 1. Заголовок
            Label lblTitle = new Label();
            lblTitle.Text = $"Добро пожаловать, {currentUser.FullName}!";
            lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(70, 130, 180);
            lblTitle.Location = new Point(50, 30);
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;

            // 2. Информация о пользователе
            Label lblUserInfo = new Label();
            lblUserInfo.Text = $"Роль: {currentUser.Role} | Логин: {currentUser.Login}";
            lblUserInfo.Font = new Font("Segoe UI", 12);
            lblUserInfo.Location = new Point(50, 80);
            lblUserInfo.AutoSize = true;
            lblUserInfo.ForeColor = Color.FromArgb(100, 100, 100);
            lblUserInfo.BackColor = Color.Transparent;

            // 3. Кнопка выхода
            Button btnExit = new Button();
            btnExit.Text = "Выйти из системы";
            btnExit.Location = new Point(700, 30);
            btnExit.Size = new Size(150, 40);
            btnExit.BackColor = Color.FromArgb(220, 80, 80);
            btnExit.ForeColor = Color.White;
            btnExit.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Cursor = Cursors.Hand;
            btnExit.Click += (s, e) => this.Close();

            // Эффекты при наведении
            btnExit.MouseEnter += (s, e) => btnExit.BackColor = Color.FromArgb(240, 100, 100);
            btnExit.MouseLeave += (s, e) => btnExit.BackColor = Color.FromArgb(220, 80, 80);

            // Добавляем элементы на панель заголовка
            titlePanel.Controls.Add(lblTitle);
            titlePanel.Controls.Add(lblUserInfo);
            titlePanel.Controls.Add(btnExit);

            // Добавляем панель заголовка на форму
            this.Controls.Add(titlePanel);

            // 4. Создаем меню
            CreateSimpleMenu();
        }

        private void CreateSimpleMenu()
        {
            // Полупрозрачная панель меню
            Panel menuPanel = new Panel();
            menuPanel.Location = new Point(50, 150);
            menuPanel.Size = new Size(250, 350);
            menuPanel.BackColor = Color.FromArgb(220, 255, 255, 255); // Полупрозрачный белый
            menuPanel.BorderStyle = BorderStyle.None;

            // Добавляем легкую тень
            menuPanel.Paint += (sender, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, menuPanel.ClientRectangle,
                    Color.FromArgb(100, 200, 200, 200), 2, ButtonBorderStyle.Solid,
                    Color.FromArgb(100, 200, 200, 200), 2, ButtonBorderStyle.Solid,
                    Color.FromArgb(100, 200, 200, 200), 2, ButtonBorderStyle.Solid,
                    Color.FromArgb(100, 200, 200, 200), 2, ButtonBorderStyle.Solid);
            };

            // Заголовок меню
            Label menuTitle = new Label();
            menuTitle.Text = "Главное меню";
            menuTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            menuTitle.ForeColor = Color.FromArgb(70, 130, 180);
            menuTitle.Location = new Point(10, 10);
            menuTitle.AutoSize = true;
            menuTitle.BackColor = Color.Transparent;
            menuPanel.Controls.Add(menuTitle);

            // Кнопки меню
            string[] menuItems =
            {
                "📋 Услуги",
                "👥 Клиенты",
                "📅 Расписание",
                "👩‍⚕️ Мастера",
                "🏢 Кабинеты",
                "💰 Финансы",
                "📊 Статистика"
            };

            int yPos = 50;
            foreach (string item in menuItems)
            {
                Button btn = new Button();
                btn.Text = item;
                btn.Location = new Point(10, yPos);
                btn.Size = new Size(220, 40);
                btn.Font = new Font("Segoe UI", 10);
                btn.TextAlign = ContentAlignment.MiddleLeft;
                btn.BackColor = Color.White;
                btn.ForeColor = Color.FromArgb(60, 60, 60);
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
                btn.Cursor = Cursors.Hand;
                btn.Click += MenuButton_Click;

                // Эффекты при наведении
                btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(240, 248, 255);
                btn.MouseLeave += (s, e) => btn.BackColor = Color.White;

                menuPanel.Controls.Add(btn);
                yPos += 50;
            }

            this.Controls.Add(menuPanel);

            // Область контента
            Panel contentPanel = new Panel();
            contentPanel.Location = new Point(320, 150);
            contentPanel.Size = new Size(530, 350);
            contentPanel.BackColor = Color.FromArgb(240, 255, 255, 255); // Полупрозрачный
            contentPanel.BorderStyle = BorderStyle.None;

            // Добавляем тень
            contentPanel.Paint += (sender, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, contentPanel.ClientRectangle,
                    Color.FromArgb(100, 200, 200, 200), 2, ButtonBorderStyle.Solid,
                    Color.FromArgb(100, 200, 200, 200), 2, ButtonBorderStyle.Solid,
                    Color.FromArgb(100, 200, 200, 200), 2, ButtonBorderStyle.Solid,
                    Color.FromArgb(100, 200, 200, 200), 2, ButtonBorderStyle.Solid);
            };

            Label contentLabel = new Label();
            contentLabel.Text = "Выберите пункт меню";
            contentLabel.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            contentLabel.ForeColor = Color.FromArgb(100, 100, 100);
            contentLabel.Location = new Point(50, 50);
            contentLabel.AutoSize = true;
            contentLabel.BackColor = Color.Transparent;
            contentPanel.Controls.Add(contentLabel);

            this.Controls.Add(contentPanel);
        }

        private void MenuButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string menuItem = btn.Text;

            Form formToOpen = null;

            if (menuItem.Contains("Услуги"))
            {
                formToOpen = new ServicesForm();
            }
            else if (menuItem.Contains("Клиенты"))
            {
                formToOpen = new ClientsForm();
            }
            else if (menuItem.Contains("Расписание"))
            {
                formToOpen = new ScheduleForm();
            }
            else if (menuItem.Contains("Мастера"))
            {
                formToOpen = new MastersForm();
            }
            else if (menuItem.Contains("Кабинеты"))
            {
                formToOpen = new RoomsForm();
            }
            else if (menuItem.Contains("Финансы"))
            {
                formToOpen = new FinanceForm();
            }
            else if (menuItem.Contains("Статистика"))
            {
                formToOpen = new StatisticsForm();
            }

            if (formToOpen != null)
            {
                // Показываем как модальное окно (блокирует главное окно)
                formToOpen.ShowDialog();
            }
        }

        // Для адаптивности при изменении размера окна
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            // Обновляем фон при изменении размера
            if (this.BackgroundImage != null)
            {
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }
        }
    }
} 