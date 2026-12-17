
using System;
using System.IO;
using System.Globalization;

namespace ExceptionsLab
{
    public class Task1
    {
        public static void Run()
        {
            long sum = 0;
            int count = 0;

            try
            {
                using (StreamWriter noFile = new StreamWriter("no_file.txt", false))
                using (StreamWriter badData = new StreamWriter("bad_data.txt", false))
                using (StreamWriter overflow = new StreamWriter("overflow.txt", false))
                {
                    for (int i = 10; i <= 29; i++)
                    {
                        string fileName = i + ".txt";

                        string filePath = Path.Combine(
                            AppDomain.CurrentDomain.BaseDirectory,
                            "Input",
                            fileName
                        );

                        try
                        {
                            using (StreamReader reader = File.OpenText(filePath))
                            {
                                try
                                {
                                    string content = reader.ReadToEnd();

                                    string[] numbers = content.Split(
                                        new char[] { ' ', '\n', '\r', '\t' },
                                        StringSplitOptions.RemoveEmptyEntries
                                    );

                                    int a = int.Parse(
                                        numbers[0],
                                        NumberStyles.Integer,
                                        CultureInfo.InvariantCulture
                                    );

                                    int b = int.Parse(
                                        numbers[1],
                                        NumberStyles.Integer,
                                        CultureInfo.InvariantCulture
                                    );

                                    try
                                    {
                                        int product = checked(a * b);

                                        sum += product;
                                        count++;
                                    }
                                    catch (OverflowException)
                                    {
                                        overflow.WriteLine(fileName);
                                    }
                                }
                                catch (FormatException)
                                {
                                    badData.WriteLine(fileName);
                                }
                                catch (OverflowException)
                                {
                                    badData.WriteLine(fileName);
                                }
                                catch (ArgumentNullException)
                                {
                                    badData.WriteLine(fileName);
                                }
                                catch (IndexOutOfRangeException)
                                {
                                    badData.WriteLine(fileName);
                                }
                            }
                        }
                        catch (FileNotFoundException)
                        {
                            noFile.WriteLine(fileName);
                        }
                        catch (DirectoryNotFoundException)
                        {
                            noFile.WriteLine(fileName);
                        }
                    }
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine("Помилка роботи з файлами: " + ex.Message);
                return;
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("Немає доступу до файлів: " + ex.Message);
                return;
            }

            Console.WriteLine("Сума добутків: " + sum);
            Console.WriteLine("Кількість успішних добутків: " + count);

            try
            {
                Console.WriteLine("Середнє арифметичне: " + (sum / (double)count));
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Немає успішно оброблених файлів.");
            }
        }
    }
}
