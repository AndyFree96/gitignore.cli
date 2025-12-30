using GitIgnore.Cli.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GitIgnore.Cli.Services
{
    public class LocalTemplateProvider : ITemplateProvider
    {
        private readonly string _templateDirectory;

        public LocalTemplateProvider()
        {
            _templateDirectory = Path.Combine(AppContext.BaseDirectory, "Templates");
        }

        public IReadOnlyList<string> ListTemplateNames() => [.. ListTemplates().Select(t => t.Name)];

        public IReadOnlyList<TemplateInfo> ListTemplates()
        {
            if (!Directory.Exists(_templateDirectory))
            {
                return [];
            }

            return [.. Directory.GetFiles(_templateDirectory, "*.gitignore")
                .Select(filePath => new TemplateInfo
                {
                    Name = Path.GetFileNameWithoutExtension(filePath),
                    Description = $"{Path.GetFileNameWithoutExtension(filePath)} 项目模版",
                    FilePath = filePath
                })];
        }

        public string LoadTemplate(string name)
        {
            var filePath = Path.Combine(_templateDirectory, $"{name}.gitignore");
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"模板不存在: {name}");
            }
            return File.ReadAllText(filePath);
        }
    }
}
