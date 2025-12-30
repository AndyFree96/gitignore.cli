using GitIgnore.Cli.Helpers;
using GitIgnore.Cli.Services;
using Spectre.Console;
using Spectre.Console.Cli;

namespace GitIgnore.Cli.Commands
{
    public class GenCommandSettings: CommandSettings
    {
        [CommandArgument(0, "[templates]")]
        public string[] Templates { get; set; } = [];

        [CommandOption("-o|--output <output>")]
        public string Output { get; set; } = ".gitignore";
        [CommandOption("-f|--force")]
        public bool Force { get; set; } = false;
    }

    public class GenCommand : Command<GenCommandSettings>
    {
        private readonly ITemplateProvider _templateProvider;
        private readonly IGitignoreGenerator _gitignoreGenerator;

        public GenCommand(ITemplateProvider templateProvider, IGitignoreGenerator gitignoreGenerator)
        {
            _templateProvider = templateProvider;
            _gitignoreGenerator = gitignoreGenerator;
        }

        protected override int Execute(CommandContext context, GenCommandSettings settings, CancellationToken cancellationToken)
        {
            var templates = settings.Templates;

            if (templates.Length == 0)
            {
                templates = [.. AnsiConsole.Prompt(new MultiSelectionPrompt<string>()
                    .Title("选择模板")
                    .NotRequired()
                    .AddChoices(_templateProvider.ListTemplateNames()))];
            }

            if (templates.Length == 0)
            {
                AnsiConsole.MarkupLine("[yellow]未选择任何模板[/]");
                return 0;
            }

            var content = _gitignoreGenerator.Generate(templates);
            FileHelper.WriteFile(settings.Output, content, settings.Force);
            AnsiConsole.MarkupLine($"[green]:check_mark: {settings.Output} 已生成[/]");
            return 0;
        }
    }
}
