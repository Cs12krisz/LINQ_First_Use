namespace LINQ_First_Use
{
    class Mobil : IComparable
    {
        public string Gyarto { get; set; }
        public string OS { get; set; }
        public int Ar { get; set; }

        public int Keszlet { get; set; }

        public int KeszletErtek { get; set; }

        public Mobil(string gyarto, string oS, int ar, int keszlet)
        {
            Gyarto = gyarto;
            OS = oS;
            Ar = ar;
            Keszlet = keszlet;
        }

        public int CompareTo(object? obj)
        {
            if ((obj as Mobil).Ar > this.Ar)
            {
                return -1;
            }
            else if ((obj as Mobil).Ar == this.Ar) 
            {
                return 0;
            }
            else 
            { 
                return 1;
            }
    }

        internal class Program
        {
            static void Main(string[] args)
            {
                List<Mobil> mobilok = new List<Mobil>()
            {
                new Mobil("Samsung", "Android", 850000, 10),
                new Mobil("Samsung", "Andorid", 150000, 3),
                new Mobil("Xiaomi", "Android", 380000, 9),
                new Mobil("Apple", "IOS", 380000, 5)

            };


                // Mennyibe kerüla a legolcsóbb mobil
                int legolcsobb = mobilok.Min(x => x.Ar);

                // Melyik mobilból van a legkevesebb db?
                int legkevesebb = mobilok.Min(x => x.Keszlet);

                Mobil valami = mobilok.Min(m => m);

                Mobil legOlcsobbMobil = mobilok.First(x => x.Ar == mobilok.Min(m => m.Ar));

                int darab = mobilok.Sum(x => x.Keszlet);

                int osszErtek = mobilok.Sum(x => x.Keszlet * x.Ar);

                List<Mobil> rendezett = mobilok.Order().ToList(); //Az Order függvény az Ár alapján növekvő az Icomparable megvalósítás miatt

                rendezett = mobilok.OrderBy(x => x.Keszlet).ToList();

                rendezett = mobilok.OrderByDescending(x => x.Gyarto).ToList();
            }
        }
    }
}
