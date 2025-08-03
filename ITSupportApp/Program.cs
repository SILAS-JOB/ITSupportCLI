using System;
using System.Linq;
using System.Diagnostics;
using System.ComponentModel.Design;
using Spectre.Console;
using ITSupportApp.Commands;


namespace ITSupportApp
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                AnsiConsole.Clear();
                AnsiConsole.MarkupLine("[bold yellow]=== Suporte Técnico N1 CLI ===[/]");

                var option = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Escolha uma opção:")
                        .AddChoices(new[]
                        {
                            "1. Testar Conexão (Ping)",
                            "2. Ver informações de rede",
                            "0. Sair"
                        }));
                switch (option[0])
                {
                    case '1':
                        PingCommand.Run();
                        break;
                    default:
                        AnsiConsole.MarkupLine("[red]Opção Inválida[/]");
                        break;
                }

                AnsiConsole.MarkupLine("\n[grey]Pressione qualquer tecla para voltar ao menu ...[/]");
                Console.ReadKey(true);
            }
        }
    }
}


