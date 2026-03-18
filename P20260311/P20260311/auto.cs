using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P20260311
{
    internal class auto
    {
        int id;
        string marka;
        string tipus;
        string szin;
        int ar;
        int evjarat;

        public auto(int id, string marka, string tipus, string szin, int ar, int evjarat)
        {
            this.Id = id;
            this.Marka = marka;
            this.Tipus = tipus;
            this.Szin = szin;
            this.Ar = ar;
            this.Evjarat = evjarat;
        }

        public int Id { get => id; set => id = value; }
        public string Marka { get => marka; set => marka = value; }
        public string Tipus { get => tipus; set => tipus = value; }
        public string Szin { get => szin; set => szin = value; }
        public int Ar { get => ar; set => ar = value; }
        public int Evjarat { get => evjarat; set => evjarat = value; }


        public static List<auto> feltolt(string fnev)
        {
            List<auto> autoLista = new List<auto>();

            string[] sorok = File.ReadAllLines(fnev);

            for (int i = 1; i < sorok.Length; i++)
            {
                string[] mezok = sorok[i].Split(',');
                auto a = 
            }

            return autoLista;
        }

    }

    
}
