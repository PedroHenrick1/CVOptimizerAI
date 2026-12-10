using Microsoft.Playwright;

namespace CVOptimizerAI.Infrastructure.Pdf;

/// <summary>
/// Gerencia uma instância reutilizável e thread-safe do Chromium headless via Playwright.
/// </summary>
public sealed class PlaywrightBrowserProvider : IAsyncDisposable
{
    private readonly SemaphoreSlim _initLock = new(1, 1);
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private bool _disposed;

    public async Task<IBrowser> GetBrowserAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (_browser is { IsConnected: true })
            return _browser;

        await _initLock.WaitAsync(cancellationToken);
        try
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (_browser is { IsConnected: true })
                return _browser;

            await DisposeBrowserInternalAsync();

            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = true,
                Args = new[]
                {
                    "--no-sandbox",
                    "--disable-setuid-sandbox",
                    "--disable-dev-shm-usage",
                    "--disable-gpu"
                }
            });

            return _browser;
        }
        finally
        {
            _initLock.Release();
        }
    }

    private async Task DisposeBrowserInternalAsync()
    {
        if (_browser is not null)
        {
            try
            {
                await _browser.CloseAsync();
            }
            catch
            {
                // Ignora falhas ao fechar uma instância já desconectada.
            }

            _browser = null;
        }

        _playwright?.Dispose();
        _playwright = null;
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
            return;

        await _initLock.WaitAsync();
        try
        {
            if (_disposed)
                return;

            _disposed = true;
            await DisposeBrowserInternalAsync();
        }
        finally
        {
            _initLock.Release();
            _initLock.Dispose();
        }
    }
}
