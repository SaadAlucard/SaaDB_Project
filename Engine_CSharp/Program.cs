using System;
using System.IO;
using System.Text;
using System.Globalization;

namespace SaadDB.Engine {
    class Program {
        private const int RecordSize = 78;
        private static string dbPath = "./database.bin"; 

        static void Main(string[] args) {
            if (args.Length == 0) return;
            string action = args[0].ToUpper();
            try {
                switch(action) {
                    case "INSERT":
                        if (Exists(int.Parse(args[1]))) { Console.WriteLine("ERR_ID_EXISTS"); return; }
                        Save(args, false); break;
                    case "LIST": ListAll(); break;
                    case "DELETE": Delete(int.Parse(args[1])); break;
                    case "UPDATE":
                        if (!Exists(int.Parse(args[1]))) { Console.WriteLine("ERR_NOT_FOUND"); return; }
                        Delete(int.Parse(args[1])); Save(args, true); break;
                }
            } catch (Exception e) { Console.WriteLine("ERROR: " + e.Message); }
        }

        static bool Exists(int id) {
            if (!File.Exists(dbPath)) return false;
            using var r = new BinaryReader(File.Open(dbPath, FileMode.Open));
            while (r.BaseStream.Position < r.BaseStream.Length) {
                if (r.ReadInt32() == id) return true;
                r.BaseStream.Seek(RecordSize - 4, SeekOrigin.Current);
            }
            return false;
        }

        static void Save(string[] a, bool isUpdate) {
            // Lecture format JJ-MM-AAAA
            DateTime dt = DateTime.ParseExact(a[4], "dd-MM-yyyy", CultureInfo.InvariantCulture);
            int age = DateTime.Now.Year - dt.Year;
            using var w = new BinaryWriter(File.Open(dbPath, FileMode.Append));
            w.Write(int.Parse(a[1])); 
            w.Write(Format(a[2], 20)); w.Write(Format(a[3], 20)); 
            w.Write(Format(a[4], 10)); w.Write(age); w.Write(Format(a[5], 20)); 
            Console.WriteLine(isUpdate ? "UPDATE_SUCCESS" : "INSERT_SUCCESS");
        }

        static void Delete(int id) {
            string temp = dbPath + ".tmp";
            using (var r = new BinaryReader(File.Open(dbPath, FileMode.Open)))
            using (var w = new BinaryWriter(File.Open(temp, FileMode.Create))) {
                while (r.BaseStream.Position < r.BaseStream.Length) {
                    byte[] record = r.ReadBytes(RecordSize);
                    if (BitConverter.ToInt32(record, 0) != id) w.Write(record);
                }
            }
            File.Delete(dbPath); File.Move(temp, dbPath);
            Console.WriteLine("DELETE_SUCCESS");
        }

        static void ListAll() {
            if (!File.Exists(dbPath)) return;
            using var r = new BinaryReader(File.Open(dbPath, FileMode.Open));
            while (r.BaseStream.Position < r.BaseStream.Length) {
                int id = r.ReadInt32();
                string ln = Encoding.UTF8.GetString(r.ReadBytes(20)).Trim();
                string fn = Encoding.UTF8.GetString(r.ReadBytes(20)).Trim();
                string d = Encoding.UTF8.GetString(r.ReadBytes(10)).Trim();
                int age = r.ReadInt32();
                string st = Encoding.UTF8.GetString(r.ReadBytes(20)).Trim();
                Console.WriteLine($"{id}|{ln}|{fn}|{d}|{age}|{st}");
            }
        }

        static byte[] Format(string s, int size) {
            byte[] b = new byte[size];
            Encoding.UTF8.GetBytes(s.PadRight(size)).CopyTo(b, 0);
            return b;
        }
    }
}