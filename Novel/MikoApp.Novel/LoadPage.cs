using Miko.Components;

namespace MikoApp.Novel;
public abstract class LoadPage : ComponentBase
{
    private CancellationTokenSource? _request;
    protected string? Error { get; private set; }
    protected bool Busy { get; private set; }
    protected async Task Load<T>(Func<CancellationToken,Task<T>> fetch, Action<T> accept)
    {
        _request?.Cancel();
        using var request = new CancellationTokenSource();
        _request = request;
        Busy = true;
        Error = null;
        StateHasChanged();
        try
        {
            var result = await fetch(request.Token);
            if (!request.IsCancellationRequested) accept(result);
        }
        catch (OperationCanceledException) when (request.IsCancellationRequested) { }
        catch (Exception ex) { if (!request.IsCancellationRequested) Error = ex.Message; }
        finally
        {
            if (ReferenceEquals(_request, request))
            {
                _request = null;
                Busy = false;
                StateHasChanged();
            }
        }
    }
    protected override void OnDispose() { _request?.Cancel(); _request = null; base.OnDispose(); }
}
