namespace Exam
{
    internal class Program
    {
        class word
        {
            public string text { get; set; }
            public List<string> translations { get; set; } = new List<string>();
        }

        class dictionary
        {
            public string name { get; set; }
            public List<word> words { get; set; } = new List<word>();

            public void addWord(string word, List<string> trans)
            {
                words.Add(new word { text = word, translations = trans });
            }

            public word find(string w)
            {
                foreach (var x in words)
                {
                    if (x.text == w)
                    {
                        return x;
                    }
                }

                return null;
            }

            public void changeWord(string oldW, string newW)
            {
                var w = find(oldW);
                if (w != null)
                    w.text = newW;
            }

            public void addTrans(string w, string t)
            {
                var word = find(w);
                if (word != null)
                    word.translations.Add(t);
                else
                    Console.WriteLine("word not found");
            }

            public void changeTrans(string w, List<string> newT)
            {
                var word = find(w);
                if (word != null)
                    word.translations = newT;
            }

            public void deleteWord(string w)
            {
                words.RemoveAll(x => x.text == w);
            }






            public void deleteTrans(string w, string t)
            {
                var word = find(w);
                if (word != null)
                {
                    if (word.translations.Count > 1)
                        word.translations.Remove(t);
                    else
                        Console.WriteLine("cannt delete last one");
                }
            }
            public void search(string w)
            {
                var word = find(w);
                if (word == null)
                {
                    Console.WriteLine("not  found");
                    return;
                }

                Console.WriteLine(word.text + ": " + string.Join(", ", word.translations));
            }

            public void save(string path)
            {
                using (StreamWriter sw = new StreamWriter(path))
                {
                    foreach (var w in words)
                        sw.WriteLine(w.text + "|" + string.Join(",", w.translations));
                }
            }




            public void export(string w, string path)
            {
                var word = find(w);
                if (word != null)
                    File.WriteAllText(path, word.text + " : " + string.Join(", ", word.translations));
            }
        }

        static void Main(string[] args)
        {
            dictionary dict = new dictionary();
            dict.name = "eng-rus";

            while (true)
            {
                Console.WriteLine("1 add word\n2 add trans\n3 change word\n4 change trans\n5 delete word\n6 delete trans\n7 search\n8 save\n9 export\n0 exit");

                int c = int.Parse(Console.ReadLine());

                if (c == 0)
                    break;

                switch (c)
                {
                    case 1:
                        Console.Write("word: ");
                        string w = Console.ReadLine();

                        Console.Write("translations: ");
                        var t = Console.ReadLine().Split(',').ToList();

                        dict.addWord(w, t);
                        break;
                    case 2:
                        Console.Write("word: ");
                        string w1 = Console.ReadLine();
                        Console.Write("translation: ");
                        string t1 = Console.ReadLine();

                        dict.addTrans(w1, t1);
                        break;

                    case 3:
                        Console.Write("old: ");
                        string o = Console.ReadLine();
                        Console.Write("new: ");
                        string n = Console.ReadLine();

                        dict.changeWord(o, n);
                        break;








                    case 4:
                        Console.Write("word: ");
                        string ww = Console.ReadLine();

                        Console.Write("new trans: ");
                        var nt = Console.ReadLine().Split(',').ToList();

                        dict.changeTrans(ww, nt);
                        break;

                    case 5:
                        Console.Write("word: ");
                        dict.deleteWord(Console.ReadLine());
                        break;
                    case 6:
                        Console.Write("word: ");
                        string wd = Console.ReadLine();
                        Console.Write("trans: ");
                        string tr = Console.ReadLine();

                        dict.deleteTrans(wd, tr);
                        break;




                    case 7:
                        Console.Write("search: ");
                        dict.search(Console.ReadLine());
                        break;

                    case 8:
                        dict.save("dict.txt");
                        Console.WriteLine("saved");
                        break;

                    case 9:
                        Console.Write("word: ");
                        dict.export(Console.ReadLine(), "out.txt");
                        break;
                }
            }
        }
    }
}