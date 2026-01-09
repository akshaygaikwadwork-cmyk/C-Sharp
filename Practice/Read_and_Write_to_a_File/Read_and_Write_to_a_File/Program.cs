string filePath = "G:\\data.txt";

//while (true)
//{
//    Console.Write("Enter command (write/append/read/clean/exit): ");
//    string command = Console.ReadLine()?.Trim().ToLower();

//    switch (command)
//    {
//        case "write":
//            Console.Write("Enter content to write (overwrite file): ");
//            string writeContent = Console.ReadLine();
//            File.WriteAllText(filePath, writeContent); // no newline
//            Console.WriteLine("Output: Data written (file overwritten).");
//            break;

//        case "append":
//            Console.Write("Enter content to append: ");
//            string appendContent = Console.ReadLine();

//            // Add space before appending only if file already has content
//            if (File.Exists(filePath) && new FileInfo(filePath).Length > 0)
//                File.AppendAllText(filePath, " " + appendContent);
//            else
//                File.AppendAllText(filePath, appendContent);

//            Console.WriteLine("Output: Data appended.");
//            break;

//        case "read":
//            if (File.Exists(filePath))
//            {
//                string data = File.ReadAllText(filePath);
//                if (string.IsNullOrWhiteSpace(data))
//                    Console.WriteLine("Output: File is empty.");
//                else
//                    Console.WriteLine("Output: " + data);
//            }
//            else
//            {
//                Console.WriteLine("Output: File not found.");
//            }
//            break;

//        case "clean":
//            File.WriteAllText(filePath, string.Empty);
//            Console.WriteLine("Output: File content cleared.");
//            break;

//        case "exit":
//            return;

//        default:
//            Console.WriteLine("Output: Invalid command.");
//            break;
//    }
//}

// Following code using StreamReader and StreamWriter

while (true)
{
    Console.Write("Enter command (write/append/read/clean/exit): ");
    string command = Console.ReadLine()?.Trim().ToLower();

    switch (command)
    {
        case "write":
            Console.Write("Enter content to write (overwrite): ");
            string writeContent = Console.ReadLine();

            using (StreamWriter writer = new StreamWriter(filePath, false)) // false = overwrite
            {
                writer.Write(writeContent);
            }

            Console.WriteLine("Output: Data written (file overwritten).");
            break;

        case "append":
            Console.Write("Enter content to append: ");
            string appendContent = Console.ReadLine();

            // Check if file has content to decide if we need to add a space
            bool addSpace = File.Exists(filePath) && new FileInfo(filePath).Length > 0;

            using (StreamWriter writer = new StreamWriter(filePath, true)) // true = append
            {
                if (addSpace)
                    writer.Write(" ");
                writer.Write(appendContent);
            }

            Console.WriteLine("Output: Data appended.");
            break;

        case "read":
            if (File.Exists(filePath))
            {
                using (StreamReader reader = new StreamReader(filePath))
                {
                    string content = reader.ReadToEnd();
                    if (string.IsNullOrWhiteSpace(content))
                        Console.WriteLine("Output: File is empty.");
                    else
                        Console.WriteLine("Output: " + content);
                }
            }
            else
            {
                Console.WriteLine("Output: File not found.");
            }
            break;

        case "clean":
            using (StreamWriter writer = new StreamWriter(filePath, false)) // overwrite with empty string
            {
                writer.Write(string.Empty);
            }

            Console.WriteLine("Output: File content cleared.");
            break;

        case "exit":
            return;

        default:
            Console.WriteLine("Output: Invalid command.");
            break;
    }
}