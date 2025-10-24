using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace тест_змейки
{
    public class VertLine : Figure
    {



        public VertLine(int y_start, int y_end, int x, char symbol)
        {
            points = new List<Snake_point>();

            for (int y = y_start; y <= y_end; y++)
            {
                points.Add(new Snake_point(x, y, symbol));
                Console.SetCursorPosition(x, y);
                Console.Write(symbol);
            }






        }
    }
}
