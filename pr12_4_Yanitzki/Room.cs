using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr12_4_Yanitzki
{
    class Room
    {
        public double Length { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public int WindowsCount { get; set; }
        public double WindowHeight { get; set; }
        public double WindowWidth { get; set; }

        public Room(double l, double w, double h, int winCount, double winH, double winW)
        {
            Length = l;
            Width = w;
            Height = h;
            WindowsCount = winCount;
            WindowHeight = winH;
            WindowWidth = winW;
        }

        public double GetArea()
        {
            return Length * Width;
        }

        public double GetVolume()
        {
            return GetArea() * Height;
        }

        public int GetWallpaperRolls(double rollLength)
        {
            double wallArea = 2 * (Length + Width) * Height;
            double windowsArea = WindowsCount * WindowWidth * WindowHeight;
            double clearArea = wallArea - windowsArea;
            double rollArea = rollLength * 1.06;
            return (int)Math.Ceiling(clearArea / rollArea);
        }
    }
}

