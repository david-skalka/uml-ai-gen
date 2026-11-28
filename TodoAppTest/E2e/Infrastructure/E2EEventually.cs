using Avalonia.Threading;

namespace TodoAppTest.E2e.Infrastructure;

internal static class E2EEventually
{
    public static async Task Assert(Func<Task> assert, int timeoutMs = 10000)
    {
        var start = Environment.TickCount64;
        Exception? last = null;
        while (Environment.TickCount64 - start <= timeoutMs)
        {
            try
            {
                await assert();
                return;
            }
            catch (Exception ex)
            {
                last = ex;
            }

            await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
            await Task.Delay(50);
        }

        throw last ?? new TimeoutException("Timed out waiting for assertion.");
    }
}
