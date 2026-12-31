using System.Reactive.Linq;
using System.Reactive.Threading.Tasks;

namespace UmlAiGen.Sdk.Extensions;

public static class ObservableExtensions
{
    public static Task WaitUntilAsync(
        Func<CancellationToken, Task<bool>> probe,
        TimeSpan interval,
        TimeSpan timeout,
        Func<Exception> timeoutError,
        CancellationToken ct = default) =>
        Observable.Timer(TimeSpan.Zero, interval)
            .SelectMany(_ => Observable.FromAsync(() => probe(ct))
                .Catch((Exception ex) => ex is OperationCanceledException
                    ? Observable.Throw<bool>(ex)
                    : Observable.Empty<bool>()))
            .Where(ok => ok)
            .Take(1)
            .Timeout(timeout)
            .Catch<bool, TimeoutException>(_ => Observable.Throw<bool>(timeoutError()))
            .ToTask(ct);

    public static Task WaitUntilAsync(
        Func<CancellationToken, Task<bool>> probe,
        int timeoutMs,
        int delayMs = 50,
        string msg = "Timed out waiting.",
        CancellationToken ct = default) =>
        WaitUntilAsync(
            probe,
            TimeSpan.FromMilliseconds(delayMs),
            TimeSpan.FromMilliseconds(timeoutMs),
            () => new TimeoutException(msg),
            ct);
}
