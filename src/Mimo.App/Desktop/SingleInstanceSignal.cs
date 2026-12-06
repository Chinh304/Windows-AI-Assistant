using System.IO.Pipes;

namespace Mimo.App.Desktop;

/// <summary>Local, same-user activation channel, independent of window visibility/styles.</summary>
internal sealed class SingleInstanceSignal : IDisposable
{
    private readonly CancellationTokenSource stop = new();
    private readonly Task listener;

    public SingleInstanceSignal(string name, Action activate)
    {
        listener = Task.Run(async () =>
        {
            while (!stop.IsCancellationRequested)
            {
                try
                {
                    using var server = new NamedPipeServerStream(name, PipeDirection.In, 1,
                        PipeTransmissionMode.Byte, PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
                    await server.WaitForConnectionAsync(stop.Token).ConfigureAwait(false);
                    using var readTimeout = CancellationTokenSource.CreateLinkedTokenSource(stop.Token);
                    readTimeout.CancelAfter(TimeSpan.FromSeconds(2));
                    var buffer = new byte[1];
                    if (await server.ReadAsync(buffer, readTimeout.Token).ConfigureAwait(false) == 1 && buffer[0] == 1)
                        activate();
                }
                catch (OperationCanceledException) { }
                catch (IOException)
                {
                    try { await Task.Delay(150, stop.Token).ConfigureAwait(false); }
                    catch (OperationCanceledException) { }
                }
            }
        });
    }

    public static bool TryActivate(string name)
    {
        try
        {
            using var client = new NamedPipeClientStream(".", name, PipeDirection.Out,
                PipeOptions.CurrentUserOnly);
            client.Connect(1500);
            client.WriteByte(1);
            client.Flush();
            return true;
        }
        catch (Exception ex) when (ex is IOException or TimeoutException or UnauthorizedAccessException)
        { return false; }
    }

    public void Dispose()
    {
        stop.Cancel();
        listener.GetAwaiter().GetResult();
        stop.Dispose();
    }
}
