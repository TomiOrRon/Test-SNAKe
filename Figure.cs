using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace тест_змейки
{
    public class Figure
    {
        protected List<Snake_point> points = new List<Snake_point>();

        public void Draw()
        {
            foreach (Snake_point point in points)
            {
                point.Draw();
            }
        }

        public List<Snake_point> GetPoints()
        {
            return points;
        }
    }
}
