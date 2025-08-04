using System;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length != 1 || args[0] != "crypt" && args[0] != "decrypt") return;
        List<char> Abc = new List<char>() { ' ', '-', '_', '.', '$', '@', '(', ')', '{', '}', '%', '!', '?', '/', '\\', ',', ';', ':', '#', '\'', '\"', 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z', '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };
        Console.Write("Your text: ");
        string Text = Console.ReadLine()!.ToLower();
        Console.Write("Your key: ");
        string Key = Console.ReadLine()!;
        Console.WriteLine($"Your text: \x1b[33m{Text}\x1b[0m and Your Key: \x1b[33m{Key}\x1b[0m");
        List<char> Result = new List<char>();
        Dictionary<string, Dictionary<char, char>> Crypt = new Dictionary<string, Dictionary<char, char>>();
        if (args[0] == "crypt")
        {
            if (new FileInfo("./crypt.json").Length > 0)
                if (!System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, Dictionary<char, char>>>(File.ReadAllText("./crypt.json"))!.ContainsKey(Key))
                {
                    if (!Crypt.ContainsKey(Key)) Crypt[Key] = new Dictionary<char, char>();
                    Random random = new Random();
                    List<char> AbcCopy = new List<char>(Abc);
                    for (int index = AbcCopy.Count - 1; index > 0; index--)
                    {
                        int currentNumber = random.Next(0, index + 1);
                        char Letter = AbcCopy[currentNumber];
                        AbcCopy[currentNumber] = AbcCopy[index];
                        AbcCopy[index] = Letter;
                    }
                    for (int index = 0; index < AbcCopy.Count; index++)
                    {
                        Crypt[Key][Abc[index]] = AbcCopy[index];
                    }
                }
                else
                {
                    Crypt = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, Dictionary<char, char>>>(File.ReadAllText("./crypt.json"))!;
                }
            else
            {
                if (!Crypt.ContainsKey(Key)) Crypt[Key] = new Dictionary<char, char>();
                Random random = new Random();
                List<char> AbcCopy = new List<char>(Abc);
                for (int index = AbcCopy.Count - 1; index > 0; index--)
                {
                    int currentNumber = random.Next(0, index + 1);
                    char Letter = AbcCopy[currentNumber];
                    AbcCopy[currentNumber] = AbcCopy[index];
                    AbcCopy[index] = Letter;
                }
                for (int index = 0; index < AbcCopy.Count; index++)
                {
                    Crypt[Key][Abc[index]] = AbcCopy[index];
                }
            }
            foreach (var Letter in Text)
            {
                foreach (var Item in Crypt[Key])
                {
                    if (Letter != Item.Key) continue;
                    Result.Add(Item.Value);
                    break;
                }
            }
            string FileContent;
            if (new FileInfo("./crypt.json").Length > 0)
            {
                Dictionary<string, Dictionary<char, char>> CryptFile = new Dictionary<string, Dictionary<char, char>>();
                CryptFile = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, Dictionary<char, char>>>(File.ReadAllText("./crypt.json"))!;
                CryptFile[Key] = Crypt[Key];
                FileContent = System.Text.Json.JsonSerializer.Serialize(CryptFile);
            }
            else
            {
                FileContent = System.Text.Json.JsonSerializer.Serialize(Crypt);
            }
            File.WriteAllText("./crypt.json", FileContent);
            Console.WriteLine($"Your Text Crypted: \x1b[32m{String.Join("", Result)}\x1b[0m");
        }
        else if (args[0] == "decrypt")
        {
            if (new FileInfo("./crypt.json").Length > 0)
            {
                if (!System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, Dictionary<char, char>>>(File.ReadAllText("./crypt.json"))!.ContainsKey(Key))
                    return;
                Crypt = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, Dictionary<char, char>>>(File.ReadAllText("./crypt.json"))!;
            }
            foreach (var Letter in Text)
            {
                foreach (var Item in Crypt[Key])
                {
                    if (Letter != Item.Value) continue;
                    Result.Add(Item.Key);
                    break;
                }
            }
            Console.WriteLine($"Your Text DeCrypted: \x1b[32m{String.Join("", Result)}\x1b[0m");
        }
    }
}