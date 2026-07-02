using System;
using System.Collections.Generic;
using System.Linq;

namespace kombinationen_berechnen
{
    class Program
    {
        static void Main(string[] args)
        {

            var rotationen = AlleRotationenErmitteln();
            Console.WriteLine($"Anzahl gefundener Rotationen: {rotationen.Count}");

            var vertreterZuOrbit = new Dictionary<int, List<int>>();

            for (int maske = 0; maske < 64; maske++)
            {
                int kanonisch = Kanonisch(maske, rotationen);
                if (!vertreterZuOrbit.ContainsKey(kanonisch))
                    vertreterZuOrbit[kanonisch] = new List<int>();
                vertreterZuOrbit[kanonisch].Add(maske);
            }

            Console.WriteLine($"Anzahl eindeutiger Anmal-Kombinationen (unter Rotation): {vertreterZuOrbit.Count}");
            Console.WriteLine();

            foreach (var kv in vertreterZuOrbit.OrderBy(k => AnzahlBits(k.Key)))
            {
                Console.WriteLine($"Kanonisch: {AlsBinär(kv.Key)}  " +
                                   $"({kv.Value.Count} äquivalente Maske(n): {string.Join(", ", kv.Value.Select(AlsBinär))})");
            }
        }

        static List<int[]> AlleRotationenErmitteln()
        {
            var züge = new Action<Würfel>[]
            {
                w => w.KippeVorne(),
                w => w.KippeHinten(),
                w => w.KippeRechts(),
                w => w.KippeLinks(),
                w => w.DreheUhrzeigersinn(),
                w => w.DreheGegenUhrzeigersinn(),
            };

            var start = new Würfel();
            var besuchtePermutationen = new Dictionary<string, int[]>();

            void Registrieren(Würfel w)
            {
                var perm = w.Seiten.Select(s => s.WürfelseiteIndex).ToArray();
                var key = string.Join(",", perm);
                besuchtePermutationen[key] = perm;
            }

            Registrieren(start);

            var queue = new Queue<Würfel>();
            queue.Enqueue(start);

            while (queue.Count > 0)
            {
                var aktuell = queue.Dequeue();
                foreach (var zug in züge)
                {
                    var nächster = aktuell.Klon();
                    zug(nächster);
                    var perm = nächster.Seiten.Select(s => s.WürfelseiteIndex).ToArray();
                    var key = string.Join(",", perm);

                    if (!besuchtePermutationen.ContainsKey(key))
                    {
                        besuchtePermutationen[key] = perm;
                        queue.Enqueue(nächster);
                    }
                }
            }

            return besuchtePermutationen.Values.ToList();
        }

        static int PermutiereMaske(int maske, int[] perm)
        {
            int neu = 0;
            for (int pos = 0; pos < 6; pos++)
            {
                bool angemalt = (maske & (1 << perm[pos])) != 0;
                if (angemalt) neu |= (1 << pos);
            }
            return neu;
        }

        static int Kanonisch(int maske, List<int[]> rotationen)
        {
            int minimum = maske;
            foreach (var perm in rotationen)
            {
                int variante = PermutiereMaske(maske, perm);
                if (variante < minimum) minimum = variante;
            }
            return minimum;
        }

        static int AnzahlBits(int n)
        {
            int c = 0;
            while (n != 0) { c += n & 1; n >>= 1; }
            return c;
        }

        static string AlsBinär(int n) => Convert.ToString(n, 2).PadLeft(6, '0');
    }
}