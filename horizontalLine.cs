using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace тест_змейки
{
    public class HorilLine : Figure
    {



        public HorilLine(int x_start, int x_end, int y, char symbol)
        {
            points = new List<Snake_point>();

            for (int x = x_start; x <= x_end; x++)
            {
                points.Add(new Snake_point(x, y, symbol));
                Console.SetCursorPosition(x, y);
                Console.Write(symbol);
            }






        }
    }
}
