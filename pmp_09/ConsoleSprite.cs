using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pmp_09
{
    public class ConsoleSprite
    {
        ConsoleColor background;
        ConsoleColor foreground;
        char glyph;

        public ConsoleSprite(ConsoleColor Background, ConsoleColor Foreground, char Glyph)
        {
            this.background = Background;
            this.foreground = Foreground;
            this.glyph = Glyph;
        }
        
        public ConsoleColor Background { get => background; set => background = value; }

        public ConsoleColor Foreground { get => foreground; set => foreground = value; }

        public char Glyph { get => glyph; set => glyph = value; }
    }
}
