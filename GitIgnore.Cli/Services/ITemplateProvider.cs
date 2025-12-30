using GitIgnore.Cli.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GitIgnore.Cli.Services
{
    public interface ITemplateProvider
    {
        IReadOnlyList<TemplateInfo> ListTemplates();
        IReadOnlyList<string> ListTemplateNames();
        string LoadTemplate(string name);
    }
}
