using System.Text;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("1.сортувальник папки");
Console.WriteLine("2.аналізатор тексту");
Console.Write("Оберіть варіант: ");
string choice = Console.ReadLine();

//сортувальник папки
if (choice == "1")
{
    Console.Write("введіть шлях до папки: ");
    string folderPath = Console.ReadLine();

    if (Directory.Exists(folderPath))
    {
        string[] files = Directory.GetFiles(folderPath);
        string[] report = new string[files.Length + 2];
        int linePos = 0;

        report[linePos] = "звіт для папки: " + folderPath;
        linePos = linePos + 1;

        int movedCount = 0;

        for (int i = 0; i < files.Length; i++)
        {
            string fullFile = files[i];
            string fileName = Path.GetFileName(fullFile);

            if (fileName != "report.txt")
            {
                string ext = Path.GetExtension(fullFile).ToLower();
                string subFolder = "Other";

                if (ext == ".jpg" || ext == ".png" || ext == ".gif")
                {
                    subFolder = "Images";
                }
                else if (ext == ".txt" || ext == ".doc" || ext == ".docx" || ext == ".pdf")
                {
                    subFolder = "Documents";
                }
                else if (ext == ".mp3" || ext == ".wav")
                {
                    subFolder = "Music";
                }
                else if (ext == ".mp4" || ext == ".avi")
                {
                    subFolder = "Videos";
                }

                string newFolder = Path.Combine(folderPath, subFolder);
                Directory.CreateDirectory(newFolder);

                string newFile = Path.Combine(newFolder, fileName);
                string nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);

                int n = 1;
                while (File.Exists(newFile))
                {
                    newFile = Path.Combine(newFolder, nameWithoutExt + "_" + n + ext);
                    n = n + 1;
                }

                File.Move(fullFile, newFile);
                movedCount = movedCount + 1;

                report[linePos] = fileName + " -> " + subFolder + "/" + Path.GetFileName(newFile);
                linePos = linePos + 1;
            }
        }

        report[linePos] = "Переміщено файлів: " + movedCount;
        linePos = linePos + 1;

        File.WriteAllLines(Path.Combine(folderPath, "report.txt"), report, Encoding.UTF8);
        Console.WriteLine("Готово! Переміщено файлів: " + movedCount);
    }
    else
    {
        Console.WriteLine("Такої папки немає.");
    }
}
//аналізатор тексту


else if (choice == "2")
{
    Console.Write("Введіть шлях до файлу: ");
    string filePath = Console.ReadLine();

    if (File.Exists(filePath))
    {
        int lines = 0;
        int wordsTotal = 0;
        int sentences = 0;

        string[] words = new string[5000];
        int[] counts = new int[5000];
        int uniqueWords = 0;

        char[] separators = { ' ', ',', '.', '!', '?', ';', ':', '-', '\n', '\r', '\t' };

        StreamReader reader = new StreamReader(filePath, Encoding.UTF8);
        string line = reader.ReadLine();

        while (line != null)
        {
            lines = lines + 1;

            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] == '.' || line[i] == '!' || line[i] == '?')
                {
                    sentences = sentences + 1;
                }
            }

            string[] parts = line.ToLower().Split(separators, StringSplitOptions.RemoveEmptyEntries);
            wordsTotal = wordsTotal + parts.Length;

            for (int i = 0; i < parts.Length; i++)
            {
                string currentWord = parts[i];
                int found = -1;

                for (int j = 0; j < uniqueWords; j++)
                {
                    if (words[j] == currentWord)
                    {
                        found = j;
                    }
                }

                if (found != -1)
                {
                    counts[found] = counts[found] + 1;
                }
                else
                {
                    words[uniqueWords] = currentWord;
                    counts[uniqueWords] = 1;
                    uniqueWords = uniqueWords + 1;
                }
            }

            line = reader.ReadLine();
        }

        reader.Close();

        //сортуємо слова від найбільшого до наймешого
        for (int i = 0; i < uniqueWords; i++)
        {
            for (int j = i + 1; j < uniqueWords; j++)
            {
                if (counts[j] > counts[i])
                {
                    int tempCount = counts[i];
                    counts[i] = counts[j];
                    counts[j] = tempCount;

                    string tempWord = words[i];
                    words[i] = words[j];
                    words[j] = tempWord;
                }
            }
        }

        int topLimit = 10;
        if (uniqueWords < 10)
        {
            topLimit = uniqueWords;
        }

        string[] result = new string[topLimit + 5];
        int r = 0;

        result[r] = "файл: " + Path.GetFileName(filePath);
        r = r + 1;
        result[r] = "рядків: " + lines;
        r = r + 1;
        result[r] = "слів: " + wordsTotal;
        r = r + 1;
        result[r] = "речень: " + sentences;
        r = r + 1;
        result[r] = "Топ 10 слів:";
        r = r + 1;

        for (int i = 0; i < topLimit; i++)
        {
            result[r] = (i + 1) + ". " + words[i] + " - " + counts[i];
            r = r + 1;
        }

        string folder = Path.GetDirectoryName(filePath);
        string name = Path.GetFileNameWithoutExtension(filePath);
        string statsPath = Path.Combine(folder, name + "_stats.txt");

        File.WriteAllLines(statsPath, result, Encoding.UTF8);
        Console.WriteLine("Збережено в: " + statsPath);
    }
    else
    {
        Console.WriteLine("такого файлу немає");
    }
}
else
{
    Console.WriteLine("невірний вибір");
}