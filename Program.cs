using System;
class Program
{
        static void Main(string[] args)
        {// câu 1
                Console.Write("Nhap so1:");
                int so1 = Convert.ToInt32(Console.ReadLine());
                Console.Write("Nhap so2:");
                int so2 = Convert.ToInt32(Console.ReadLine());
                int tong = so1 + so2;
                Console.WriteLine("Tong cua {0} và {1} là: {2}", so1, so2, tong);
                // Câu 2
                Console.Write("So1:");
                int So1 = Convert.ToInt32(Console.ReadLine());
                Console.Write("So2:");
                int So2 = Convert.ToInt32(Console.ReadLine());
                int temp = So1;
                So1 = So2;
                So2 = temp;
                Console.WriteLine("Gia tri sau khi doi la: So1 = {0} va So2 = {1}", So1, So2);
                // Câu 3
                Console.Write("Sothuc1:");
                float Sothuc1 = Convert.ToSingle(Console.ReadLine());
                Console.Write("Sothuc2:");
                float Sothuc2 = Convert.ToSingle(Console.ReadLine());
                float Tich = Sothuc1 * Sothuc2;
                Console.WriteLine(" Tich = {0} ", Tich);
                // Câu 4
                Console.Write("Feet =");
                double feet = Convert.ToDouble(Console.ReadLine());
                double met = feet * 0.3048;
                Console.WriteLine("{0} feet = {1} met", feet, met);
                // Câu 5
                Console.Write(" C = ");
                double C = Convert.ToDouble(Console.ReadLine());
                double F = (C * 9 / 5) + 32;
                Console.WriteLine("{0} C to {1} F", C, F);
                Console.Write("F = ");
                F = Convert.ToDouble(Console.ReadLine());
                C = (F - 32) * 5 / 9;
                Console.WriteLine("{0} F to {1} C", F, C);
                // câu 6
                Console.WriteLine(" kich thuoc cua int:" + sizeof(int) + " byte");
                Console.WriteLine(" kich thuoc cua float:" + sizeof(float) + "byte");
                Console.WriteLine(" kich thuoc cua double:" + sizeof(double) + "byte");
                // Câu 7 
                Console.Write("Nhap ki tu bat ki:");
                char a = Convert.ToChar(Console.ReadLine());
                int value = (int)a;
                Console.WriteLine("Gia tri ASCII la {0}", value);
                // câu 8
                Console.Write("Nhap ban kinh: ");
                double r = Convert.ToDouble(Console.ReadLine());
                double S = Math.PI * r * r;
                Console.WriteLine("Dien tich hinh tron la: {0}", S);
                 // Câu 9 
                Console.Write("Nhap do dai canh:");
                double e = Convert.ToDouble(Console.ReadLine());
                double s = e * e;
                Console.WriteLine("Dien tich hinh vuong la: {0}", s);
                // Câu 10 
                Console.Write("Nhap so ngay:");
                int n = Convert.ToInt32(Console.ReadLine());
                int y = n / 365;
                int x = n % 365;
                int m = x / 7;
                int d = x % 7;
                Console.WriteLine("bang {0} nam, {1} tuan, {2} ngay", y, m, d);
                


        }
}