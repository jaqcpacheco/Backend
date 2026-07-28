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
Console.WriteLine("Meu nome é Jaqueline, e o meu projeto é sobre Gerenciador de Séries");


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
