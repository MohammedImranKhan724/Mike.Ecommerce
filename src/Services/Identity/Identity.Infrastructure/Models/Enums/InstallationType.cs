namespace Identity.Infrastructure.Models.Enums;

/// <summary>
/// Only Web is issued today (Razor Pages + jQuery frontend, one browser session per login) — Mobile
/// is kept as a forward-looking value so a future native/mobile client can reuse the same
/// installation-tracked refresh-token model without a schema change.
/// </summary>
public enum InstallationType
{
    Web,
    Mobile
}
