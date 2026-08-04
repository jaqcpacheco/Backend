/*string nome = "Ana";
int idade = 20;
double altura = 1.68;
decimal saldo = 250.00m;
bool matriculada = true;
char turma = 'B';

var cidade = "Canoas";       // o compilador deduz o tipo pelo valor
const double PI = 3.14159;   // valor que nunca muda

Console.WriteLine($"Nome: {nome}");
Console.WriteLine($"Idade: {idade} anos");
Console.WriteLine($"Altura: {altura} m");
Console.WriteLine($"Saldo: R$ {saldo}");
Console.WriteLine($"Matriculada: {matriculada}");
Console.WriteLine($"Turma: {turma}");
Console.WriteLine($"Cidade: {cidade}");
Console.WriteLine($"PI: {PI}");

*/

/*Console.WriteLine("Seu nome: ");
string? nome = Console.ReadLine();

Console.WriteLine("Sua idade: ");
string? entradaIdade = Console.ReadLine();

if (int.TryParse(entradaIdade, out int idade))
{
    Console.WriteLine($"Oi, {nome}! Daqui a 10 anos você terá {idade + 10} anos.");
}
else
{
    Console.WriteLine($"Oi, {nome}! Isso não é um número de idade válido.");
}
*/

/*Console.Write("Valor da compra: R$ ");
string? entrada = Console.ReadLine();

if (decimal.TryParse(entrada, out decimal subtotal))
{
    decimal desconto = 0m;

    if (subtotal >= 500m)
    {
        desconto = 0.20m;
    }
    else if (subtotal >= 200m)
    {
        desconto = 0.10m;
    }
    else if (subtotal >= 100m)
    {
        desconto = 0.05m;
    }

    decimal total = subtotal - (subtotal * desconto);

    Console.WriteLine($"Desconto aplicado: {desconto:P0}");
    Console.WriteLine($"Total a pagar: R$ {total:F2}");
}
else
{
    Console.WriteLine("Valor inválido.");
}
*/
/*
Console.Write("1-Somar  2-Multiplicar  3-Sair: ");

if (!int.TryParse(Console.ReadLine(), out int opcao))
{
    Console.Write("Digite um número.");
}
else
{
    switch (opcao)
    {
        case 1:
            Console.WriteLine("Você escolheu somar.");
            break;
        case 2:
            Console.WriteLine("Você escolheu multiplicar.");
            break;
        case 3:
            Console.WriteLine("Até logo.");
            break;
        default:
            Console.WriteLine("Opção inválida.");
            break;
    }
}
*/

int soma = 0;
int numero;

do
{
    Console.Write("Digite um número (0 para parar): ");
    int.TryParse(Console.ReadLine(), out numero);
    soma += numero;
}
while (numero != 0);

Console.WriteLine($"Soma total: {soma}");