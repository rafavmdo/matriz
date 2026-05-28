// Crie uma matriz 2x3 com números inteiros e mostre qual é o maior valor da matriz.


int[,] numeros = new int[2, 3];
int maior = 0;

for (int linha = 0; linha < 2; linha++)
{
    for (int coluna = 0; coluna < 3; coluna++)
    {
        Console.Write($"Digite o {coluna + 1}º número?: ");
        numeros[linha, coluna] = int.Parse(Console.ReadLine()!);
    }
    Console.WriteLine();
}

for (int linha = 0; linha < 2; linha++)
{
    for (int coluna = 0; coluna < 3; coluna++)
    {
        if (numeros[linha, coluna] > maior)
        {
            maior = numeros[linha, coluna];
        }
    }
}
Console.Write($"O maior número é {maior}");