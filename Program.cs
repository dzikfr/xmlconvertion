using System.Xml.Linq;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length < 1)
        {
            Console.Error.WriteLine("Usage: dotnet run <input.xml> [output.txt]");
            return;
        }

        string inputPath = args[0];
        string outputPath = args.Length > 1 ? args[1] : "newfile.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"❌ File {inputPath} tidak ditemukan.");
            return;
        }

        // Load XML
        XDocument doc = XDocument.Load(inputPath);

        List<string> result = new List<string>();

        void Walk(XElement element)
        {
            foreach (var node in element.Nodes())
            {
                if (node is XElement el)
                {
                    string name = el.Name.LocalName;

                    // Cari elemen teks (w:t)
                    if (name == "t")
                    {
                        result.Add(el.Value);
                    }

                    // Rekursif ke child
                    Walk(el);
                }
            }
        }

        if (doc.Root != null)
        {
            Walk(doc.Root);
        }

        File.WriteAllText(outputPath, string.Join(" ", result));
        Console.WriteLine($"✅ Teks berhasil disimpan di {outputPath}");
    }
}
