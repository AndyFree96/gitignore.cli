using System;
using System.Collections.Generic;
using System.Text;

namespace GitIgnore.Cli.Models
{
    public class TemplateInfo
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
    }
}
