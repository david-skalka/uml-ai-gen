using System.Collections.ObjectModel;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UmlAiGen.Infrastructure;
using UmlAiGen.Services;

namespace UmlAiGen.ViewModels.Gallery;

public partial class GalleryPageViewModel : ObservableObject, INavigationAware
{
    private readonly IUmlAiGenApi _api;

    [ObservableProperty] private ObservableCollection<GalleryItemDto> _items = [];

    [ObservableProperty] private int _resultCount;

    public GalleryPageViewModel(
        IUmlAiGenApi api,
        Func<string, CancellationToken, Task<byte[]>> fetch,
        CommandFactory commandFactory)
    {
        _api = api;
        Fetch = fetch;
        LoadCommand = commandFactory.CreateFromTask(LoadAsync, nameof(GalleryPageViewModel), nameof(LoadCommand));
    }

    public Func<string, CancellationToken, Task<byte[]>> Fetch { get; }

    public IAsyncRelayCommand LoadCommand { get; }

    public void OnNavigatedTo(NavigationContext navigationContext) => LoadCommand.Execute(null);

    public void OnNavigatedFrom(NavigationContext navigationContext)
    {
    }

    public bool IsNavigationTarget(NavigationContext navigationContext) => true;

    private async Task LoadAsync()
    {
        var items = await _api.GalleryGetAllAsync();
        await Dispatcher.UIThread.InvokeAsync(() => Items = [.. items]);
    }

    partial void OnItemsChanged(ObservableCollection<GalleryItemDto> value)
    {
        ResultCount = value.Count;
    }
}
