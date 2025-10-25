

/*Console.WriteLine("Digite o tipo de cliente (Comum, VIP, Premium):");
string tipoCliente = Console.ReadLine();

decimal desconto;



desconto = tipoCliente switch
{
    "Comum" => 0.05m,
    "VIP" => 0.10m,
    "Premium" => 0.15m,
    _ => 0.00m
};
Console.WriteLine(desconto);*/

/*int numero1;
int numero2;

Console.WriteLine("Digite o primeiro numero");
int num1 = int.Parse(Console.ReadLine());
Console.WriteLine("Digite o segundo numero");
int num2 = int.Parse(Console.ReadLine());

string operacao;
Console.WriteLine("+, - ,*,/");
operacao = Console.ReadLine();

int resultadoOperacao = operacao switch
{
    "+" => num1 + num2,
    "-" => num1 - num2,
    "*" => num1 * num2,
    "/" => num1 / num2,
    _ => 0
};
Console.WriteLine(resultadoOperacao);*/

/*Console.WriteLine("Qual o momento do dia?:");
Console.WriteLine("1- Manhã");
Console.WriteLine("2- Tarde");
Console.WriteLine("3- Noite");
int momentoDia = int.Parse(Console.ReadLine());

string nome;
Console.WriteLine("Digite seu nome:");
nome = Console.ReadLine();

string saudacao = momentoDia switch
{
    1 => $"Bom dia, {nome}, tenha um belo dia!",
    2 => $"Boa tarde, {nome}, tenha uma boa tarde!",
    3 => $"Boa noite, {nome}, tenha uma otima noite!",
    _ => "Momento do dia inválido."
};
Console.WriteLine(saudacao);*/

/*Console.WriteLine("Digite um cupom de recompensa:");
Console.WriteLine("1-DOBRAR 2-CURAR 3-OURO 4-ESPECIAL");
string cupom = Console.ReadLine();

string recompensa = cupom switch
{
    "DOBRAR" => "Ganhar 2x EXP por 1 hora!",
    "CURAR" => "Poção de cura",
    "OURO" => "1000 moedas de ouro",
    "ESPECIAL" => "Item lendário",
    _ => "Cupom inválido."
};
Console.WriteLine(recompensa);
Console.WriteLine("Item lendario desbloqueado!");*/

/*Console.WriteLine("Digite o código do livro: ");
int codigo = int.Parse(Console.ReadLine());

string tipoColecao = codigo switch
{
    >= 100 and <= 199 => "Coleção de Ficção Científica",
    >= 200 and <= 299 => "Coleção de Biografias",
    >= 300 and <= 399 => "Coleção de História",
    >= 400 and <= 499 => "Coleção de Tecnologia",
    >= 500 and <= 599 => "Coleção de Artes",
    >= 600 and <= 699 => "Coleção de Ciências",
    >= 700 and <= 799 => "Coleção de Literatura",
    >= 800 and <= 899 => "Coleção de Autoajuda",
    >= 900 and <= 999 => "Coleção de Culinária",
    _ => "Código de livro inválido."
};
Console.WriteLine(tipoColecao);*/

Console.WriteLine("Sistema de autenticação \n" +
    "----------------------------");
Console.WriteLine("Digite seu nome de usuário:");
string username = Console.ReadLine();
Console.WriteLine("Usuario não cadastrado");
Console.WriteLine("Opções disponiveis: \n" +
    "1- Cadastrar novo usuário \n" +
    "2- Acessar como usuario \n" +
    "3- Sair");
int opcao = int.Parse(Console.ReadLine());

string mensagem = opcao switch
{
    1 => $"Novo usuario {username} cadastrado com sucesso.",
    2 => "Acesso como usuário selecionado.",
    3 => "Saindo do sistema.",
    _ => "Opção inválida."
};
Console.WriteLine(mensagem);

