using System.Threading.Tasks;

namespace Counter;

public partial class NameEntryPage : ContentPage
{
    private TaskCompletionSource<string?>? _tcs;

    public NameEntryPage()
    {
        InitializeComponent();
    }

    public static async Task<string?> GetNameAsync()
    {
        var page = new NameEntryPage();
        page._tcs = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);
        await Shell.Current.Navigation.PushModalAsync(page);
        var result = await page._tcs.Task;
        return result;
    }

    void OnCreateClicked(object sender, EventArgs e)
    {
        var name = string.IsNullOrWhiteSpace(NameEntry?.Text) ? string.Empty : NameEntry.Text.Trim();
        _tcs?.TrySetResult(name);
        _ = Shell.Current.Navigation.PopModalAsync();
    }

    void OnCancelClicked(object sender, EventArgs e)
    {
        _tcs?.TrySetResult(null);
        _ = Shell.Current.Navigation.PopModalAsync();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        // If the page is dismissed by the system/back button, ensure the Task completes.
        if (_tcs is not null && !_tcs.Task.IsCompleted)
            _tcs.TrySetResult(null);
    }
}