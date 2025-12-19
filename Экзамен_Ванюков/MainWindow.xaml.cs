using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Tarif
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //тариф 1
        private Tariff tariff1 = new Tariff(
           "Тариф 1 (200 мин / 0.7 руб)", 200, 0.7m, 1.6m);

        //тариф 2
        private Tariff tariff2 = new Tariff(
            "Тариф 2 (100 мин / 0.3 руб)", 100, 0.3m, 1.6m);

        private decimal lastTotal;
        private int lastOver;
        public MainWindow()
        {
            InitializeComponent();
            TariffBox.Items.Add(tariff1);
            TariffBox.Items.Add(tariff2);
            TariffBox.SelectedIndex = 0;
        }

        //класс чтобы все работало
        public class Tariff
        {
            public string Name { get; set; }
            public int IncludedMinutes { get; set; }
            public decimal PricePerMinute { get; set; }
            public decimal OverPricePerMinute { get; set; }

            public Tariff(string name, int included, decimal price, decimal over)
            {
                Name = name;
                IncludedMinutes = included;
                PricePerMinute = price;
                OverPricePerMinute = over;
            }

            public override string ToString()
            {
                return Name;
            }
        }

        //расчет и вывод результатов в поле 
        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(MinutesBox.Text, out int minutes) || minutes < 0)
            {
                MessageBox.Show("Введите корректное количество минут");
                return;
            }

            var tariff = TariffBox.SelectedItem as Tariff;

            int overMinutes = Math.Max(0, minutes - tariff.IncludedMinutes);
            int baseMinutes = minutes - overMinutes;

            decimal total =
                baseMinutes * tariff.PricePerMinute +
                overMinutes * tariff.OverPricePerMinute;

            lastTotal = total;
            lastOver = overMinutes;

            ResultBox.Text =
                $"Тариф: {tariff.Name}\n" +
                $"Всего минут: {minutes}\n" +
                $"Сверхнормы: {overMinutes}\n" +
                $"К оплате: {total:F2} руб.";
        }

        //прикольный метод для генерации номера квитанции
        private string GenerateReceiptNumber()
        {
            Random random = new Random();
            string number = "";

            for (int i = 0; i < 10; i++)
            {
                number += random.Next(0, 10); 
            }

            return number;
        }

        //формирование файла квитанции
        private void Receipt_Click(object sender, RoutedEventArgs e)
        {
            if (TariffBox.SelectedItem == null)
            {
                MessageBox.Show("Тариф не выбран");
                return;
            }

            if (lastTotal <= 0)
            {
                MessageBox.Show("Нужно выполнить расчёт");
                return;
            }

            Tariff tariff = (Tariff)TariffBox.SelectedItem;

            string receiptNumber = GenerateReceiptNumber();

            string fileName = $"Квитанция_{DateTime.Now:dd_MM_yyyy}.txt";

            string receiptText =
                "ООО «Телефонная компания»\n" +
                "ИЗВЕЩЕНИЕ\n" +
                $"Номер квитанции: {receiptNumber}\n" +
                "--------------------------------\n" +
                $"Дата: {DateTime.Now:dd.MM.yyyy}\n" +
                $"Тариф: {tariff.Name}\n" +
                $"Минут в тарифе: {tariff.IncludedMinutes}\n" +
                $"Сверхнормы (мин): {lastOver}\n" +
                $"Сумма к оплате: {lastTotal:F2} руб.\n" +
                "--------------------------------\n";

            try
            {
                File.WriteAllText(fileName, receiptText);
                MessageBox.Show($"Квитанция создана:\n{fileName}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Нет:\n" + ex.Message);
            }
        }

       


    }



}
