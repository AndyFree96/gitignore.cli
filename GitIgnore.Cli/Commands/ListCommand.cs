using GitIgnore.Cli.Services;
using Spectre.Console;
using Spectre.Console.Cli;
using System;
using System.Collections.Generic;
using System.Text;

namespace GitIgnore.Cli.Commands
{
    public class ListCommand : Command
    {
        private readonly ITemplateProvider _templateProvider;
        public ListCommand(ITemplateProvider templateProvider)
        {
            _templateProvider = templateProvider;
        }
        protected override int Execute(CommandContext context, CancellationToken cancellationToken)
        {
            var table = new Table().AddColumn("名称").AddColumn("描述");

            foreach (var t in _templateProvider.ListTemplates())
            {
                table.AddRow(t.Name, t.Description);
            }

            AnsiConsole.Write(table);
            return 0;
        }
    }
}
