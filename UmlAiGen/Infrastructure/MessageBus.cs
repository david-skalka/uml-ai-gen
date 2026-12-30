using System.Reactive.Linq;
using System.Reactive.Subjects;

namespace UmlAiGen.Infrastructure;

public sealed class MessageBus
{
    private readonly Subject<object> _subject = new();

    public void SendMessage<T>(T message)
    {
        if (message is null)
            return;
        _subject.OnNext(message);
    }

    public IObservable<T> Listen<T>()
    {
        return _subject.OfType<T>().AsObservable();
    }
}

public sealed record AuthChangedMessage;

public sealed record CloseLoadingMessage;