using System.Security.Cryptography;
using System.Text.Json;
using WingspanCompanion.Domain.Catalog;

namespace WingspanCompanion.Data;

public static class CatalogVersion
{
    /// <summary>A short hash of the goals' content, so it changes exactly when the catalog does.</summary>
    public static string Compute(IEnumerable<Goal> goals)
    {
        var json = JsonSerializer.SerializeToUtf8Bytes(goals.OrderBy(goal => goal.Id, StringComparer.Ordinal));
        return Convert.ToHexStringLower(SHA256.HashData(json))[..12];
    }
}
