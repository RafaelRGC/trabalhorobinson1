Console.Write("Digite o valor de A: ");
int A = int.Parse(Console.ReadLine());

Console.Write("Digite o valor de B: ");
int B = int.Parse(Console.ReadLine());

Console.Write("Digite o valor de C: ");
int C = int.Parse(Console.ReadLine());

double R = Math.Pow(A + B, 2);
double S = Math.Pow(B + C, 2);
double D = (R + S) / 2;

Console.WriteLine($"Resultado de D: = {D}");