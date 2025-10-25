using System;
using System.Globalization;

/*int Estoque = 100;
string produto = "Pc Gamer";
Console.WriteLine($"O produto {produto} tem {Estoque} unidades em estoque.");*/


//string opcao = null;


/* do
{
    Console.WriteLine("\n Selecione o tipo de conta");
    Console.WriteLine("1.Conta Corrente");
    Console.WriteLine("2.Conta Bitcoion");
    Console.WriteLine("3.Sair");
    opcao = Console.ReadLine();

    
    switch (opcao)
    {
        case "1":
            Console.WriteLine("Você escolheu Conta Corrente");
            break;
        case "2":
            Console.WriteLine("Você escolheu Conta Bitcoin");
            break;
        case "3":
            Console.WriteLine("Sair");
            break;
        default: Console.WriteLine("Opção invalida"); break;
    }
} while (opcao != "3");*/

/*int ValorRecebido = 500;
bool Anonima = true;
char Doacao = 'P';
char Doacao2 = 'C';
Console.WriteLine($"Valor Recebido: {ValorRecebido}\n Doação Anônima: {Anonima}\n Tipo de Conta: {Doacao}");*/

const double MilesToKmFactor = 1.60934;
Console.WriteLine("Conversor Milhas -> Quilômetros");
Console.WriteLine("Digite um valor em milhas (ou 'sair' para encerrar):");

while (true)
{
    Console.Write("> ");
    string input = Console.ReadLine()?.Trim();

    if (string.IsNullOrEmpty(input))
    {
        Console.WriteLine("Entrada vazia. Digite um número ou 'sair'.");
        continue;
    }

    if (input.Equals("sair", StringComparison.OrdinalIgnoreCase) ||
        input.Equals("exit", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Encerrando. Valeu!");
        break;
    }

    // permite vírgula ou ponto como separador decimal
    input = input.Replace(',', '.');

    if (!double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double miles))
    {
        Console.WriteLine("Valor inválido. Use um número (ex: 12.5).");
        continue;
    }

    double km = ConvertMilesToKilometers(miles);

    // exibe com 4 casas decimais (ajuste se desejar)
    Console.WriteLine($"{miles} milha(s) = {km:F4} quilômetros");
}
    

    static double ConvertMilesToKilometers(double miles)
{
    // cálculo: km = miles * factor
    return miles * MilesToKmFactor;
}
