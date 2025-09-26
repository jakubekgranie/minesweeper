using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace saper
{
    internal struct TileData(int[] Coordinates, int Skin)
    {
        public readonly int[] Coordinates = Coordinates;
        public int Skin = Skin,
                   Value = -1;
        public bool Flagged = false;
    }

}
