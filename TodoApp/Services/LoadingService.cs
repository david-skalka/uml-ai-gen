namespace TodoApp.Services;

public sealed class LoadingService
{
    public void Show()
    {
    }

    public void Hide()
    {
    }

    public async Task RunInLoadingAsync(Func<Task> action)
    {
        await action();
    }

    public async Task<T> RunInLoadingAsync<T>(Func<Task<T>> action)
    {
        return await action();
    }
}