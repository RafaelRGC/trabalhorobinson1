Console.Write("Digite o numero de horas trabalhadas ao total no mês: ");
double horasTrabalhadas = double.Parse(Console.ReadLine());

Console.Write("Digite o valor da hora trabalhada: ");
double valorHora = double.Parse(Console.ReadLine());

double horasnormais = 160;
double salarioTotal; 

if (horasTrabalhadas <= horasnormais)
{
    salarioTotal = horasTrabalhadas * valorHora;
}
else
{
    double horasExtras = horasTrabalhadas - horasnormais;
    salarioTotal = (horasnormais * valorHora) + (horasExtras * valorHora * 1.5);
}

Console.WriteLine($"O salário total do funcionário é: R$ {salarioTotal:F2}");