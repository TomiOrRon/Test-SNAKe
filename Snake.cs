using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace тест_змейки
{
    
    public class Snake
    {
        private List<Snake_point> body;
        private Direction direction;

        public Snake(Coordinate start, int length, char symbol)
        {
            body = new List<Snake_point>();
            direction = Direction.RIGHT;

            for (int i = 0; i < length; i++)
            {
                body.Add(new Snake_point(start.X - i, start.Y, symbol));
            }
        }

        public void Draw()
        {
            foreach (Snake_point point in body)
            {
                point.Draw();
            }
        }

        public void Move()
        {
            Snake_point tail = body[body.Count - 1];
            Console.SetCursorPosition(tail.X, tail.Y);
            Console.Write(' ');

            Snake_point head = body[0];
            Snake_point newHead = new Snake_point(head.X, head.Y, head.Symbol);

            switch (direction)
            {
                case Direction.UP:
                    newHead = new Snake_point(head.X, head.Y - 1, head.Symbol);
                    break;
                case Direction.DOWN:
                    newHead = new Snake_point(head.X, head.Y + 1, head.Symbol);
                    break;
                case Direction.LEFT:
                    newHead = new Snake_point(head.X - 1, head.Y, head.Symbol);
                    break;
                case Direction.RIGHT:
                    newHead = new Snake_point(head.X + 1, head.Y, head.Symbol);
                    break;
            }

            body.Insert(0, newHead);
            body.RemoveAt(body.Count - 1);
        }

        public void ChangeDirection(Direction newDirection)
        {
            direction = newDirection;
        }
    }
}
