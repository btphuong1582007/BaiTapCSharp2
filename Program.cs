using System;

class Program
{
    static void Main()
    {
        // Bật bài nào muốn chạy thì bỏ comment
        Bai1();
        //Bai2();
        //Bai3();
        //...
        //Bai20();
    }

    static void Bai1()
    {
        Console.WriteLine("Hello: Alexandra Abramov");
    }

    static void Bai2()
    {
        Console.Write("Nhập số a: ");
        if (!int.TryParse(Console.ReadLine(), out int a))
        { Console.WriteLine("Bạn nhập không hợp lệ!"); return; }

        Console.Write("Nhập số b: ");
        if (!int.TryParse(Console.ReadLine(), out int b))
        { Console.WriteLine("Bạn nhập không hợp lệ!"); return; }

        Console.WriteLine($"Tổng = {a + b}");
    }

    static void Bai3()
    {
        Console.Write("Nhập số x: ");
        if (!int.TryParse(Console.ReadLine(), out int x))
        { Console.WriteLine("Bạn nhập không hợp lệ!"); return; }

        Console.Write("Nhập số y: ");
        if (!int.TryParse(Console.ReadLine(), out int y))
        { Console.WriteLine("Bạn nhập không hợp lệ!"); return; }

        if (y == 0) { Console.WriteLine("Không thể chia cho 0!"); return; }

        Console.WriteLine($"{x} / {y} = {x / y}, dư {x % y}");
    }

    static void Bai4()
    {
        Console.WriteLine(-1 + 4 * 6);
        Console.WriteLine((35 + 5) % 7);
        Console.WriteLine(14 + -4 * 6 / 11);
        Console.WriteLine(2 + 15 / 6 * 1 - 7 % 2);
    }

    static void Bai5()
    {
        Console.Write("Nhập số thứ nhất: ");
        if (!int.TryParse(Console.ReadLine(), out int first))
        { Console.WriteLine("Bạn nhập không hợp lệ!"); return; }

        Console.Write("Nhập số thứ hai: ");
        if (!int.TryParse(Console.ReadLine(), out int second))
        { Console.WriteLine("Bạn nhập không hợp lệ!"); return; }

        int temp = first; first = second; second = temp;
        Console.WriteLine($"Sau khi hoán đổi: First = {first}, Second = {second}");
    }

    static void Bai6()
    {
        if (!int.TryParse(Console.ReadLine(), out int a) ||
            !int.TryParse(Console.ReadLine(), out int b) ||
            !int.TryParse(Console.ReadLine(), out int c))
        { Console.WriteLine("Bạn nhập không hợp lệ!"); return; }

        Console.WriteLine($"{a} x {b} x {c} = {a * b * c}");
    }

    static void Bai7()
    {
        if (!int.TryParse(Console.ReadLine(), out int a) ||
            !int.TryParse(Console.ReadLine(), out int b))
        { Console.WriteLine("Bạn nhập không hợp lệ!"); return; }

        Console.WriteLine($"{a} + {b} = {a + b}");
        Console.WriteLine($"{a} - {b} = {a - b}");
        Console.WriteLine($"{a} x {b} = {a * b}");
        if (b != 0)
        {
            Console.WriteLine($"{a} / {b} = {a / b}");
            Console.WriteLine($"{a} mod {b} = {a % b}");
        }
        else Console.WriteLine("Không thể chia cho 0!");
    }

    static void Bai8()
    {
        if (!int.TryParse(Console.ReadLine(), out int n))
        { Console.WriteLine("Bạn nhập không hợp lệ!"); return; }

        for (int i = 0; i <= 10; i++)
            Console.WriteLine($"{n} * {i} = {n * i}");
    }

    static void Bai9()
    {
        if (!int.TryParse(Console.ReadLine(), out int a) ||
            !int.TryParse(Console.ReadLine(), out int b) ||
            !int.TryParse(Console.ReadLine(), out int c) ||
            !int.TryParse(Console.ReadLine(), out int d))
        { Console.WriteLine("Bạn nhập không hợp lệ!"); return; }

        Console.WriteLine($"Average = {(a + b + c + d) / 4.0}");
    }

    static void Bai10()
    {
        if (!int.TryParse(Console.ReadLine(), out int x) ||
            !int.TryParse(Console.ReadLine(), out int y) ||
            !int.TryParse(Console.ReadLine(), out int z))
        { Console.WriteLine("Bạn nhập không hợp lệ!"); return; }

        Console.WriteLine($"(x+y)*z = {(x + y) * z}");
        Console.WriteLine($"x*y + y*z = {x * y + y * z}");
    }

    static void Bai11()
    {
        if (!int.TryParse(Console.ReadLine(), out int age))
        { Console.WriteLine("Bạn nhập không hợp lệ!"); return; }

        Console.WriteLine($"You look older than {age}");
    }

    static void Bai12()
    {
        if (!int.TryParse(Console.ReadLine(), out int n))
        { Console.WriteLine("Bạn nhập không hợp lệ!"); return; }

        Console.WriteLine($"{n} {n} {n} {n}");
        Console.WriteLine($"{n}{n}{n}{n}");
        Console.WriteLine($"{n} {n} {n} {n}");
        Console.WriteLine($"{n}{n}{n}{n}");
    }

    static void Bai13()
    {
        if (!int.TryParse(Console.ReadLine(), out int n))
        { Console.WriteLine("Bạn nhập không hợp lệ!"); return; }

        Console.WriteLine($"{n}{n}{n}");
        Console.WriteLine($"{n} {n}");
        Console.WriteLine($"{n} {n}");
        Console.WriteLine($"{n} {n}");
        Console.WriteLine($"{n}{n}{n}");
    }

    static void Bai14()
    {
        if (!double.TryParse(Console.ReadLine(), out double celsius))
        { Console.WriteLine("Bạn nhập không hợp lệ!"); return; }

        Console.WriteLine($"Kelvin = {celsius + 273}");
        Console.WriteLine($"Fahrenheit = {celsius * 9 / 5 + 32}");
    }

    static void Bai15()
    {
        string s = "w3resource";
        Console.WriteLine(s.Remove(1, 1));
        Console.WriteLine(s.Remove(s.Length - 1, 1));
        Console.WriteLine(s.Remove(0, 1));
    }

    static void Bai16()
    {
        string s = "w3resource";
        string result = s[s.Length - 1] + s.Substring(1, s.Length - 2) + s[0];
        Console.WriteLine(result);
    }

    static void Bai17()
    {
        string s = "The quick brown fox jumps over the lazy dog.";
        char first = s[0];
        Console.WriteLine($"{first}{s}{first}");
    }

    static void Bai18()
    {
        if (!int.TryParse(Console.ReadLine(), out int a) ||
            !int.TryParse(Console.ReadLine(), out int b))
        { Console.WriteLine("Bạn nhập không hợp lệ!"); return; }

        Console.WriteLine((a < 0 && b > 0) || (a > 0 && b < 0));
    }

    static void Bai19()
    {
        if (!int.TryParse(Console.ReadLine(), out int a) ||
            !int.TryParse(Console.ReadLine(), out int b))
        { Console.WriteLine("Bạn nhập không hợp lệ!"); return; }

        int sum = a + b;
        if (a == b) Console.WriteLine(sum * 3);
        else Console.WriteLine(sum);
    }

    static void Bai20()
    {
        if (!int.TryParse(Console.ReadLine(), out int a) ||
            !int.TryParse(Console.ReadLine(), out int b))
        { Console.WriteLine("Bạn nhập không hợp lệ!"); return; }

        int diff = Math.Abs(a - b);
        if (a > b) Console.WriteLine(diff * 2);
        else Console.WriteLine(diff);
    }
}