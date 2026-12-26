using WingspanCompanion.Data;

namespace WingspanCompanion.Api;

/// <summary>
/// Keeps the catalog in memory between requests. Each request checks the version first, a single-row
/// read, so a warm container never serves an old catalog after a deploy.
/// </summary>
internal sealed class CatalogCache(ICatalogReader reader)
{
    private CatalogSnapshot? _snapshot;

    public async Task<CatalogSnapshot> GetAsync()
    {
        if (_snapshot is null || _snapshot.Version != await reader.ReadVersionAsync())
            _snapshot = await reader.ReadAsync();

        return _snapshot;
    }
}
