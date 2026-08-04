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

// ============================================================================
// Aula 01 — TDE: criação do primeiro projeto .NET
// ============================================================================
// Este arquivo tem UMA linha de código. É de propósito.
//
// O objetivo de hoje não é a linha — é entender o que existe em volta dela:
// o que o comando `dotnet new console` criou, para que serve cada arquivo, e
// o que acontece entre você apertar Enter e o texto aparecer na tela.
// ============================================================================


// ----------------------------------------------------------------------------
// Vindo do Python? A tradução é esta:
// ----------------------------------------------------------------------------
//   Python                          C#
//   ------------------------------  ------------------------------------------
//   print("oi")                     Console.WriteLine("oi");
//   sem ponto e vírgula             COM ponto e vírgula no fim
//   indentação define o bloco       chaves { } definem o bloco
//   python programa.py              dotnet run  (restore → build → run)
//   um .py solto já é um programa   existe um PROJETO (o arquivo .csproj)
//   __pycache__ aparece sozinho     bin/ e obj/ aparecem sozinhos
//
// Assim como no Python, o código aqui começa direto na primeira linha do
// arquivo: não há nada que você precise escrever antes para o programa rodar.
// ----------------------------------------------------------------------------


// ----------------------------------------------------------------------------
// A única linha do programa
// ----------------------------------------------------------------------------
//   Console      → a saída padrão do programa (a "tela preta")
//   .WriteLine   → escreve o texto e pula uma linha
//   "..."        → o texto a ser escrito
//   ;            → fim da instrução
// ----------------------------------------------------------------------------
//Console.WriteLine("Meu nome é Jaqueline, e o meu projeto é sobre Gerenciador de Séries");


// ============================================================================
// TODO 1 — Personalize a mensagem
// ============================================================================
// Altere o texto DENTRO DAS ASPAS na linha acima para incluir o seu nome e
// o tema que você escolheu para o projeto do semestre.
//
// Exemplo de resultado:
//     Sou a Maria e meu projeto do semestre é um catálogo de jogos.
//
// Depois de salvar, rode `dotnet run` de novo para ver a mudança.



// ============================================================================
// TODO 2 — Experimento: quebre o programa de propósito
// ============================================================================
// Apague o ponto e vírgula do final da linha do `Console.WriteLine` e
// rode `dotnet run`.
//
// O programa não vai executar. O compilador recusa antes:
//
//     Program.cs(31,51): error CS1002: ; esperado
//
// (a mensagem sai em inglês — "; expected" — se o seu .NET estiver em inglês)
//
// Repare em três coisas:
//   1. A mensagem diz o arquivo, a linha e a coluna do problema.
//      Ler mensagem de erro é a primeira habilidade de quem programa.
//   2. O erro apareceu para VOCÊ agora, e não para o usuário depois.
//      É para isso que serve uma linguagem compilada.
//   3. `dotnet run` faz restore → build → run. O erro derrubou o build,
//      então o run nem chegou a acontecer.
//
// Depois, devolva o ponto e vírgula e rode de novo.



// ============================================================================
// PARA EXECUTAR
// ============================================================================
//   dotnet run
// ============================================================================
