using ApprenticeLab.Core;

namespace net_vezba
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var res1 = Result<int>.Success(42);
            var res2 = Result<int>.Failure("Greška!");

            Console.WriteLine(res1);
            Console.WriteLine(res2);

            var p1 = new Point(1, 2);
            var p2 = p1;
            p2.X = 99;
            Console.WriteLine($"p1.X = {p1.X}, p2.X = {p2.X}");

            var r1 = new PointRef(1, 2);
            var r2 = r1;
            r2.X = 99;
            Console.WriteLine($"r1.X = {r1.X}, r2.X = {r2.X}");
        }

        struct Point
        {
            public int X;
            public int Y;
            public Point(int x, int y) => (X, Y) = (x, y);
        }

        class PointRef
        {
            public int X;
            public int Y;
            public PointRef(int x, int y) => (X, Y) = (x, y);
        }
    }


}

