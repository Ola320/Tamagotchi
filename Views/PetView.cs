using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Tamagotch.Models;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Tamagotch.Views
{
    public static class PetView
    {
        public static void Welcome()
        {
           
            Console.OutputEncoding = Encoding.UTF8;

            Console.Clear();

            
            AnsiConsole.Write(
                new FigletText("Tamagotchi")
                    .Centered()
                    .Color(Color.HotPink));

            
            AnsiConsole.Write(
                new Markup("[dim]Dbaj o swojego zwierzaka i nie pozwol mu odejsc[/]")
                    .Centered());
            AnsiConsole.WriteLine();

            var controls = new Markup(
                "[green]ENTER[/] – start\n" +
                "[blue]←/→[/] – przegladanie zwierzakow\n" +
                "[cyan]Q[/] karm, [cyan]W[/] baw, [cyan]R[/] spi, [cyan]T[/] czysc, [cyan]Y[/] leki\n" +
                "[red]Y[/] – wyjscie");

            var panel = new Panel(controls)
            {
                Border = BoxBorder.Rounded,
                Padding = new Padding(1, 1, 1, 1),
                Header = new PanelHeader("Sterowanie", Justify.Center)
            };

            AnsiConsole.Write(new Rows(new IRenderable[] { Align.Center(panel) }));
            AnsiConsole.WriteLine();

           
            AnsiConsole.Write(new Rule("[bold yellow]Gotowy?[/]").Centered().RuleStyle("yellow"));
            AnsiConsole.MarkupLine("[grey]Nacisnij [bold green]ENTER[/], aby rozpoczac...[/]");

            
            while (Console.ReadKey(intercept: true).Key != ConsoleKey.Enter) { }

            Console.Clear();

            
            AnsiConsole.Write(new Rule("[bold aqua]Wybor zwierzaka[/]").Centered().RuleStyle("aqua"));
            AnsiConsole.MarkupLine("[grey]Uzyj [bold]←/→[/], aby przewijac. Nacisnij [bold]ENTER[/], aby wybrac.[/]");
        }

        private static string[] GetPetArt(string petType)
    {
        string[] cat = {
            "",
            "",
            "",
            @"                       |\---/|",
            @"                       | o_o |",
            @"                        \_^_/",
            @"                      ____|_|____",
            @"                     /    ---    \",
            @"                    /  /       \  \",
            @"                   (  (         )  )",
            @"                    \  \_______/  /",
            @"                     \___________/"
        };

        string[] dog = {
                "",
                "",
                "",
            @"                        /^ ^\",
            @"                       / 0 0  \",
            @"                       V\ Y /V",
            @"                        / - \",
            @"                        |    \",
            @"                       || (__V",
            @"                      //      \\",
            @"                     ((  |  |  ))",
            @"                      \\_\\__//_/",
            @"                       (______) ",
            @"                       /      \",
            @"                      /   /\   \",
            @"                      ___/  \___)"
        };

        string[] rabbit = {
                "",
                "",
                "",
            @"                     (\__/) ",
            @"                     (='.'=)",
            @"                     (  '')"
        };

        string[] fish = {
                "",
                "",
                "",
            @"                     /""*._",
            @"                  *'`    `*-.",
            @"                * ))     , , ,)",
            @"               `*-._`._(__.--*"
        };

        string[] duck = {
                "",
                "",
                "",
            @"                    __",
            @"                ___( o)>",
            @"                \ <_. )",
            @"                 `---' "
        };

        string[] dragon = {
                "",
                "",
                "",
            @"                 __====-_  _-====__",
            @"           _--^^^#####//      \\#####^^^--_",
            @"        _-^##########// (    ) \\##########^-_",
            @"       -############//  |\^^/|  \\############-",
            @"     _/############//   (@::@)   \\############\_",
            @"    /#############((     \\//     ))#############\",
            @"  -###############\\    (oo)    //###############-",
            @"  -#################\\  / U \  //#################-",
            @"  -###################\/  _  \/###################-",
            @"   -############################################-",
            @"     -######################################-",
            @"         --#############################--"
        };

        return petType switch
        {
            "Cat"    => cat,
            "Dog"    => dog,
            "Rabbit" => rabbit,
            "Fish"   => fish,
            "Duck"   => duck,
            "Dragon" => dragon,
            _       => new[] { "?? Unknown pet ??" }
        };
    }


    public static void ShowPet(string petType)
    {
        foreach (var line in GetPetArt(petType))
            Console.WriteLine(line);
    }

   
    public static void ShowColored(string petType, bool centerHorizontally = true, string? overrideColor = null)
    {
        var art = GetPetArt(petType);

        string color = overrideColor ?? petType switch
        {
            "Cat"    => "magenta",
            "Dog"    => "yellow",
            "Rabbit" => "white",
            "Fish"   => "aqua",
            "Duck"   => "green",
            "Dragon" => "red",
            _        => "grey"
        };

        int winW = Console.WindowWidth;

        foreach (var raw in art)
        {
            var line = raw ?? string.Empty;
            var safe = Markup.Escape(line); 

            if (centerHorizontally)
            {
                int pad = Math.Max(0, (winW - line.Length) / 2);
                AnsiConsole.MarkupLine($"[{color}]{new string(' ', pad)}{safe}[/]");
            }
            else
            {
                AnsiConsole.MarkupLine($"[{color}]{safe}[/]");
            }
        }
    }
      
     

        
        public static void ShowActionHelp(int left, int top)
        {
            Console.SetCursorPosition(left, top);
            Console.WriteLine("[Q] Feed  [W] Play  [E] Sleep  [R] Clean  [T] Medicate  [Y] Quit");
        }
        public static void ShowBarAt(string label, int current, int max, int left, int top)
        {
            Console.SetCursorPosition(left, top);

            
            string color = current switch
            {
                >= 7 => "green",
                >= 4 => "yellow",
                _ => "red"
            };

            
            double percent = (double)current / max;
            int filled = (int)(percent * 10);
            int empty = 10 - filled;

            string bar = new string('#', filled) + new string('-', empty);

            
            AnsiConsole.MarkupLine($"[white]{label,-11}[/]: [{color}]{bar}[/] {current,2}/{max}");
        }
    }
}
