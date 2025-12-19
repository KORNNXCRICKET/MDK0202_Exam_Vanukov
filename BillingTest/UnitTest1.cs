using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Tarif;

namespace BillingTest
{
    [TestClass]
    public class UnitTest1
    {
        private MainWindow.Tariff tariff;

        [TestInitialize]
        public void Setup()
        {
            tariff = new MainWindow.Tariff(
           "Тариф 1 (200 мин / 0.7 руб)", 200, 0.7m, 1.6m);
        }

        //ввод больших чисел
        [TestMethod]
        public void CalculateMaximum()
        {
            int minutes = int.MaxValue;
            int overMinutes;

            decimal result = BillingCalculator.Calculate(
                minutes, tariff, out overMinutes);

            Assert.IsTrue(result > 0);
            Assert.IsTrue(overMinutes > 0);
        }

        //проверка на отрицательные числа
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CalculateNegative()
        {
            int minutes = -5;
            int overMinutes;

            BillingCalculator.Calculate(minutes, tariff, out overMinutes);
        }

        //вспомогательный метод для теста на пустое значение
        public static int ParseMinutes(string input)
        {
            if (!int.TryParse(input, out int minutes) || minutes < 0)
                throw new ArgumentException("Введите корректное количество минут");
            return minutes;
        }

        //тест на пустое значение
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CalculateEmpty()
        {
            string input = "";
            int minutes = ParseMinutes(input);
        }

    }
}
