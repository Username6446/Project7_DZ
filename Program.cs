using System.Drawing;

namespace Project7_DZ
{

    class Square
    {
        public int A {  get; set; }
        public Square(int a)
        {
            this.A = a;
        }
        public Square() : this(0) { }

        public override string ToString()
        {
            return $"A : {this.A}";
        }

        public override bool Equals(object? obj)
        {
            return obj is Square square &&
                   A == square.A;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(A);
        }

        public static Square operator ++(Square sq)
        {
            sq.A++;
            return sq;
        }
        public static Square operator --(Square sq)
        {
            sq.A--;
            return sq;
        }
        public static Square operator +(Square sq1, Square sq2)
        {
            Square res = new Square()
            {
                A = sq1.A + sq2.A,
            };
            return res;
        }
        public static Square operator -(Square sq1, Square sq2)
        {
            int res = sq1.A - sq2.A;

            if (res < 0)
            {
                res = 0;
            }

            return new Square(res);
        }
        public static Square operator *(Square sq1, Square sq2)
        {
            Square res = new Square()
            {
                A = sq1.A * sq2.A,
            };
            return res;
        }
        public static Square operator /(Square sq1, Square sq2)
        {
            Square res = new Square()
            {
                A = sq1.A / sq2.A,
            };
            return res;
        }
        public static bool operator >(Square sq1, Square sq2)
        {
            return sq1.A > sq2.A;
        }
        public static bool operator <(Square sq1, Square sq2)
        {
            return !(sq1 > sq2);
        }
        public static bool operator >=(Square sq1, Square sq2)
        {
            return sq1.A >= sq2.A;
        }
        public static bool operator <=(Square sq1, Square sq2)
        {
            return !(sq1 >= sq2);
        }
        public static bool operator ==(Square sq1, Square sq2)
        {
            return sq1.Equals(sq2);
        }
        public static bool operator !=(Square sq1, Square sq2)
        {
            return !(sq1 == sq2);
        }

        public static bool operator true(Square sq)
        {
            return sq.A > 0;
        }
        public static bool operator false(Square sq)
        {
            return sq.A < 0;
        }

        public static explicit operator Square(Rectangle r)
        {
            return new Square(r.A);
        }

    }

    class Rectangle
    {
        public int A {  get; set; }
        public int B {  get; set; }

        public Rectangle(int a, int b)
        {
            A = a;
            B = b;
        }
        public Rectangle() : this(0, 0) { }
        public override string ToString()
        {
            return $"A : {this.A}. B : {this.B}";
        }

        public override bool Equals(object? obj)
        {
            return obj is Rectangle rectangle &&
                   A == rectangle.A &&
                   B == rectangle.B;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(A, B);
        }

        public static Rectangle operator ++(Rectangle r)
        {
            r.A++;
            r.B++;
            return r;
        }
        public static Rectangle operator --(Rectangle r)
        {
            r.A--;
            r.B--;
            return r;
        }
        public static Rectangle operator +(Rectangle r1, Rectangle r2)
        {
            Rectangle res = new Rectangle()
            {
                A = r1.A + r2.A,
                B = r1.B + r2.B,
            };
            return res;
        }
        public static Rectangle operator -(Rectangle r1, Rectangle r2)
        {
            int res1 = r1.A - r2.A;
            int res2 = r1.B - r2.B;

            if (res1 < 0)
            {
                res1 = 0;
            }
            if (res2 < 0)
            {
                res2 = 0;
            }

            return new Rectangle(res1, res2);

        }
        public static Rectangle operator *(Rectangle r1, Rectangle r2)
        {
            Rectangle res = new Rectangle()
            {
                A = r1.A * r2.A,
                B = r1.B * r2.B,
            };
            return res;
        }
        public static Rectangle operator /(Rectangle r1, Rectangle r2)
        {
            Rectangle res = new Rectangle()
            {
                A = r1.A / r2.A,
                B = r1.B / r2.B,
            };
            return res;
        }
        
        public static bool operator >(Rectangle r1, Rectangle r2)
        {
            return r1.A* r1.B > r2.A * r2.B;
        }
        public static bool operator <(Rectangle r1, Rectangle r2)
        {
            return r1.A * r1.B < r2.A * r2.B;
        }
        public static bool operator >=(Rectangle r1, Rectangle r2)
        {
            return r1.A * r1.B >= r2.A * r2.B;
        }
        public static bool operator <=(Rectangle r1, Rectangle r2)
        {
            return r1.A * r1.B <= r2.A * r2.B;
        }
        
        public static bool operator ==(Rectangle r1, Rectangle r2)
        {
            return r1.Equals(r2);
        }
        public static bool operator !=(Rectangle r1, Rectangle r2)
        {
            return !(r1 == r2);
        }

        public static bool operator true(Rectangle r)
        {
            return r.A > 0 && r.B > 0;
        }
        public static bool operator false(Rectangle r)
        {
            return r.A < 0 && r.B < 0;
        }

        public static explicit operator int(Rectangle r)
        {
            return r.A+r.B;
        }

        public static implicit operator Rectangle(Square s)
        {
            return new Rectangle(s.A, s.A*2);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("------Square------");
            Square s1 = new Square(10);
            Square s2 = new Square(5);
            Square s3 = new Square();

            Console.WriteLine($"Square s1: {s1}");
            Console.WriteLine($"Square s2: {s2}");
            Console.WriteLine($"Square s3: {s3}");

            Square sum = s1 + s2;
            Console.WriteLine($"Sum: {sum}");

            Square mult = s1 * s2;
            Console.WriteLine($"Mult: {mult}");

            Square div = s1 / s2;
            Console.WriteLine($"Div: {div}");

            Square subNormal = s1 - s2;
            Console.WriteLine($"Sub Normal: {subNormal}");

            Square subNegative = s2 - s1;
            Console.WriteLine($"Sub Zero Check: {subNegative}");

            s1++;
            Console.WriteLine($"After ++: {s1}");

            s2--;
            Console.WriteLine($"After --: {s2}");

            Console.WriteLine($"s1 > s2: {s1 > s2}");
            Console.WriteLine($"s1 < s2: {s1 < s2}");
            Console.WriteLine($"s1 >= s1: {s1 >= s1}");
            Console.WriteLine($"s1 <= s1: {s1 <= s1}");

            Square s4 = new Square(11);
            Console.WriteLine($"s1 == s4: {s1 == s4}");
            Console.WriteLine($"s1 != s2: {s1 != s2}");
            Console.WriteLine($"s1.Equals(s4): {s1.Equals(s4)}");


            if (s1)
            {
                Console.WriteLine($"s1 is true");
            }
            else
            {
                Console.WriteLine($"s1 is false");
            }

            Square sZero = new Square(0);
            if (sZero)
            {
                Console.WriteLine($"sZero is true");
            }
            else
            {
                Console.WriteLine($"sZero is false");
            }

            Console.WriteLine("------Rectangle------");
            

            Rectangle r1 = new Rectangle(10, 5);
            Rectangle r2 = new Rectangle(4, 5);
            Rectangle r3 = new Rectangle();

            Console.WriteLine($"Rectangle r1: {r1}");
            Console.WriteLine($"Rectangle r2: {r2}");
            Console.WriteLine($"Rectangle r3: {r3}");

            Rectangle sum1 = r1 + r2;
            Console.WriteLine($"Sum: {sum1}");

            Rectangle sub1 = r1 - r2;
            Console.WriteLine($"Sub Normal: {sub1}");

            Rectangle subZero1 = r2 - r1;
            Console.WriteLine($"Sub Zero Check: {subZero1}");

            Rectangle mult1 = r1 * r2;
            Console.WriteLine($"Mult: {mult1}");

            Rectangle div1 = r1 / r2;
            Console.WriteLine($"Div: {div1}");

            r1++;
            Console.WriteLine($"After ++ r1: {r1}");

            r2--;
            Console.WriteLine($"After -- r2: {r2}");

            Console.WriteLine($"r1 > r2: {r1 > r2}");
            Console.WriteLine($"r1 < r2: {r1 < r2}");
            Console.WriteLine($"r1 >= r1: {r1 >= r1}");
            Console.WriteLine($"r1 <= r2: {r1 <= r2}");

            Rectangle r4 = new Rectangle(11, 6);
            Console.WriteLine($"r1 == r4: {r1 == r4}");
            Console.WriteLine($"r1 != r2: {r1 != r2}");
            Console.WriteLine($"r1.Equals(r4): {r1.Equals(r4)}");

            Console.WriteLine($"HashCode r1: {r1.GetHashCode()}");
            Console.WriteLine($"HashCode r4: {r4.GetHashCode()}");

            if (r1)
            {
                Console.WriteLine("r1 is true");
            }
            else
            {
                Console.WriteLine("r1 is false");
            }

            Rectangle rZero = new Rectangle(0, 0);
            if (rZero)
            {
                Console.WriteLine("rZero is true");
            }
            else
            {
                Console.WriteLine("rZero is false");
            }

            Console.WriteLine("--------Implicit (Square -> Rectangle)------");
            Square sq = new Square(10);
            Rectangle rect = sq;

            Console.WriteLine($"Square was: {sq}");
            Console.WriteLine($"Rectangle became: {rect}");


            Console.WriteLine("--------Explicit (Rectangle -> Square------");
            Rectangle rect2 = new Rectangle(20, 5);

            Square sq2 = (Square)rect2;

            Console.WriteLine($"\nRectangle was: {rect2}");
            Console.WriteLine($"Square became: {sq2}");
        

        }
    }
}
