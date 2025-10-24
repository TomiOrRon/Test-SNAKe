using System.Drawing;
using System.Reflection;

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

public enum Direction
{
    UP,
    DOWN,
    LEFT,
    RIGHT
}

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

public class Coordinate
{
    public int X;
    public int Y;
    public Coordinate(int x, int y)
    {
        this.X = x;
        this.Y = y;
    }
}