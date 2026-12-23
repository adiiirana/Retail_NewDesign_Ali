#nullable enable
namespace SmartpayFuse.Mockup;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        grpSettings = new GroupBox();
        btnSaveSettings = new Button();
        chkMock = new CheckBox();
        chkCapture = new CheckBox();
        txtHost = new TextBox();
        lblHost = new Label();
        txtSharedSecret = new TextBox();
        lblSecret = new Label();
        txtKeyId = new TextBox();
        lblKeyId = new Label();
        txtMerchantId = new TextBox();
        lblMerchant = new Label();
        lblMode = new Label();
        grpPayment = new GroupBox();
        btnDeclineDemo = new Button();
        btnFillMc = new Button();
        btnFillVisa = new Button();
        btnCharge = new Button();
        cmbCurrency = new ComboBox();
        lblCurrency = new Label();
        txtReference = new TextBox();
        lblReference = new Label();
        txtCvv = new TextBox();
        lblCvv = new Label();
        txtExpYear = new TextBox();
        lblExpYear = new Label();
        txtExpMonth = new TextBox();
        lblExpMonth = new Label();
        txtCard = new TextBox();
        lblCard = new Label();
        txtAmount = new TextBox();
        lblAmount = new Label();
        lblResult = new Label();
        progress = new ProgressBar();
        btnClearLog = new Button();
        txtLog = new TextBox();
        lblHint = new Label();
        grpSettings.SuspendLayout();
        grpPayment.SuspendLayout();
        SuspendLayout();
        //
        // grpSettings
        //
        grpSettings.Controls.Add(btnSaveSettings);
        grpSettings.Controls.Add(chkMock);
        grpSettings.Controls.Add(chkCapture);
        grpSettings.Controls.Add(txtHost);
        grpSettings.Controls.Add(lblHost);
        grpSettings.Controls.Add(txtSharedSecret);
        grpSettings.Controls.Add(lblSecret);
        grpSettings.Controls.Add(txtKeyId);
        grpSettings.Controls.Add(lblKeyId);
        grpSettings.Controls.Add(txtMerchantId);
        grpSettings.Controls.Add(lblMerchant);
        grpSettings.Location = new Point(16, 12);
        grpSettings.Name = "grpSettings";
        grpSettings.Size = new Size(760, 168);
        grpSettings.TabIndex = 0;
        grpSettings.TabStop = false;
        grpSettings.Text = "Smartpay Fuse sandbox (NOT cybersource.com) — Key Management in Fuse portal";
        //
        // lblMerchant
        //
        lblMerchant.AutoSize = true;
        lblMerchant.Location = new Point(16, 28);
        lblMerchant.Name = "lblMerchant";
        lblMerchant.Size = new Size(70, 15);
        lblMerchant.Text = "Merchant ID";
        //
        // txtMerchantId
        //
        txtMerchantId.Location = new Point(120, 25);
        txtMerchantId.Name = "txtMerchantId";
        txtMerchantId.PlaceholderText = "e.g. 7867123_1789751960";
        txtMerchantId.Size = new Size(320, 23);
        txtMerchantId.TabIndex = 1;
        //
        // lblKeyId
        //
        lblKeyId.AutoSize = true;
        lblKeyId.Location = new Point(16, 58);
        lblKeyId.Name = "lblKeyId";
        lblKeyId.Size = new Size(38, 15);
        lblKeyId.Text = "Key ID";
        //
        // txtKeyId
        //
        txtKeyId.Location = new Point(120, 55);
        txtKeyId.Name = "txtKeyId";
        txtKeyId.Size = new Size(320, 23);
        txtKeyId.TabIndex = 2;
        //
        // lblSecret
        //
        lblSecret.AutoSize = true;
        lblSecret.Location = new Point(16, 88);
        lblSecret.Name = "lblSecret";
        lblSecret.Size = new Size(80, 15);
        lblSecret.Text = "Shared secret";
        //
        // txtSharedSecret
        //
        txtSharedSecret.Location = new Point(120, 85);
        txtSharedSecret.Name = "txtSharedSecret";
        txtSharedSecret.Size = new Size(480, 23);
        txtSharedSecret.TabIndex = 3;
        txtSharedSecret.UseSystemPasswordChar = true;
        //
        // lblHost
        //
        lblHost.AutoSize = true;
        lblHost.Location = new Point(16, 118);
        lblHost.Name = "lblHost";
        lblHost.Size = new Size(95, 15);
        lblHost.Text = "Run environment";
        //
        // txtHost
        //
        txtHost.Location = new Point(120, 115);
        txtHost.Name = "txtHost";
        txtHost.Size = new Size(320, 23);
        txtHost.TabIndex = 4;
        txtHost.Text = "api.smartpayfuse-test.barclaycard";
        //
        // chkCapture
        //
        chkCapture.AutoSize = true;
        chkCapture.Checked = true;
        chkCapture.CheckState = CheckState.Checked;
        chkCapture.Location = new Point(460, 27);
        chkCapture.Name = "chkCapture";
        chkCapture.Size = new Size(150, 19);
        chkCapture.TabIndex = 5;
        chkCapture.Text = "Capture with auth (sale)";
        chkCapture.UseVisualStyleBackColor = true;
        //
        // chkMock
        //
        chkMock.AutoSize = true;
        chkMock.Checked = true;
        chkMock.CheckState = CheckState.Checked;
        chkMock.Location = new Point(460, 57);
        chkMock.Name = "chkMock";
        chkMock.Size = new Size(250, 19);
        chkMock.TabIndex = 6;
        chkMock.Text = "Mock mode (no API — UI / till flow only)";
        chkMock.UseVisualStyleBackColor = true;
        chkMock.CheckedChanged += chkMock_CheckedChanged;
        //
        // btnSaveSettings
        //
        btnSaveSettings.Location = new Point(460, 112);
        btnSaveSettings.Name = "btnSaveSettings";
        btnSaveSettings.Size = new Size(140, 28);
        btnSaveSettings.TabIndex = 7;
        btnSaveSettings.Text = "Save settings";
        btnSaveSettings.UseVisualStyleBackColor = true;
        btnSaveSettings.Click += btnSaveSettings_Click;
        //
        // grpPayment
        //
        grpPayment.Controls.Add(btnDeclineDemo);
        grpPayment.Controls.Add(btnFillMc);
        grpPayment.Controls.Add(btnFillVisa);
        grpPayment.Controls.Add(btnCharge);
        grpPayment.Controls.Add(cmbCurrency);
        grpPayment.Controls.Add(lblCurrency);
        grpPayment.Controls.Add(txtReference);
        grpPayment.Controls.Add(lblReference);
        grpPayment.Controls.Add(txtCvv);
        grpPayment.Controls.Add(lblCvv);
        grpPayment.Controls.Add(txtExpYear);
        grpPayment.Controls.Add(lblExpYear);
        grpPayment.Controls.Add(txtExpMonth);
        grpPayment.Controls.Add(lblExpMonth);
        grpPayment.Controls.Add(txtCard);
        grpPayment.Controls.Add(lblCard);
        grpPayment.Controls.Add(txtAmount);
        grpPayment.Controls.Add(lblAmount);
        grpPayment.Location = new Point(16, 192);
        grpPayment.Name = "grpPayment";
        grpPayment.Size = new Size(760, 168);
        grpPayment.TabIndex = 1;
        grpPayment.TabStop = false;
        grpPayment.Text = "Payment (till mockup)";
        //
        // lblAmount
        //
        lblAmount.AutoSize = true;
        lblAmount.Location = new Point(16, 30);
        lblAmount.Name = "lblAmount";
        lblAmount.Size = new Size(51, 15);
        lblAmount.Text = "Amount";
        //
        // txtAmount
        //
        txtAmount.Location = new Point(90, 27);
        txtAmount.Name = "txtAmount";
        txtAmount.Size = new Size(100, 23);
        txtAmount.TabIndex = 10;
        txtAmount.Text = "10.00";
        //
        // lblCurrency
        //
        lblCurrency.AutoSize = true;
        lblCurrency.Location = new Point(210, 30);
        lblCurrency.Name = "lblCurrency";
        lblCurrency.Size = new Size(53, 15);
        lblCurrency.Text = "Currency";
        //
        // cmbCurrency
        //
        cmbCurrency.DropDownStyle = ComboBoxStyle.DropDown;
        cmbCurrency.Items.AddRange(new object[] { "GBP", "EUR", "USD" });
        cmbCurrency.Location = new Point(275, 27);
        cmbCurrency.Name = "cmbCurrency";
        cmbCurrency.Size = new Size(80, 23);
        cmbCurrency.TabIndex = 11;
        cmbCurrency.Text = "GBP";
        //
        // lblReference
        //
        lblReference.AutoSize = true;
        lblReference.Location = new Point(380, 30);
        lblReference.Name = "lblReference";
        lblReference.Size = new Size(60, 15);
        lblReference.Text = "Reference";
        //
        // txtReference
        //
        txtReference.Location = new Point(450, 27);
        txtReference.Name = "txtReference";
        txtReference.PlaceholderText = "optional till txn id";
        txtReference.Size = new Size(180, 23);
        txtReference.TabIndex = 12;
        //
        // lblCard
        //
        lblCard.AutoSize = true;
        lblCard.Location = new Point(16, 68);
        lblCard.Name = "lblCard";
        lblCard.Size = new Size(58, 15);
        lblCard.Text = "Card no.";
        //
        // txtCard
        //
        txtCard.Location = new Point(90, 65);
        txtCard.Name = "txtCard";
        txtCard.Size = new Size(220, 23);
        txtCard.TabIndex = 13;
        txtCard.Text = "4111111111111111";
        //
        // lblExpMonth
        //
        lblExpMonth.AutoSize = true;
        lblExpMonth.Location = new Point(330, 68);
        lblExpMonth.Name = "lblExpMonth";
        lblExpMonth.Size = new Size(40, 15);
        lblExpMonth.Text = "Month";
        //
        // txtExpMonth
        //
        txtExpMonth.Location = new Point(380, 65);
        txtExpMonth.Name = "txtExpMonth";
        txtExpMonth.Size = new Size(40, 23);
        txtExpMonth.TabIndex = 14;
        txtExpMonth.Text = "12";
        //
        // lblExpYear
        //
        lblExpYear.AutoSize = true;
        lblExpYear.Location = new Point(430, 68);
        lblExpYear.Name = "lblExpYear";
        lblExpYear.Size = new Size(29, 15);
        lblExpYear.Text = "Year";
        //
        // txtExpYear
        //
        txtExpYear.Location = new Point(470, 65);
        txtExpYear.Name = "txtExpYear";
        txtExpYear.Size = new Size(55, 23);
        txtExpYear.TabIndex = 15;
        txtExpYear.Text = "2030";
        //
        // lblCvv
        //
        lblCvv.AutoSize = true;
        lblCvv.Location = new Point(545, 68);
        lblCvv.Name = "lblCvv";
        lblCvv.Size = new Size(28, 15);
        lblCvv.Text = "CVV";
        //
        // txtCvv
        //
        txtCvv.Location = new Point(585, 65);
        txtCvv.Name = "txtCvv";
        txtCvv.Size = new Size(50, 23);
        txtCvv.TabIndex = 16;
        txtCvv.Text = "123";
        //
        // btnFillVisa
        //
        btnFillVisa.Location = new Point(90, 105);
        btnFillVisa.Name = "btnFillVisa";
        btnFillVisa.Size = new Size(100, 28);
        btnFillVisa.TabIndex = 17;
        btnFillVisa.Text = "Fill Visa test";
        btnFillVisa.UseVisualStyleBackColor = true;
        btnFillVisa.Click += btnFillVisa_Click;
        //
        // btnFillMc
        //
        btnFillMc.Location = new Point(200, 105);
        btnFillMc.Name = "btnFillMc";
        btnFillMc.Size = new Size(110, 28);
        btnFillMc.TabIndex = 18;
        btnFillMc.Text = "Fill Mastercard";
        btnFillMc.UseVisualStyleBackColor = true;
        btnFillMc.Click += btnFillMc_Click;
        //
        // btnDeclineDemo
        //
        btnDeclineDemo.Location = new Point(320, 105);
        btnDeclineDemo.Name = "btnDeclineDemo";
        btnDeclineDemo.Size = new Size(130, 28);
        btnDeclineDemo.TabIndex = 19;
        btnDeclineDemo.Text = "Decline demo £10.51";
        btnDeclineDemo.UseVisualStyleBackColor = true;
        btnDeclineDemo.Click += btnDeclineDemo_Click;
        //
        // btnCharge
        //
        btnCharge.BackColor = Color.FromArgb(0, 90, 158);
        btnCharge.FlatStyle = FlatStyle.Flat;
        btnCharge.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnCharge.ForeColor = Color.White;
        btnCharge.Location = new Point(520, 100);
        btnCharge.Name = "btnCharge";
        btnCharge.Size = new Size(200, 40);
        btnCharge.TabIndex = 20;
        btnCharge.Text = "CHARGE";
        btnCharge.UseVisualStyleBackColor = false;
        btnCharge.Click += btnCharge_Click;
        //
        // lblMode
        //
        lblMode.AutoSize = true;
        lblMode.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMode.ForeColor = Color.DarkOrange;
        lblMode.Location = new Point(16, 370);
        lblMode.Name = "lblMode";
        lblMode.Size = new Size(150, 15);
        lblMode.Text = "Mode: MOCK (no network)";
        //
        // lblResult
        //
        lblResult.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblResult.ForeColor = Color.DimGray;
        lblResult.Location = new Point(280, 366);
        lblResult.Name = "lblResult";
        lblResult.Size = new Size(360, 23);
        lblResult.Text = "—";
        //
        // progress
        //
        progress.Location = new Point(650, 368);
        progress.Name = "progress";
        progress.Size = new Size(126, 18);
        progress.Style = ProgressBarStyle.Marquee;
        progress.Visible = false;
        //
        // btnClearLog
        //
        btnClearLog.Location = new Point(16, 400);
        btnClearLog.Name = "btnClearLog";
        btnClearLog.Size = new Size(100, 26);
        btnClearLog.TabIndex = 30;
        btnClearLog.Text = "Clear log";
        btnClearLog.UseVisualStyleBackColor = true;
        btnClearLog.Click += btnClearLog_Click;
        //
        // lblHint
        //
        lblHint.AutoSize = true;
        lblHint.ForeColor = Color.DimGray;
        lblHint.Location = new Point(130, 405);
        lblHint.Name = "lblHint";
        lblHint.Size = new Size(500, 15);
        lblHint.Text = "Standalone mockup — does not modify OfflineRetailV2. Confirm sandbox txns in Business Center.";
        //
        // txtLog
        //
        txtLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtLog.Font = new Font("Consolas", 9F);
        txtLog.Location = new Point(16, 436);
        txtLog.Multiline = true;
        txtLog.Name = "txtLog";
        txtLog.ReadOnly = true;
        txtLog.ScrollBars = ScrollBars.Vertical;
        txtLog.Size = new Size(760, 220);
        txtLog.TabIndex = 31;
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(794, 676);
        Controls.Add(txtLog);
        Controls.Add(lblHint);
        Controls.Add(btnClearLog);
        Controls.Add(progress);
        Controls.Add(lblResult);
        Controls.Add(lblMode);
        Controls.Add(grpPayment);
        Controls.Add(grpSettings);
        MinimumSize = new Size(810, 700);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Smartpay Fuse — POS Payment Mockup";
        grpSettings.ResumeLayout(false);
        grpSettings.PerformLayout();
        grpPayment.ResumeLayout(false);
        grpPayment.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private GroupBox grpSettings;
    private Button btnSaveSettings;
    private CheckBox chkMock;
    private CheckBox chkCapture;
    private TextBox txtHost;
    private Label lblHost;
    private TextBox txtSharedSecret;
    private Label lblSecret;
    private TextBox txtKeyId;
    private Label lblKeyId;
    private TextBox txtMerchantId;
    private Label lblMerchant;
    private Label lblMode;
    private GroupBox grpPayment;
    private Button btnDeclineDemo;
    private Button btnFillMc;
    private Button btnFillVisa;
    private Button btnCharge;
    private ComboBox cmbCurrency;
    private Label lblCurrency;
    private TextBox txtReference;
    private Label lblReference;
    private TextBox txtCvv;
    private Label lblCvv;
    private TextBox txtExpYear;
    private Label lblExpYear;
    private TextBox txtExpMonth;
    private Label lblExpMonth;
    private TextBox txtCard;
    private Label lblCard;
    private TextBox txtAmount;
    private Label lblAmount;
    private Label lblResult;
    private ProgressBar progress;
    private Button btnClearLog;
    private TextBox txtLog;
    private Label lblHint;
}
