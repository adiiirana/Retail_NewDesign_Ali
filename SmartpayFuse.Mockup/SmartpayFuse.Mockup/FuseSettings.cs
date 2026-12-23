using System.Text.Json;

namespace SmartpayFuse.Mockup;

/// <summary>
/// Smartpay Fuse (Barclaycard) sandbox credentials.
/// Saved next to the EXE as fuse-settings.json.
/// </summary>
public sealed class FuseSettings
{
    /// <summary>Resolvable sandbox API (matches admin.smartpayfuse-test.barclaycard).</summary>
    public const string SandboxHost = "api.smartpayfuse-test.barclaycard";
    public const string ProductionHost = "api.smartpayfuse.barclaycard";

    public string MerchantId { get; set; } = "";
    public string KeyId { get; set; } = "";
    public string SharedSecret { get; set; } = "";

    /// <summary>Always a Smartpay Fuse host — never cybersource.com.</summary>
    public string RunEnvironment { get; set; } = SandboxHost;

    public string Currency { get; set; } = "GBP";
    public bool CaptureWithAuth { get; set; } = true;
    public bool UseMockMode { get; set; } = true;

    private static string FilePath =>
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "fuse-settings.json");

    public static FuseSettings Load()
    {
        try
        {
            FuseSettings settings;
            if (!File.Exists(FilePath))
                settings = new FuseSettings();
            else
            {
                var json = File.ReadAllText(FilePath);
                settings = JsonSerializer.Deserialize<FuseSettings>(json) ?? new FuseSettings();
            }

            settings.RunEnvironment = NormalizeFuseHost(settings.RunEnvironment);
            return settings;
        }
        catch
        {
            return new FuseSettings();
        }
    }

    public void Save()
    {
        RunEnvironment = NormalizeFuseHost(RunEnvironment);
        var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(FilePath, json);
    }

    /// <summary>
    /// Forces Smartpay Fuse hosts only. Rejects cybersource.com and unknown hosts.
    /// </summary>
    public static string NormalizeFuseHost(string? host)
    {
        host = (host ?? "").Trim();
        if (host.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            host = host["https://".Length..];
        if (host.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
            host = host["http://".Length..];
        host = host.TrimEnd('/');

        if (string.IsNullOrWhiteSpace(host))
            return SandboxHost;

        if (host.Contains("cybersource.com", StringComparison.OrdinalIgnoreCase))
            return SandboxHost;

        // Old FAQ hostname does not resolve in DNS — map to the working test host.
        if (host.Equals("apitest.smartpayfuse.barclaycard", StringComparison.OrdinalIgnoreCase) ||
            host.Equals("apitest.smartpayfuse-test.barclaycard", StringComparison.OrdinalIgnoreCase))
            return SandboxHost;

        if (host.Equals(SandboxHost, StringComparison.OrdinalIgnoreCase) ||
            host.Equals(ProductionHost, StringComparison.OrdinalIgnoreCase) ||
            host.EndsWith("smartpayfuse.barclaycard", StringComparison.OrdinalIgnoreCase) ||
            host.EndsWith("smartpayfuse-test.barclaycard", StringComparison.OrdinalIgnoreCase))
            return host;

        // Unknown → sandbox Fuse (safe default for this mockup)
        return SandboxHost;
    }

    public bool IsSmartpayFuseHost
    {
        get
        {
            var h = NormalizeFuseHost(RunEnvironment);
            return h.Contains("smartpayfuse", StringComparison.OrdinalIgnoreCase)
                   && h.Contains("barclaycard", StringComparison.OrdinalIgnoreCase);
        }
    }
}
