using System;

namespace kombinationen_berechnen
{
    public class Würfel
    {
        public const int OBEN = 0, UNTEN = 1, VORNE = 2, HINTEN = 3, LINKS = 4, RECHTS = 5;

        public Würfelseite[] Seiten;

        static readonly (int x, int y, int z)[] Normal = new (int, int, int)[6];
        static readonly (int x, int y, int z)[] RefUp = new (int, int, int)[6];

        static Würfel()
        {
            Normal[OBEN] = (0, 1, 0);
            Normal[UNTEN] = (0, -1, 0);
            Normal[VORNE] = (0, 0, 1);
            Normal[HINTEN] = (0, 0, -1);
            Normal[LINKS] = (-1, 0, 0);
            Normal[RECHTS] = (1, 0, 0);

            // Referenz-"oben"-Richtung (Orientation-Index 0) jeder Seite
            RefUp[OBEN] = Normal[HINTEN];
            RefUp[UNTEN] = Normal[VORNE];
            RefUp[VORNE] = Normal[OBEN];
            RefUp[HINTEN] = Normal[OBEN];
            RefUp[LINKS] = Normal[OBEN];
            RefUp[RECHTS] = Normal[OBEN];
        }

        static (int, int, int) Cross((int x, int y, int z) a, (int x, int y, int z) b)
            => (a.y * b.z - a.z * b.y, a.z * b.x - a.x * b.z, a.x * b.y - a.y * b.x);
        static (int, int, int) Neg((int x, int y, int z) a) => (-a.x, -a.y, -a.z);

        // 4 Nachbarrichtungen einer Position im Uhrzeigersinn: [oben, rechts, unten, links]
        static (int, int, int)[] NeighborDirs(int pos)
        {
            var up = RefUp[pos];
            var right = Cross(up, Normal[pos]);
            return new[] { up, right, Neg(up), Neg(right) };
        }

        static int PositionVonNormal((int, int, int) n)
        {
            for (int i = 0; i < 6; i++) if (Normal[i] == n) return i;
            throw new ArgumentException("Ungültiger Normalenvektor");
        }

        public Würfel()
        {
            Seiten = new Würfelseite[6];
            for (int i = 0; i < 6; i++)
                Seiten[i] = new Würfelseite(i) { Orientation = new SeitenOrientation() };
        }

        // Wendet eine 90°-Rotationsmatrix auf Positionen UND Orientierungen an
        void Rotiere(Func<(int x, int y, int z), (int x, int y, int z)> rot)
        {
            var neu = new Würfelseite[6];
            for (int pos = 0; pos < 6; pos++)
            {
                var seite = Seiten[pos];
                int alterIndex = seite.Orientation.oben;

                int neuePos = PositionVonNormal(rot(Normal[pos]));

                var altesUpVector = NeighborDirs(pos)[alterIndex];
                var neuesUpVector = rot(altesUpVector);
                int neuerIndex = Array.IndexOf(NeighborDirs(neuePos), neuesUpVector);

                seite.Orientation.SetzeIndex(neuerIndex);
                neu[neuePos] = seite;
            }
            Seiten = neu;
        }

        public void KippeVorne() => Rotiere(v => (v.x, -v.z, v.y));
        public void KippeHinten() => Rotiere(v => (v.x, v.z, -v.y));
        public void KippeRechts() => Rotiere(v => (-v.y, v.x, v.z));
        public void KippeLinks() => Rotiere(v => (v.y, -v.x, v.z));
        public void DreheUhrzeigersinn() => Rotiere(v => (v.z, v.y, -v.x));
        public void DreheGegenUhrzeigersinn() => Rotiere(v => (-v.z, v.y, v.x));
        public Würfel Klon()
        {
            var kopie = new Würfel();
            for (int i = 0; i < 6; i++)
                kopie.Seiten[i] = Seiten[i].Klon();
            return kopie;
        }

        public string ZustandsKey()
        {
            var teile = new string[6];
            for (int i = 0; i < 6; i++)
                teile[i] = $"{Seiten[i].WürfelseiteIndex}:{Seiten[i].Orientation.oben}";
            return string.Join("|", teile);
        }
    }
}