namespace SecondExe
{




    internal class Program
    {
        /*Есть "сервер" в виде статического класса.
    У него есть переменная count (тип int) и два метода, которые позволяют эту переменную
     читать и писать: GetCount() и AddToCount(int value).
    К классу–"серверу" параллельно обращаются множество клиентов, которые в основном
     читают, но некоторые добавляют значение к count.
    Нужно реализовать статический класс с методами GetCount / AddToCount так, чтобы:

     читатели могли читать параллельно, не блокируя друг друга;

     писатели писали только последовательно и никогда одновременно;

     пока писатели добавляют и пишут, читатели должны ждать окончания записи.*/
        static void Main(string[] args)
        {
            // Чтение
            Thread reader1 = new Thread(() => Console.WriteLine(Server.GetCount()));
            Thread reader2 = new Thread(() => Console.WriteLine(Server.GetCount()));

            // Запись
            Thread writer = new Thread(() => Server.AddToCount(10));

            reader1.Start();
            reader2.Start();
            writer.Start();

            reader1.Join();
            reader2.Join();
            writer.Join();
        }
    }
}
