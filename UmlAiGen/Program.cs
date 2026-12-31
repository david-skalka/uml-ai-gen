using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using CommandLine;
using UmlAiGen.Infrastructure;
using UmlAiGen.Services;

namespace UmlAiGen;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        var appOpts = Parser.Default.ParseArguments<AppOptions>(args).MapResult(o => o, _ => new AppOptions());
        var identity = new IdentityService();
        var http = new HttpClient(new BearerTokenHandler(identity)
        {
            InnerHandler = new HttpClientHandler()
        })
        {
            BaseAddress = new Uri(appOpts.ApiUrl.TrimEnd('/') + "/"),
            Timeout = TimeSpan.FromSeconds(30)
        };

        AppBuilder.Configure(() => new App(http, identity, new ClassicDesktopStyleApplicationLifetime()))
            .WithInterFont()
            .LogToTrace()
            .UsePlatformDetect()
            .StartWithClassicDesktopLifetime(args);
    }
}