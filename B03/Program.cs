using System.Runtime.InteropServices.Marshalling;
using System.Security.Authentication;

internal class Program
{
    private static void Main(string[] args)
    {
        /* 
        Console.WriteLine("Nhập vào số n: ");
        float n = float.Parse(Console.ReadLine());

        if (n > 0)
            Console.WriteLine(1);
        else if (n < 0)
            Console.WriteLine(-1);
        else
            Console.WriteLine(0);

        if (n > 0)
            Console.WriteLine(1);
        if (n < 0)
            Console.WriteLine(-1);
        if (n==0)
            Console.WriteLine(0);
        */
        // Tìm số lớn nhất trong 5 số float
        // 
        /*
        Console.Write("Nhập 5 số: ");
        float a = float.Parse(Console.ReadLine());
        float b = float.Parse(Console.ReadLine());
        float c = float.Parse(Console.ReadLine());
        float d = float.Parse(Console.ReadLine());
        float e = float.Parse(Console.ReadLine());
        float max = a;
        if (max < b) max = b;
        if (max < c) max = c;
        if (max < d) max = d;
        if (max < e) max = e;

        Console.WriteLine("Giá trị lớn nhất: " + max);
        */
        //Góc phần tư
        //Cách 1: chỉ dùng if
        /*
        Console.WriteLine(" Nhập tọa độ a, b:");
        float a = float.Parse(Console.ReadLine());
        float b = float.Parse(Console.ReadLine());
        if (a > 0 && b > 0)
            Console.WriteLine("Góc phần tư I");
        if (a < 0 && b < 0)
            Console.WriteLine("Góc phần tư III");
        if (a < 0 && b > 0)
            Console.WriteLine("Góc phần tư II");
        if(a > 0 && b < 0)
            Console.WriteLine("Góc phần tư IV");
        */
        //Cách 2: dùng if...else
        /*
        if (a > 0)
            if(b>0)
                Console.WriteLine("Góc phần tư I");
            else
                Console.WriteLine("Góc phần tư IV");
        else
            if(b>0)
                Console.WriteLine("Góc phần tư II");
            else
                Console.WriteLine("Góc phần tư III");
        */
        //Kiểm tra tam giác và phân loại tam giác
        /* 
        Console.WriteLine("Nhập độ dài 3 cạnh a, b, c:");
        float a = float.Parse(Console.ReadLine());
        float b = float.Parse(Console.ReadLine());
        float c = float.Parse(Console.ReadLine());
        float max = Math.Max(a, Math.Max(b, c));
        if (a + b > c && a + c > b && b + c > a) //kiểm tra điều kiện tồn tại tam giác
        {
            if (a == b && b == c)
                Console.WriteLine("Tam giác đều");
            else if (a == b || b == c || a == c)
            {
                if (a * a + b * b + c * c == 2 * max * max)
                    Console.WriteLine("Tam giác vuông cân");
                else
                    Console.WriteLine("Tam giác cân");
            }
            else if (a * a + b * b + c * c == 2 * max * max)
                Console.WriteLine("Tam giác vuông");
            else
                Console.WriteLine("Tam giác thường");
        }
        else
        {
            Console.WriteLine("Ba số a, b, c không tạo thành tam giác");
        }
        */
        //Giải phương trình bậc 2
        Console.WriteLine("Nhập hệ số a, b, c:");
        float a = float.Parse(Console.ReadLine());
        float b = float.Parse(Console.ReadLine());
        float c = float.Parse(Console.ReadLine());
        if (a == 0) //phương trình bậc nhất
        {
            if (b == 0)
            {
                if (c == 0)
                    Console.WriteLine("Phương trình vô số nghiệm");
                else
                    Console.WriteLine("Phương trình vô nghiệm");
            }
            else
            {
                float x = -c / b;
                Console.WriteLine("Phương trình có nghiệm x = " + x);
            }
        }
        else //phương trình bậc hai
        {
            float delta = b * b - 4 * a * c;
            if (delta < 0)
                Console.WriteLine("Phương trình vô nghiệm");
            else if (delta == 0)
            {
                float x = -b / (2 * a);
                Console.WriteLine("Phương trình có nghiệm kép x1 = x2 = " + x);
            }
            else
            {
                float x1 = (-b + (float)Math.Sqrt(delta)) / (2 * a);
                float x2 = (-b - (float)Math.Sqrt(delta)) / (2 * a);
                Console.WriteLine("Phương trình có 2 nghiệm phân biệt:");
                Console.WriteLine("x1 = " + x1);
                Console.WriteLine("x2 = " + x2);
            }
        }
    }
}