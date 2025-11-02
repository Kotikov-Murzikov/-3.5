
Console.Write("Введите длину большей стороны в мм: ");
double x = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите длину меньшей стороны в мм: ");
double y = Convert.ToDouble(Console.ReadLine());

double o;
o = x / y;
double p = Math.Round(o, 0);

Console.WriteLine($"Всего квадратов будет {p}.");