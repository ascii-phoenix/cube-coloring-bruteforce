using System;
using System.Collections.Generic;
using System.Text;

namespace kombinationen_berechnen
{
    public class SeitenOrientation
    {
        public int oben { get; private set; }
        public int rechts => (oben + 1) % 4;
        public int unten => (oben + 2) % 4;
        public int links => (oben + 3) % 4;

        public SeitenOrientation() => oben = 0;

        public void UhrzeigerSinn() => oben = (oben + 1) % 4;
        public void GegenUhrzeigerSinn() => oben = (oben + 3) % 4;
        public void SetzeIndex(int index) => oben = ((index % 4) + 4) % 4;
    }
}
