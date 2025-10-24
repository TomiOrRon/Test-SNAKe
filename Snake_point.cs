using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace тест_змейки
{
    public class Snake_point
    {
        private int x;
        private int y;
        private char symbol;

        public Snake_point(int x, int y, char symbol)
        {
            this.x = x;
            this.y = y;
            this.symbol = symbol;
        }

        public int X { get { return x; } }
        public int Y { get { return y; } }
        public char Symbol { get { return symbol; } }

        public void Draw()
        {
            Console.SetCursorPosition(x, y);
            Console.Write(symbol);
        }
    }
}
