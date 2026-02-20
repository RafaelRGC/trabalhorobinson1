Console.Write("Digite a média mensal do produto: ");
double vendaMedia = double.Parse(Console.ReadLine());

Console.Write("Digite o preço atual do produto: R$ ");
double precoAtual = double.Parse(Console.ReadLine());

double novoPreco = precoAtual;

if (vendaMedia < 500 && precoAtual < 30.0)
{ 
    novoPreco = precoAtual * 1.10;
}
else if (vendaMedia >= 500 && precoAtual >= 80.0)
{
    novoPreco = precoAtual * 0.80; 
}

Console.WriteLine("O preco atualizado do produto é: R$ " + precoAtual.ToString("F2"));
Console.WriteLine("O novo preço do produto é: R$ " + novoPreco.ToString("F2"));
