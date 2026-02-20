double S= 0;
int numerador = 1;
int denominador = 1;

while (numerador <=99)
{
    S += (double)numerador / denominador;
    numerador += 2;
    denominador++;
}

Console.WriteLine($"O valor de S é: {S:F2}");
