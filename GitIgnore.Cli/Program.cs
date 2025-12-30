using GitIgnore.Cli.Commands;
using GitIgnore.Cli.Services;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console.Cli;
using System.Text;

namespace GitIgnore.Cli
{
    internal class Program
    {
        static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            var services = new ServiceCollection();

            services.AddSingleton<ITemplateProvider, LocalTemplateProvider>();
            services.AddSingleton<IGitignoreGenerator, GitignoreGenerator>();

            var app = new CommandApp(new TypeRegistrar(services));

            app.Configure(config =>
            {
                config.SetApplicationName("gitignore");

                config.AddCommand<GenCommand>("gen")
                      .WithDescription("生成.gitignore文件");

                config.AddCommand<ListCommand>("list")
                      .WithDescription("列出可用模板");

                config.AddCommand<AddCommand>("add")
                       .WithDescription("向现有 .gitignore 增量添加规则");
            });

            return app.Run(args);
        }
    }
}
