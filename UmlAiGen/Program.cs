using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using CommandLine;
using UmlAiGen.Infrastructure;

namespace UmlAiGen;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        var appOpts = Parser.Default.ParseArguments<AppOptions>(args).MapResult(o => o, _ => new AppOptions());

        AppBuilder.Configure(() => new App(appOpts, new ClassicDesktopStyleApplicationLifetime()))
            .WithInterFont()
            .LogToTrace()
            .UsePlatformDetect()
            .StartWithClassicDesktopLifetime(args);
    }
}