using System;
using System.Windows.Forms;

namespace SPA_Salon_Management
{
    static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Включаем визуальные стили
            Application.EnableVisualStyles();

            // Настраиваем отрисовку текста
            Application.SetCompatibleTextRenderingDefault(false);

            // Запускаем форму авторизации
            Application.Run(new LoginForm());
        }
    }
}