using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pmp_09
{
    public class Position
    {
        int x;
        int y;

        public Position(int x, int y)
        {   
            this.X = x;
            this.Y = y;
        }

        public int X { get => x; set => x = value; }
        public int Y { get => y; set => y = value; }

        public static Position Add(Position p1, Position p2)
        {
            return new Position(p1.X + p2.X, p1.Y + p2.Y);
        }

        public static double Distance(Position p1, Position p2)
        {
            double tav = Math.Sqrt((p1.X-p2.X)* (p1.X - p2.X) + (p1.Y - p2.Y) * (p1.Y - p2.Y));

            return tav;
        }

    }
}
