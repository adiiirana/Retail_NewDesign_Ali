namespace SmartpayFuse.Mockup;

public partial class Form1 : Form
{
    private FuseSettings _settings = new();
    private string? _lastPaymentId;

    public Form1()
    {
        InitializeComponent();
        LoadSettingsIntoUi();
        AppendLog("Smartpay Fuse mockup ready.");
        AppendLog($"API target locked to Smartpay Fuse: {FuseSettings.SandboxHost}");
        AppendLog("Portal: admin.smartpayfuse-test.barclaycard | API: api.smartpayfuse-test.barclaycard");
        AppendLog("cybersource.com is blocked — Fuse keys + Fuse host only.");
        AppendLog("Mock mode works offline. Uncheck Mock + paste Fuse REST keys to call the sandbox.");
        AppendLog("Test Visa: 4111111111111111  Exp 12/2030  CVV 123");
    }

    private void LoadSettingsIntoUi()
    {
        _settings = FuseSettings.Load();
        txtMerchantId.Text = _settings.MerchantId;
        txtKeyId.Text = _settings.KeyId;
        txtSharedSecret.Text = _settings.SharedSecret;
        txtHost.Text = _settings.RunEnvironment;
        cmbCurrency.Text = string.IsNullOrWhiteSpace(_settings.Currency) ? "GBP" : _settings.Currency;
        chkCapture.Checked = _settings.CaptureWithAuth;
        chkMock.Checked = _settings.UseMockMode;
        UpdateModeLabel();
    }

    private void SaveUiToSettings()
    {
        _settings.MerchantId = txtMerchantId.Text.Trim();
        _settings.KeyId = txtKeyId.Text.Trim();
        _settings.SharedSecret = txtSharedSecret.Text.Trim();
        _settings.RunEnvironment = FuseSettings.NormalizeFuseHost(txtHost.Text);
        txtHost.Text = _settings.RunEnvironment; // show forced Fuse host
        _settings.Currency = cmbCurrency.Text.Trim();
        _settings.CaptureWithAuth = chkCapture.Checked;
        _settings.UseMockMode = chkMock.Checked;
        _settings.Save();
        UpdateModeLabel();
    }

    private void UpdateModeLabel()
    {
        if (chkMock.Checked)
        {
            lblMode.Text = "Mode: MOCK (no network)";
            lblMode.ForeColor = Color.DarkOrange;
        }
        else
        {
            lblMode.Text = $"Mode: Smartpay Fuse sandbox → {FuseSettings.NormalizeFuseHost(txtHost.Text)}";
            lblMode.ForeColor = Color.SeaGreen;
        }
    }

    private void btnSaveSettings_Click(object? sender, EventArgs e)
    {
        SaveUiToSettings();
        AppendLog("Settings saved to fuse-settings.json");
        MessageBox.Show(this, "Settings saved.", "Smartpay Fuse Mockup",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void chkMock_CheckedChanged(object? sender, EventArgs e) => UpdateModeLabel();

    private void btnFillVisa_Click(object? sender, EventArgs e)
    {
        txtCard.Text = "4111111111111111";
        txtExpMonth.Text = "12";
        txtExpYear.Text = "2030";
        txtCvv.Text = "123";
        txtAmount.Text = "10.00";
    }

    private void btnFillMc_Click(object? sender, EventArgs e)
    {
        txtCard.Text = "5555555555554444";
        txtExpMonth.Text = "12";
        txtExpYear.Text = "2030";
        txtCvv.Text = "123";
        txtAmount.Text = "10.00";
    }

    private void btnDeclineDemo_Click(object? sender, EventArgs e)
    {
        txtCard.Text = "4111111111111111";
        txtExpMonth.Text = "12";
        txtExpYear.Text = "2030";
        txtCvv.Text = "123";
        txtAmount.Text = "10.51";
        AppendLog("Decline demo amount set (works in Mock mode; sandbox may differ).");
    }

    private async void btnCharge_Click(object? sender, EventArgs e)
    {
        SaveUiToSettings();

        if (!decimal.TryParse(txtAmount.Text.Trim(), System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.InvariantCulture, out var amount) &&
            !decimal.TryParse(txtAmount.Text.Trim(), out amount))
        {
            MessageBox.Show(this, "Enter a valid amount.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(txtCard.Text))
        {
            MessageBox.Show(this, "Enter a card number (sandbox test card).", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        SetBusy(true);
        var targetHost = FuseSettings.NormalizeFuseHost(_settings.RunEnvironment);
        AppendLog(_settings.UseMockMode
            ? $"Charging {amount:0.00} {_settings.Currency} (MOCK)..."
            : $"Charging {amount:0.00} {_settings.Currency} via Smartpay Fuse → {targetHost} ...");

        try
        {
            var service = new FusePaymentService(_settings);
            var result = await service.ChargeAsync(new ChargeRequest
            {
                Amount = amount,
                Currency = _settings.Currency,
                CardNumber = txtCard.Text,
                ExpMonth = txtExpMonth.Text.Trim(),
                ExpYear = txtExpYear.Text.Trim(),
                SecurityCode = txtCvv.Text.Trim(),
                Reference = txtReference.Text.Trim(),
                Capture = chkCapture.Checked
            });

            _lastPaymentId = result.Id;
            lblResult.Text = result.Success
                ? $"APPROVED — {result.Status}"
                : $"FAILED — {result.Status}";
            lblResult.ForeColor = result.Success ? Color.SeaGreen : Color.Firebrick;

            AppendLog($"Result: {result.Status} | Success={result.Success} | Mock={result.WasMock}");
            if (!string.IsNullOrEmpty(result.Id))
                AppendLog($"Payment ID: {result.Id}");
            if (!string.IsNullOrEmpty(result.AuthCode))
                AppendLog($"Auth code: {result.AuthCode}");
            if (!string.IsNullOrEmpty(result.MaskedPan))
                AppendLog($"Card: {result.MaskedPan}");
            if (!string.IsNullOrEmpty(result.Reason))
                AppendLog($"Detail: {result.Reason}");
            if (!string.IsNullOrWhiteSpace(result.RawJson))
                AppendLog("--- response ---" + Environment.NewLine + result.RawJson);

            if (!result.WasMock && result.Success)
                AppendLog("Check Transaction Management in the Fuse test portal.");
        }
        catch (Exception ex)
        {
            lblResult.Text = "ERROR";
            lblResult.ForeColor = Color.Firebrick;
            AppendLog("Exception: " + ex.Message);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void SetBusy(bool busy)
    {
        btnCharge.Enabled = !busy;
        btnSaveSettings.Enabled = !busy;
        UseWaitCursor = busy;
        progress.Visible = busy;
    }

    private void AppendLog(string message)
    {
        var line = $"[{DateTime.Now:HH:mm:ss}] {message}";
        if (txtLog.TextLength == 0)
            txtLog.Text = line;
        else
            txtLog.AppendText(Environment.NewLine + line);

        txtLog.SelectionStart = txtLog.TextLength;
        txtLog.ScrollToCaret();
    }

    private void btnClearLog_Click(object? sender, EventArgs e)
    {
        txtLog.Clear();
        lblResult.Text = "—";
        lblResult.ForeColor = Color.DimGray;
    }
}
