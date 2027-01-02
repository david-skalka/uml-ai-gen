using UmlAiGen.Sdk.Automation;
using UmlAiGen.Sdk.Extensions;
using UmlAiGen.ViewModels.Login;
using UmlAiGen.Views.Login;

namespace UmlAiGen.Automation;

[AutomationView(typeof(LoginPageView))]
public sealed class LoginComponentAutomation(
    ComponentAutomation<LoginPageView, LoginPageViewModel> page)
{
    public LoginPageViewModel Vm => page.Vm;

    public async Task LoginAsync(string login, string password)
    {
        await page.Fill(x => x.LoginName, login);
        await page.Fill(x => x.Password, password);
        await page.ClickCommand(x => x.LoginCommand);
        await page.WaitForCommand(x => x.LoginCommand);
    }
}
