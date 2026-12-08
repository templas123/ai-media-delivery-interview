using System.Runtime.InteropServices;
using System.Text.Json;

namespace MediaDelivery.Api.Runtime;

// Loads the shared media library listed in runtime/manifest.json and exposes its exports.
internal sealed class MediaRuntime
{
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int ConfigureFn([MarshalAs(UnmanagedType.LPUTF8Str)] string originRoot, [MarshalAs(UnmanagedType.LPUTF8Str)] string edgeRoot);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int OpenFn([MarshalAs(UnmanagedType.LPUTF8Str)] string mediaId, [MarshalAs(UnmanagedType.LPUTF8Str)] string? edge, out IntPtr handle);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int ReadFn(IntPtr handle, byte[] buffer, nuint size, out nuint read);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void CloseFn(IntPtr handle);

    public const int Ok = 0;
    public const int NotFound = 1;
    public const int EdgeUnavailable = 2;
    public const int IoError = 3;
    public const int InvalidArgument = 4;

    private readonly OpenFn _open;
    private readonly ReadFn _read;
    private readonly CloseFn _close;

    public MediaRuntime(string originRoot, string edgeRoot)
    {
        var runtimeDir = Path.Combine(AppContext.BaseDirectory, "runtime");
        using var manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(runtimeDir, "manifest.json")));
        var rid = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "win-x64" : "linux-x64";
        var file = manifest.RootElement.GetProperty("platforms").GetProperty(rid).GetString()!;

        var library = NativeLibrary.Load(Path.Combine(runtimeDir, file));
        _open = Marshal.GetDelegateForFunctionPointer<OpenFn>(NativeLibrary.GetExport(library, "media_open"));
        _read = Marshal.GetDelegateForFunctionPointer<ReadFn>(NativeLibrary.GetExport(library, "media_read"));
        _close = Marshal.GetDelegateForFunctionPointer<CloseFn>(NativeLibrary.GetExport(library, "media_close"));

        var configure = Marshal.GetDelegateForFunctionPointer<ConfigureFn>(NativeLibrary.GetExport(library, "media_configure"));
        configure(originRoot, edgeRoot);
    }

    public int Open(string mediaId, string? edge, out IntPtr handle) => _open(mediaId, edge, out handle);

    public int Read(IntPtr handle, byte[] buffer, out int bytesRead)
    {
        var status = _read(handle, buffer, (nuint)buffer.Length, out var read);
        bytesRead = (int)read;
        return status;
    }

    public void Close(IntPtr handle) => _close(handle);
}
