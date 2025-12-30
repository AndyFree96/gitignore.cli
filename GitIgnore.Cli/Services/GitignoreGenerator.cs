using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace GitIgnore.Cli.Services
{
    public class GitignoreGenerator : IGitignoreGenerator
    {
        private readonly ITemplateProvider _templateProvider;

        public GitignoreGenerator(ITemplateProvider templateProvider)
        {
            _templateProvider = templateProvider;
        }

        public void AppendToExisting(string gitignorePath, IEnumerable<string> templates)
        {
            if (!File.Exists(gitignorePath))
            {
                throw new FileNotFoundException($"{gitignorePath} 文件不存在");
            }

            var existingLines = File.ReadAllLines(gitignorePath)
            .Select(l => l.Trim())
            .Where(l => !string.IsNullOrWhiteSpace(l))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var toAppend = new List<string>();

            foreach (var template in templates)
            {
                var content = _templateProvider.LoadTemplate(template);

                var newLines = content.Split(["\r\n", "\n", "\r"], StringSplitOptions.None)
                    .Select(l => l.Trim())
                    .Where(l =>
                        !string.IsNullOrWhiteSpace(l) &&
                        !existingLines.Contains(l))
                    .ToList();

                if (newLines.Count == 0)
                    continue;

                toAppend.Add(string.Empty);
                toAppend.Add($"# === Added by gitignore add ({template}) ===");
                toAppend.AddRange(newLines);
            }

            if (toAppend.Count == 0)
            {
                AnsiConsole.MarkupLine("[yellow]没有需要新增的规则[/]");
                return;
            }

            File.AppendAllLines(gitignorePath, toAppend);

            AnsiConsole.MarkupLine(
                $"[green]:check_mark: 已追加 {toAppend.Count} 行规则[/]");
        }

        public string Generate(IEnumerable<string> templates)
        {
            var lines = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var template in templates)
            {
                var content = _templateProvider.LoadTemplate(template);
                foreach (var line in content.Split(["\r\n", "\n", "\r"], StringSplitOptions.None))
                {
                    var trimmedLine = line.Trim();
                    if (string.IsNullOrEmpty(trimmedLine))
                    {
                        continue;
                    }

                    lines.Add(trimmedLine);
                }
            }

            return string.Join(Environment.NewLine, lines.OrderBy(l => l));
        }
    }
}
