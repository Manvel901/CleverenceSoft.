using System.Text;

namespace FirstExe
{

   
    internal class Program
    {
        /*Дана строка, содержащая n маленьких букв латинского алфавита. Требуется реализовать
алгоритм компрессии этой строки, замещающий группы последовательно идущих
одинаковых букв формой "sc" (где "s" – символ, "с" – количество букв в группе), а также
алгоритм декомпрессии, возвращающий исходную строку по сжатой.
Если буква в группе всего одна – количество в сжатой строке не указываем, а пишем её
как есть.
Пример:
Исходная строка: aaabbcccdde
Сжатая строка: a3b2c3d2e*/


        public static string CompresiveString(string msg)
        {
            /*Проверка строки на наличие символов*/
            if (string.IsNullOrEmpty(msg))
            {
                return "Сообщение пустое";
            }
            /*Создание StringBuilder для храниения строчки , так как мы будем много раз добавлять символы */
            StringBuilder compressed = new StringBuilder();
            int count = 1;

            /*Перебтрание элементов по строке*/
            for (int i = 1; i < msg.Length; i++)
            {
                
                if (msg[i] == msg[i - 1])
                {
                    count++;
                }
                else
                {
                    compressed.Append(msg[i]);
                    if (count>1)
                    {
                        compressed.Append(count);
                        
                    }
                    count = 1;
                }
            }

            //Добавили послдений элемент.
            compressed.Append(msg[msg.Length - 1]);
            if (count > 1)
            {
                compressed.Append(count);
            }
            return compressed.ToString();
        }


        public static string DeCompresiveString(string Demsg)
        {
            /*Проверка строки на наличие символов*/
            if (string.IsNullOrEmpty(Demsg))
            {
                return "Сообщение пустое";
            }

            StringBuilder decompressed = new StringBuilder();
            int i = 0;

            while (i<Demsg.Length)
            {
                char c = Demsg[i];
                i++;
                string countStr= String.Empty;

                while (i<Demsg.Length && Char.IsDigit(Demsg[i]))
                {
                    countStr.Append(Demsg[i]);
                    i++;
                }

                if (!String.IsNullOrEmpty(countStr))
                {
                    int count = int.Parse(countStr);
                    decompressed.Append(new string(c, count));
                }

                else
                {
                    decompressed.Append(Demsg[i]);
                }
            }
            return decompressed.ToString();
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Введите строчку: ");
            var msg= Console.ReadLine();


            Console.Write("CompresiveString: ");
            string resultsCompresive =  CompresiveString(msg);
            Console.WriteLine(resultsCompresive);


            Console.WriteLine();

            Console.Write("DecompresiveString: ");
            string resultsDecompresive = DeCompresiveString(resultsCompresive);
            Console.WriteLine(resultsDecompresive);



        }
    }
}
