using GitIgnore.Cli.Services;
using Spectre.Console;
using Spectre.Console.Cli;
using System;
using System.Collections.Generic;
using System.Text;

namespace GitIgnore.Cli.Commands
{

    public class AddCommandSettings : CommandSettings
    {
        [CommandArgument(0, "[templates]")]
        public string[] Templates { get; set; } = [];

        [CommandOption("-f|--file")]
        public string File { get; set; } = ".gitignore";
    }

    public class AddCommand : Command<AddCommandSettings>
    {
        private readonly ITemplateProvider _provider;
        private readonly IGitignoreGenerator _generator;

        public AddCommand(
            ITemplateProvider provider,
            IGitignoreGenerator generator)
        {
            _provider = provider;
            _generator = generator;
        }

        protected override int Execute(CommandContext context, AddCommandSettings settings, CancellationToken cancellationToken)
        {
            var templates = settings.Templates;

            if (templates.Length == 0)
            {
                templates = AnsiConsole.Prompt(
                    new MultiSelectionPrompt<string>()
                        .Title("选择要添加的模板")
                        .NotRequired()
                        .AddChoices(_provider.ListTemplateNames())
                ).ToArray();
            }

            if (templates.Length == 0)
            {
                AnsiConsole.MarkupLine("[yellow]未选择任何模板[/]");
                return 0;
            }

            try
            {
                _generator.AppendToExisting(settings.File, templates);
            }
            catch (FileNotFoundException ex)
            {
                AnsiConsole.MarkupLine($"[red]{ex.Message}[/]");
                return -1;
            }

            return 0;
        }
    }
}
