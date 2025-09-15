namespace Class2_Telyatnikova_ISP_231
{
    class Program
    {
        static void Main(string[] args)
        {
            //2 шаг
            double a = 10;
            double b = 3;
            double c = a / b;
            Console.WriteLine($"Переменная с = {c}");
            double x = 10 / 3;
            Console.WriteLine($"Переменная х = {x}");
            int x1 = 4;
            int y1 = ++x1;
            Console.WriteLine($"x1 = {x1}, y1 = {y1}");
            int x2 = 4;
            int y2 = x2++;
            Console.WriteLine($"x2 = {x2}, y2 = {y2}");
            int x3 = 1;
            Console.WriteLine(x3++ + ++x3);
            int x4 = 10 / 5 * 2; 
            Console.WriteLine(x4);
            double a1 = 0.1;
            double b1 = 0.2;
            double c1 = a1 + b1;
            double d = 0.3;
            Console.WriteLine(c1 == d);
            decimal x5 = 0.1m;
            decimal y3 = 0.2m;
            decimal z = x5 + y3;
            decimal e = 0.3m;
            Console.WriteLine(z == e);
            //3 шаг
            int o = 25;
            int p = 17;
            Console.WriteLine(o == p);
            int o1 = 45;
            int p1 = 13;
            Console.WriteLine(o1 != p1);
            Console.WriteLine(o1 != 45);
            int o2 = 45;
            int p2 = 13;
            Console.WriteLine(o2 < p2);
            int o3 = 45;
            int p3 = 13;
            Console.WriteLine(o3 > p3);
            int o4 = 45;
            int p4 = 13;
            Console.WriteLine(o4 <= p4);
            int o5 = 45;
            int p5 = 13;
            Console.WriteLine(o5 >= p5);
            bool x6 = (5 > 6) | (4 < 6);
            bool y6 = (5 > 6) | (4 > 6);
            Console.WriteLine(x6);
            Console.WriteLine(y6);
            bool x7 = (5 > 6) & (4 < 6);
            bool y7 = (5 < 6) & (4 < 6);
            Console.WriteLine(x7);
            Console.WriteLine(y7);
            bool x8 = (5 > 6) || (4 < 6);
            bool y8 = (5 > 6) || (4 > 6);
            Console.WriteLine(x8);
            Console.WriteLine(y8);
            bool x9 = (5 > 6) && (4 < 6);
            bool y9 = (5 < 6) && (4 < 6);
            Console.WriteLine(x9);
            Console.WriteLine(y9);
            bool a2 = true;
            bool b2 = !a2;
            Console.WriteLine(b2);
            bool z1 = (5 > 6) ^ (4 < 6);
            bool z2 = (50 > 6) ^ (4 / 2 < 3);
            Console.WriteLine(z1);
            Console.WriteLine(z2);
            //4 шаг
            int a3 = 10;
            byte b3 = (byte)(a3 + 30);
            byte a4 = 4;
            byte b4 = a4;
            ushort a5 = 4;
            byte b5 = (byte)a5;
            byte a6 = 4;
            ushort b6 = a6;
            sbyte a7 = 4;
            sbyte b7 = a7;
            sbyte a8 = -4;
            short b8 = a8;
            int w = 250;
            int w1 = 10;
            byte w2 = (byte)(w + w1);
            //5 шаг
            double w3 = 1234.56789;
            Console.WriteLine("{0:F2}", w3);
            Console.WriteLine("{0:C}", w3);
            Console.WriteLine("{0:P}", 0.1234);
            //9 шаг
            Console.Write("Введите целое число: ");
            string? input = Console.ReadLine();
            int number = Convert.ToInt32(input);
            if (number > 0)
            {
                Console.WriteLine("Число положительное.");
            }
            else if (number < 0)
            {
                Console.WriteLine("Число отрицательное.");
            }
            else
            {
                Console.WriteLine("Это ноль.");
            }
            //10 шаг
            int x0 = 3;
            int y0 = 2;
            int z0 = x0 < y0 ? (x0 + y0) : (x0 - y0);
            Console.WriteLine(z0);
            //11 шаг
            string game = Console.ReadLine().ToLower();
            switch (game)
            {
                case "dota 2":
                    Console.WriteLine("Dota 2");
                    break;
                case "cs":
                    Console.WriteLine("CS");
                    break;
                case "minecraft":
                    Console.WriteLine("Minecraft");
                    goto case "dota 2";
                default:
                    Console.WriteLine("Not found");
                    break;
            }

        }
    }
}
