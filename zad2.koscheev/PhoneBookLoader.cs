using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;

namespace zad2.koscheev
{
    class PhoneBookLoader
    {
        //загрузка из файла
        public static void Load(PhoneBook pb, string fn)
        {
            if (pb == null) throw new Exception("телефонная книга не создана");
            if (fn == "" || fn == null) throw new Exception("имя файла не указано");
            if (!File.Exists(fn)) throw new Exception("файл не найден");
            pb.Clear();
            string[] linew = File.ReadAllLines(fn, Encoding.UTF8);
            foreach (string line in linew)
            {
                if (line == "" || line == null) continue;
                string[] parts = line.Split(';');
                if (parts.Length >= 2)
                {
                    string name = parts[0].Trim();
                    string phone = parts[1].Trim();
                    if (name != "" && phone != "")
                    {
                        pb.AC(name, phone);
                    }
                }
            }
        }
        //сохранение в файл
        public static void Save(PhoneBook pb, string fn)
        {
            if (pb == null) throw new Exception("телефонная книга не создана");
            if (fn == null || fn == "") throw new Exception("имя файла не указано");
            List<string> lines = new List<string>();
            foreach (Contact cons in pb.GAL())
            {
                string line = cons.Name + ";" + cons.Phone;
                lines.Add(line);
            }
            File.WriteAllLines(fn, lines, Encoding.UTF8);
        }
    }
}
