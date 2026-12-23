namespace SmartpayFuse.Mockup;

public sealed class ChargeRequest
{
    public decimal Amount { get; init; }
    public string Currency { get; init; } = "GBP";
    public string CardNumber { get; init; } = "";
    public string ExpMonth { get; init; } = "12";
    public string ExpYear { get; init; } = "2030";
    public string? SecurityCode { get; init; }
    public string Reference { get; init; } = "";
    public bool Capture { get; init; } = true;

    public string FirstName { get; init; } = "Test";
    public string LastName { get; init; } = "Customer";
    public string Address1 { get; init; } = "1 Test Street";
    public string City { get; init; } = "London";
    public string PostalCode { get; init; } = "SW1A 1AA";
    public string Country { get; init; } = "GB";
    public string Email { get; init; } = "test@example.com";
    public string Phone { get; init; } = "02079460000";
}

public sealed class ChargeResult
{
    public bool Success { get; init; }
    public string Status { get; init; } = "";
    public string? Id { get; init; }
    public string? ReconciliationId { get; init; }
    public string? AuthCode { get; init; }
    public string? MaskedPan { get; init; }
    public string? Reason { get; init; }
    public string RawJson { get; init; } = "";
    public bool WasMock { get; init; }
}
