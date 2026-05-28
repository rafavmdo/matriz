// Crie uma matriz 3x2 de notas e calcule a média geral de todas as notas. Encontre uma forma que o
// divisor (do cálculo da média) seja uma variável incrementada (não atribuir um valor fixo)

/*
double[,] numeros = new double[3, 2];
double media = 0;
double divisor = 0;
double soma = 0;

for (int linha = 0; linha < 3; linha++)
{
    for (int coluna = 0; coluna < 2; coluna++)
    {
        Console.Write($"Digite um número: ");
        numeros[linha, coluna] = double.Parse(Console.ReadLine()!);
        soma += numeros[linha, coluna];
        divisor++;
    }
    Console.WriteLine();
}
media = soma / divisor;
Console.WriteLine(media);
*/