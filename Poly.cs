using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace тест_змейки
{
    public class Poly : Figure
    {
        private HorilLine top;
        private HorilLine down;
        private VertLine left;
        private VertLine right;

        public Poly(Coordinate up_left, Coordinate down_right, char symbol)
        {
            top = new HorilLine(x_start: up_left.X, x_end: down_right.X, y: up_left.Y, symbol: symbol);
            down = new HorilLine(x_start: up_left.X, x_end: down_right.X, y: down_right.Y, symbol: symbol);
            left = new VertLine(y_start: up_left.Y, y_end: down_right.Y, x: up_left.X, symbol: symbol);
            right = new VertLine(y_start: up_left.Y, y_end: down_right.Y, x: down_right.X, symbol: symbol);
        }

        public new void Draw()
        {
            top.Draw();
            down.Draw();
            left.Draw();
            right.Draw();
        }
    }
}
