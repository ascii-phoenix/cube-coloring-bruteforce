using System;
using System.Collections.Generic;
using System.Text;

namespace kombinationen_berechnen
{
    public class Würfelseite
    {
        public int WürfelseiteIndex;
        public SeitenOrientation Orientation;

        public Würfelseite(int Index)
        {
            WürfelseiteIndex = Index;
        }
        public Würfelseite Klon()
        {
            var kopie = new Würfelseite(WürfelseiteIndex);
            kopie.Orientation = new SeitenOrientation();
            kopie.Orientation.SetzeIndex(Orientation.oben);
            return kopie;
        }
    }
}
