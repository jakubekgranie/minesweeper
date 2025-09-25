using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace saper
{
    internal readonly struct TileData(int[] Coordinates)
    {
        public readonly int[] Coordinates = Coordinates;
        public readonly int TileValue { get; }
    }
}
