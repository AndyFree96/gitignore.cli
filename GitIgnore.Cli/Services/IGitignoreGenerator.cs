using System;
using System.Collections.Generic;
using System.Text;

namespace GitIgnore.Cli.Services
{
    public interface IGitignoreGenerator
    {
        string Generate(IEnumerable<string> templates);
        void AppendToExisting(string gitignorePath, IEnumerable<string> templates);
    }
}
