/*
Банковская задача
входные данные:
сумма, срок вклада
выходные данные:
надбавка банка, сумма вклада в конце срока
 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace ConsoleBankApp
{
    internal class Program
    {
        /// <summary>
        /// Точка входы/выхода из программы
        /// </summary>
        /// <param name="args">параметры камандной строки</param>
        static void Main(string[] args)
        {
            //Объявлене велечин
            Random rnd = new Random();
            double summa = 0, Total, Vivod, Totalsumm;
            string temp;
            bool isNotError;
            int DepPer = 0;

            //Оформление консоли
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.Clear();
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.Title = "Банковский калькулятор";
            //Ввод данных  
            do
            {
                Console.Write("Введите вашу начальную сумму вклада:");
                temp = Console.ReadLine();
                try
                {
                    summa = Convert.ToDouble(temp);
                    isNotError = true;
                }
                catch (FormatException)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Вы ввели некорректную сумму, повтарите ввод");
                    temp = Console.ReadLine();
                    isNotError = false;
                    Console.Beep(700, 100);
                }
            } while (isNotError == false);

            do
            {
                Console.Write("Введите ваш период депозита в количестве дней вклада:");
                temp = Console.ReadLine();
                try
                {
                    DepPer = Convert.ToInt32(temp);
                    isNotError = true;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Вы ввели некорректный период, повторите ввод");
                    temp = Console.ReadLine();
                    isNotError = false;
                }
            } while (isNotError == false);

            Console.WriteLine("Вашы данные приняты");

            //Получение банковского % через ДСЧ
            double precent = 5.25 + rnd.NextDouble()*11.61;
            double result = Math.Round(precent, 2);
            Console.WriteLine("Ваш процент:" + " "+result);

            //Банковские рассчеты
            Vivod = result / (100 * 365) * summa;
            Vivod = Math.Round(Vivod, 2);
            Total = Vivod * DepPer;
            Total = Math.Round(Total, 2);
            Totalsumm = summa += Total;
            Totalsumm = Math.Round(Totalsumm, 2);

            //Вывод результатов
            Console.WriteLine("Доход одного дня:" + " " + Vivod);
            Console.WriteLine("Доход за весь Период:" + " " + Total);
            Console.WriteLine("Сумма в конце срока:" + " " + Totalsumm);

            //Остановить консоль
            Console.Write("Нажмите любую клавишу...");
            Console.ReadKey(); 
        }
    }
}
