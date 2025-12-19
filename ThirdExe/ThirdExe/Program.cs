using System.Text.RegularExpressions;

namespace ThirdExe
{
    internal class Program
    {
        private static readonly Dictionary<string, string> logLevelMapping = new Dictionary<string, string>
        {
        {"INFORMATION", "INFO"},
        {"WARNING", "WARN"},
        {"ERROR", "ERROR"},
        {"DEBUG", "DEBUG"},
        {"INFO", "INFO"},
        {"WARN", "WARN"},
        {"ERROR", "ERROR"},
        {"DEBUG", "DEBUG"}
        };

        static void Main(string[] args)
        {
            string inputFilePath = "input.log"; // Путь к входному файлу
            string outputFilePath = "output.log"; // Путь к выходному файлу
            string problemsFilePath = "problems.txt"; // Путь к файлу с проблемами

            var validLogs = new List<string>();
            var problemLogs = new List<string>();

            foreach (var line in File.ReadLines(inputFilePath))
            {
                string processedLine = ProcessLogLine(line);
                if (processedLine != null)
                {
                    validLogs.Add(processedLine);
                }
                else
                {
                    problemLogs.Add(line);
                }
            }

            File.WriteAllLines(outputFilePath, validLogs);
            File.WriteAllLines(problemsFilePath, problemLogs);
        }

        private static string ProcessLogLine(string line)
        {
            if (line.StartsWith("10.") && line.Contains("INFORMATION")) // Формат 1
            {
                return ProcessFormat1(line);
            }
            else if (line.Contains("|")) // Формат 2
            {
                return ProcessFormat2(line);
            }

            return null; // Невалидная запись
        }

        private static string ProcessFormat1(string line)
        {
            var match = Regex.Match(line, @"(?<date>\d{2}\.\d{2}\.\d{4}) (?<time>\d{2}:\d{2}:\d{2}\.\d{3}) (?<level>INFORMATION|WARNING|ERROR|DEBUG) (?<message>.+)");

            if (match.Success)
            {
                string date = match.Groups["date"].Value;
                string time = match.Groups["time"].Value;
                string level = logLevelMapping[match.Groups["level"].Value];
                string message = match.Groups["message"].Value;

                // Преобразование даты в нужный формат
                var dateParts = date.Split('.');
                string formattedDate = $"{dateParts[2]}-{dateParts[1]}-{dateParts[0]}"; // DD-MM-YYYY

                return $"{formattedDate}\n{time}\t{level}\tDEFAULT\n{message}";
            }

            return null; // Невалидная запись
        }

        private static string ProcessFormat2(string line)
        {
            var match = Regex.Match(line, @"(?<date>\d{4}-\d{2}-\d{2}) (?<time>\d{2}:\d{2}:\d{2}\.\d{4})\| (?<level>INFO|WARN|ERROR|DEBUG)\|\d+\|(?<method>[^|]+)\| (?<message>.+)");

            if (match.Success)
            {
                string date = match.Groups["date"].Value;
                string time = match.Groups["time"].Value;
                string level = logLevelMapping[match.Groups["level"].Value];
                string method = match.Groups["method"].Value;
                string message = match.Groups["message"].Value.Trim();

                return $"{date}\n{time}\t{level}\t{method}\n{message}";
            }

            return null; // Невалидная запись
        }
    }
}
