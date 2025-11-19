using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factorio.Defines.Lamp
{
    public enum ColorMode
    {
        ColorMapping = 0,
        Components = 1,

        /// <summary>
        /// BGRA, Blue = least significant, Alpha = most significant
        /// </summary>
        PackedRGB = 2,
    }
}
