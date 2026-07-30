namespace VisionStudio.Common;

/// <summary>
/// 可释放对象。
/// </summary>
public class DisposableObject : IDisposable
{
    private bool _isDisposed;

    public virtual void Dispose(bool disposing)
    {
        if (_isDisposed)
        {
            return;
        }

        if (disposing)
        {
            // Dispose managed state (managed objects).
        }

        // Free unmanaged resources.

        _isDisposed = true;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
