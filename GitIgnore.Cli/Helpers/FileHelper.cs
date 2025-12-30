using System;
using System.Collections.Generic;
using System.Text;
using Spectre.Console;

namespace GitIgnore.Cli.Helpers
{
    public static class FileHelper
    {

        public static void WriteFile(string path, string content, bool force)
        {
            if (File.Exists(path) && !force)
            {
                var overwrite = AnsiConsole.Confirm($"文件 {path} 已存在，是否覆盖？");
                if (!overwrite)
                {
                    return;
                }
            }

            File.WriteAllText(path, content);
        }
    }
}
