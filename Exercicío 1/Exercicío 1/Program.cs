Console.Write("Digite x1: ");
double x1 = double.Parse(Console.ReadLine());

Console.Write("Digite y1: ");
double y1 = double.Parse(Console.ReadLine());

Console.Write("digite x2: ");
double x2 = double.Parse(Console.ReadLine());

Console.Write("Digite y2: ");
double y2 = double.Parse(Console.ReadLine());

double dx = x2 - x1;
double dy = y2 - y1;
double distancia = Math.Sqrt(dx * dx + dy * dy);

Console.WriteLine($"A distância entre os pontos é: {distancia}");