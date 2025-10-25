/*double saldo = -300.00;
Console.Write(value: $" Saldo da conta:{saldo} ");
if (saldo > 0)
{
    Console.WriteLine("Saldo positivo");
}
else if (saldo < 0)
{
    Console.WriteLine("Saldo negativo");
}
else
{
    Console.WriteLine("Saldo neutro");
}*/

/*int produto1 = 1;
int produto2 = 2;

Console.WriteLine("Digite o código do produto:");
int codigo = int.Parse(Console.ReadLine());
if(codigo == produto1) 
{
    Console.WriteLine("Produto perecivel") ;
}else if(codigo == produto2)
{
    Console.WriteLine("produto não perecivel");
}
else
{
    Console.WriteLine("Código não encontrado");
}*/

/*double nota;

Console.WriteLine("informe a nota final do aluno:");
double notaFinal = double.Parse(Console.ReadLine());

if (notaFinal >= 9)
{
    Console.WriteLine("Nota A");
} else if (notaFinal >= 7 && notaFinal <9)
{
    Console.WriteLine("Nota B");
}else if(notaFinal >= 5 && notaFinal < 7)
{
    Console.WriteLine("Nota C");
}
else
{
    Console.WriteLine("Nota D precisa melhorar seu desenpenho");
}*/

/*string senha = "123456";
Console.WriteLine("Digite a senha:");
string senhaDigitada = Console.ReadLine();
int nivelDeAcesso = 5;
Console.WriteLine("Digite o nível de acesso:");
int nivel = int.Parse(Console.ReadLine());

if(senhaDigitada == senha &&  nivelDeAcesso == nivel) 
{
    Console.WriteLine("Acesso permitido");

}else
{
    Console.WriteLine("Acesso negado");
}*/

using System.ComponentModel.Design;

int idade;
Console.WriteLine("Digite a sua idade:");
idade = int.Parse(Console.ReadLine());


if (idade >= 0 && idade <= 12)
{
    Console.WriteLine("Idade infantil!");
}
else if (idade >= 13 && idade <= 17)
{
    Console.WriteLine("Idade adolescente!");
}
else if (idade >= 18 && idade <= 59)
{
    Console.WriteLine("Idade adulta!");
}
else
{
    Console.WriteLine("Idade idosa!");
}