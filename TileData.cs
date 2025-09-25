using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace saper
{
    internal struct TileData(int[] coordinates)
    {
        private readonly int[] coordinates = coordinates;
        public readonly int TileValue { get; }
    }
}
