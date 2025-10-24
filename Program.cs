using System.Drawing;
using System.Reflection;
using тест_змейки;

public class Program
{
    public static void Main()
    {
        char symbol = '#';
        //HorilLine horizontalLine = new HorilLine(1, 10, 2, symbol);
        //VertLine verticalLine = new VertLine(2, 10, 1, symbol);
        //horizontalLine.Draw();
        //verticalLine.Draw();

        Poly poly = new Poly(new Coordinate(1, 1), new Coordinate(20, 10), symbol);
        poly.Draw();

        Snake snake = new Snake(new Coordinate(5, 5), 3, '0');
        snake.Draw();

        while (true)
        {

            Console.Clear();

            poly.Draw();

            snake.Move();
            snake.Draw();

            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                switch (key.Key)
                {
                    case ConsoleKey.UpArrow:
                        snake.ChangeDirection(Direction.UP);
                        break;
                    case ConsoleKey.DownArrow:
                        snake.ChangeDirection(Direction.DOWN);
                        break;
                    case ConsoleKey.LeftArrow:
                        snake.ChangeDirection(Direction.LEFT);
                        break;
                    case ConsoleKey.RightArrow:
                        snake.ChangeDirection(Direction.RIGHT);
                        break;
                }
            }

            snake.Move();
            snake.Draw();
            Thread.Sleep(150);
        }
    }
}




public enum Direction
{
    UP,
    DOWN,
    LEFT,
    RIGHT
}



