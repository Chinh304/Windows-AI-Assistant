using System.IO.Pipes;

namespace Mimo.App.Desktop;

/// <summary>Local, same-user activation channel, independent of window visibility/styles.</summary>
internal sealed class SingleInstanceSignal : IDisposable
{
    private readonly CancellationTokenSource stop = new();
    private readonly Task listener;

    public SingleInstanceSignal(string name, Action activate)
    {
        // Create the pipe synchronously: a cold/busy thread pool must not delay availability.
        var server = new NamedPipeServerStream(name, PipeDirection.In, 1,
            PipeTransmissionMode.Byte, PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
        listener = ListenAsync(server, activate);
    }

    private async Task ListenAsync(NamedPipeServerStream server, Action activate)
    {
        using (server)
        {
            while (!stop.IsCancellationRequested)
            {
                var requested = false;
                try
                {
                    await server.WaitForConnectionAsync(stop.Token).ConfigureAwait(false);
                    using var readTimeout = CancellationTokenSource.CreateLinkedTokenSource(stop.Token);
                    readTimeout.CancelAfter(TimeSpan.FromSeconds(2));
                    var buffer = new byte[1];
                    requested = await server.ReadAsync(buffer, readTimeout.Token).ConfigureAwait(false) == 1 && buffer[0] == 1;
                }
                catch (OperationCanceledException) { }
                catch (IOException)
                {
                    try { await Task.Delay(150, stop.Token).ConfigureAwait(false); }
                    catch (OperationCanceledException) { }
                }
                finally
                {
                    // Keep the named pipe instance alive between clients. Disconnect before notifying
                    // the UI so a rapid second launch cannot bind to the previous connection.
                    if (server.IsConnected)
                    {
                        try { server.Disconnect(); }
                        catch (IOException) { }
                    }
                }
                if (requested && !stop.IsCancellationRequested) activate();
            }
        }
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
