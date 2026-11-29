using System.Runtime.InteropServices;
using WinPurge.Core.Localization;

namespace WinPurge.Core.Categories;

public sealed class RecycleBinCategory : IJunkCategory
{
    public string Id => "recycle-bin";
    public string Name => LocalizationManager.T("category.recycle-bin.name");
    public string Description => LocalizationManager.T("category.recycle-bin.description");
    public JunkRisk Risk => JunkRisk.Caution;
    public bool RequiresAdmin => false;
    public bool RecommendedByDefault => false;

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern int SHQueryRecycleBin(string? pszRootPath, ref SHQUERYRBINFO pSHQueryRBInfo);

    [DllImport("shell32.dll")]
    private static extern int SHEmptyRecycleBin(IntPtr hwnd, string? pszRootPath, uint dwFlags);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct SHQUERYRBINFO
    {
        public int cbSize;
        public long i64Size;
        public long i64NumItems;
    }

    private const uint SHERB_NOCONFIRMATION = 0x1;
    private const uint SHERB_NOPROGRESSUI = 0x2;
    private const uint SHERB_NOSOUND = 0x4;

    public Task<CategoryScanInfo> ScanAsync(CancellationToken ct = default) =>
        Task.Run(() =>
        {
            var info = new SHQUERYRBINFO { cbSize = Marshal.SizeOf<SHQUERYRBINFO>() };
            var hr = SHQueryRecycleBin(null, ref info);
            return hr == 0
                ? new CategoryScanInfo { SizeBytes = info.i64Size, ItemCount = (int)info.i64NumItems }
                : new CategoryScanInfo();
        }, ct);

    public Task<CategoryCleanResult> CleanAsync(CancellationToken ct = default) =>
        Task.Run(() =>
        {
            var before = QuerySize();
            var hr = SHEmptyRecycleBin(IntPtr.Zero, null, SHERB_NOCONFIRMATION | SHERB_NOPROGRESSUI | SHERB_NOSOUND);

            var result = new CategoryCleanResult();
            if (hr == 0 || hr == unchecked((int)0x8000FFFF))
                result.FreedBytes = before;
            else
                result.Errors.Add(string.Format(LocalizationManager.T("error.recycle-bin.hresult"), hr));

            return result;
        }, ct);

    private static long QuerySize()
    {
        var info = new SHQUERYRBINFO { cbSize = Marshal.SizeOf<SHQUERYRBINFO>() };
        return SHQueryRecycleBin(null, ref info) == 0 ? info.i64Size : 0;
    }
}
