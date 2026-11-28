using TodoApp.Services;
using TodoApp.Views.Login;

namespace TodoApp.Infrastructure;

public class AppNavigator(IRegionManager regionManager, IdentityService identity)
{
    private static bool RequiresAuth(string viewName)
    {
        return !string.Equals(viewName, nameof(LoginPageView), StringComparison.Ordinal);
    }

    public void Navigate(string viewName)
    {
        if (RequiresAuth(viewName) && !identity.IsAuthenticated)
        {
            regionManager.RequestNavigate(RegionNames.ContentRegion, nameof(LoginPageView));
            return;
        }

        regionManager.RequestNavigate(RegionNames.ContentRegion, viewName);
    }
}