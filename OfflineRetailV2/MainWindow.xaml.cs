// Sam Park @ Mental Code Master 2019
//-----------------------------------------------------------
// Sam Park @ Mental Code Master 2019
//--
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Grid;
using Microsoft.PointOfService;
using Microsoft.SqlServer.Management.Smo;
using Microsoft.Win32;
using OfflineRetailV2.Data;
using OfflineRetailV2.UserControls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.ServiceProcess;
using System.Windows.Threading;
using Settings = OfflineRetailV2.Data.Settings;

namespace OfflineRetailV2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// 
    /// /// </summary>
    public partial class MainWindow : Window
    {
        UserControls.POSControl POSControl = null;
        UserControls.frm_MainAdmin frm_MainAdmin = null;
        UserControls.ClockInClockOutEmployeeControl ClockInClockOutEmployeeControl = null;
        UserControls.frmCloseoutDlg_CashOut frmCloseoutDlg_CashOut = null;
        UserControls.frm_DashboardDlg_SalesSnapshot frm_DashboardDlg_SalesSnapshot = null;

        private bool IsNewVerion = false;
        private bool IsNewVerionCheck = false;
        private long MsiSize = 0;
        private readonly string[] SizeSuffixes = { "bytes", "KB", "MB", "GB", "TB", "PB", "EB", "ZB", "YB" };
        private string strSelectedUserID = "";
        private bool blAttachToLWTimer = false;
        SerialPort _slport;
        private WinMediaPlayer winplay;
        //  MessageBoxLoadingWindow MBLW = null;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        private DispatcherTimer _versionTimer;

        private DispatcherTimer _versionTimerNet;

        private bool booldownloadCompleted = false;
        private bool booldownloadStarted = false;

        private delegate void SetTextDeleg(string text);

        private double s_wght = 0;
        private string s_wght_u = "";
        private string weightstring = "";
        private bool blGetWeight = false;
        #region Other Variables

        private DataTable dS = null;
        private int intImageWidth;
        private int intImageHeight;
        private string csStorePath = "";
        private string strPhotoFile = "";

        private static string usercountConn = "";

        private bool invalidurl = false;
        private bool blinserturl = false;
        private bool isdropdown = false;
        private DataTable dtblurl = null;

        #endregion Other Variables
        private static bool boolFindConfig = false;
        private static readonly object padlock = new object();
        private static MainWindow instance = null;
        public static MainWindow Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new MainWindow();
                    }
                    return instance;
                }
            }
        }


        #region ProcessMonitor
        private static System.Timers.Timer checkProcessTimer;
        private const string processName = "Launch Till";
        private const string logFilePath = "process_monitor.log"; // Path to the log file

        public void ProcessMonitor()
        {

            checkProcessTimer = new System.Timers.Timer(900000);
            checkProcessTimer.Elapsed += CheckProcessStatus;
            checkProcessTimer.AutoReset = true;
            checkProcessTimer.Enabled = true;
            LogMessage("Monitoring started.");
        }
        private static void CheckProcessStatus(object sender, ElapsedEventArgs e)
        {
            // Get the list of processes by name
            Process[] processes = Process.GetProcessesByName(processName);
            if (processes.Length == 0)
            {
                string message = "Target process not found. Exiting application.";
                Console.WriteLine(message);
                LogMessage(message);
                Environment.Exit(0);
            }
            else
            {
                string message = "Target process is running.";
                Console.WriteLine(message);
                LogMessage(message);
            }
        }

        private static void LogMessage(string message)
        {
            // Append the message to the log file with a timestamp
            using (StreamWriter writer = new StreamWriter(logFilePath, true))
            {
                writer.WriteLine($"{DateTime.Now: yyyy-MM-dd HH:mm:ss}-{message}");
            }
        }

        #endregion


        private void CallMain()
        {
            GetProjectAssemblies("devexpress");
            Main(new string[] { });
        }

        /// <summary>
        /// New design: the header has more than fits on a 1024/1280 wide screen, which pushed the Exit and
        /// Select Customer buttons off the right edge. Drop the least important text as the window narrows.
        /// (MaxWidth is used rather than Visibility so the existing show/hide code keeps working.)
        /// </summary>
        private void NdHeader_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            double w = ActualWidth;
            if (w <= 0) return;
            bool hideSoftware = w < 1500, hideSync = w < 1300, hideTill = w < 1200;
            if (SoftwareNameTextBlock != null) SoftwareNameTextBlock.MaxWidth = hideSoftware ? 0 : double.PositiveInfinity;
            if (sepHeaderSoftware != null) sepHeaderSoftware.Visibility = hideSoftware ? Visibility.Collapsed : Visibility.Visible;
            if (SoftwareNameTextBlock != null) SoftwareNameTextBlock.Margin = new Thickness(0, 0, hideSoftware ? 0 : 20, 0);
            if (txtCloudSyncLastTime != null) txtCloudSyncLastTime.MaxWidth = hideSync ? 0 : double.PositiveInfinity;
            if (TillTextBlock != null) { TillTextBlock.MaxWidth = hideTill ? 0 : double.PositiveInfinity; TillTextBlock.Margin = new Thickness(0, 0, hideTill ? 0 : 22, 0); }
            double gap = w < 1200 ? 14 : 22;
            if (LoggedInUserTextBlock != null) LoggedInUserTextBlock.Margin = new Thickness(0, 0, gap, 0);
            if (TimeTextBlock != null) TimeTextBlock.Margin = new Thickness(0, 0, gap, 0);
            if (DateTextBlock != null) DateTextBlock.Margin = new Thickness(0, 0, w < 1200 ? 14 : 24, 0);
            if (_ndAdminHeader && sepHeaderSoftware != null) sepHeaderSoftware.Visibility = Visibility.Collapsed;
        }

        #region Back office header (new design)

        private bool _ndAdminHeader;

        /// <summary>
        /// White header with title, page search and full screen while the back office is open; the navy header
        /// everywhere else. Called by frm_MainAdmin when it is shown or hidden.
        /// </summary>
        public void NdAdminHeader(bool on)
        {
            string user = SystemVariables.CurrentUserID > 0 ? (SystemVariables.CurrentUserName ?? "").Trim() : "";
            txtHeaderWelcome.Text = "Welcome, " + (user.Length > 0 ? user : "store owner");
            if (_ndAdminHeader == on) return;
            _ndAdminHeader = on;

            Visibility admin = on ? Visibility.Visible : Visibility.Collapsed, other = on ? Visibility.Collapsed : Visibility.Visible;
            pnlHeaderAdmin.Visibility = admin;
            pnlHeaderSearch.Visibility = admin;
            txtHeaderBrand.Visibility = other;
            sepHeaderBrand.Visibility = other;
            // user, till, time and date: the greeting names the user, the rest belongs to the till screens
            foreach (UIElement el in new UIElement[] { SoftwareNameTextBlock, LoggedInUserTextBlock, TillTextBlock, TimeTextBlock, DateTextBlock }) el.Visibility = other;
            sepHeaderSoftware.Visibility = on || ActualWidth < 1500 ? Visibility.Collapsed : Visibility.Visible;

            bdHeader.Background = Hex(on ? "#FFFFFF" : "#0B1F4D");
            bdHeader.BorderBrush = Hex(on ? "#DCE3EE" : "#26FFFFFF");
            System.Windows.Media.Brush text = Hex(on ? "#0B1F4D" : "#FFFFFF");
            txtCloudSyncStatus.Foreground = text;
            cloudSyncStatusIcon.Fill = text;
            txtCloudSyncLastTime.Foreground = Hex(on ? "#5B6474" : "#9CA3AF");
            btnFrontOffice.Style = (Style)FindResource(on ? "ND.HeaderPillNavy" : "ND.HeaderPill");
            // the logo and the full screen picture are white: they need a navy tile on the white header
            bdHeaderLogo.Background = bdFullScreen.Background = on ? (System.Windows.Media.Brush)Hex("#082F75") : System.Windows.Media.Brushes.Transparent;
            bdHeaderLogo.Padding = on ? new Thickness(5, 5, 5, 5) : new Thickness(0);
            bdFullScreen.Padding = new Thickness(on ? 7 : 0);
            bdFullScreen.Margin = new Thickness(0, 0, on ? 8 : 0, 0);
            txtHeaderSearch.Text = "";
            popHeaderSearch.IsOpen = false;
        }

        private void TxtHeaderSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            NdShowSearchResults();
        }

        private void TxtHeaderSearch_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            // open after the click that gave the focus, or that click closes the list again
            Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Input, new Action(() => { if (txtHeaderSearch.IsKeyboardFocused) NdShowSearchResults(); }));
        }

        private void TxtHeaderSearch_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                popHeaderSearch.IsOpen = false;
                txtHeaderSearch.Text = "";
                e.Handled = true;
            }
            else if (e.Key == Key.Enter && popHeaderSearch.IsOpen && pnlHeaderResults.Children.Count > 0 && pnlHeaderResults.Children[0] is Button)
            {
                e.Handled = true;
                pnlHeaderResults.Children[0].RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
            }
        }

        /// <summary>Pages whose name or area contains every typed word; names that start with the text come first.</summary>
        public static List<Tuple<string, string, Action>> NdFindPages(List<Tuple<string, string, Action>> pages, string text)
        {
            string typed = (text ?? "").Trim();
            string[] words = typed.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return pages.Where(p => words.All(w => (p.Item1 + " " + p.Item2).IndexOf(w, StringComparison.OrdinalIgnoreCase) >= 0))
                .OrderBy(p => typed.Length == 0 || p.Item1.StartsWith(typed, StringComparison.OrdinalIgnoreCase) ? 0 : 1).ToList();
        }

        private void NdShowSearchResults()
        {
            txtHeaderSearchHint.Visibility = txtHeaderSearch.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
            pnlHeaderResults.Children.Clear();
            if (!_ndAdminHeader || frm_MainAdmin == null || !txtHeaderSearch.IsKeyboardFocusWithin) return;
            foreach (Tuple<string, string, Action> page in NdFindPages(frm_MainAdmin.NdSearchPages(), txtHeaderSearch.Text))
            {
                Action open = page.Item3;
                Button b = new Button { Style = (Style)FindResource("ND.SearchResult"), Content = page.Item1, Tag = page.Item2 };
                b.Click += (s, e) =>
                {
                    popHeaderSearch.IsOpen = false;
                    txtHeaderSearch.Text = "";
                    Keyboard.ClearFocus();
                    open();
                };
                pnlHeaderResults.Children.Add(b);
            }
            if (pnlHeaderResults.Children.Count == 0)
                pnlHeaderResults.Children.Add(new TextBlock { Text = "No page found", FontFamily = new System.Windows.Media.FontFamily("Segoe UI"), FontSize = 13.5, Foreground = Hex("#5B6474"), Margin = new Thickness(10, 8, 10, 8) });
            popHeaderSearch.IsOpen = true;
        }

        #endregion

        public MainWindow()
        {
            DataControlBase.AllowInfiniteGridSize = true;
            InitializeComponent();
            SizeChanged += NdHeader_SizeChanged;
            DependencyPropertyDescriptor.FromProperty(UIElement.VisibilityProperty, typeof(Border))
                .AddValueChanged(LoginMenuBorder, LoginMenuBorder_VisibilityChanged);
            ProcessMonitor();
            this.MaxHeight = SystemParameters.MaximizedPrimaryScreenHeight;
            this.MinHeight = SystemParameters.MaximizedPrimaryScreenHeight;
            Microsoft.Win32.SystemEvents.DisplaySettingsChanged += NdDisplaySettingsChanged;
            Closed += (s0, e0) => Microsoft.Win32.SystemEvents.DisplaySettingsChanged -= NdDisplaySettingsChanged;

            this.ResizeMode = ResizeMode.NoResize;
            this.Visibility = Visibility.Collapsed;
            // this.Topmost = true;

            CallMain();
            ////// re-show the window after changing style
            //this.Visibility = Visibility.Visible;
            MaxHeight = SystemParameters.VirtualScreenHeight; MaxWidth = SystemParameters.VirtualScreenWidth;

            if (boolFindConfig)
            {
                try
                {
                    SystemVariables.BrandName = ConfigSettings.GetBrandName();
                    SystemVariables.BrandShortName = ConfigSettings.GetShortBrandName();
                    SystemVariables.PageAdjustmentForPrint = ConfigSettings.GetPrintPageAdjustment();
                    SystemVariables.Country = ConfigSettings.GetCountry();
                    GeneralFunctions.SetCurrencyNDateformat();
                    SystemVariables.SelectedTheme = ConfigSettings.GetTheme();
                    //SystemVariables.CurrencySymbol = ConfigOfflineRetailV2.Data.Settings.GetCurrencySymbol();
                    //SystemVariables.DateFormat = ConfigOfflineRetailV2.Data.Settings.GetDateFormat();
                }
                catch
                {
                    SystemVariables.BrandName = "XEPOS Retail 2024";
                    SystemVariables.PageAdjustmentForPrint = 0;
                    SystemVariables.Country = "UK";
                    GeneralFunctions.SetCurrencyNDateformat();
                    SystemVariables.SelectedTheme = "Dark";
                }
            }

            double tempWidth = System.Windows.SystemParameters.PrimaryScreenWidth;
            double tempHeight = System.Windows.SystemParameters.PrimaryScreenHeight;
            /*
            if ((tempWidth < 1024) || (tempHeight < 768))
            {
                new MessageBoxWindow().Show(Properties.Resources.Screen_resolution_must_be_set_to_1024_x_768_or_higher, Properties.Resources.Application_Validation, MessageBoxButton.OK, MessageBoxImage.Information);

                Application.Current.Shutdown();
            }*/

            DateTimeTimer = new DispatcherTimer(DispatcherPriority.Background)
            {
                Interval = new TimeSpan(0, 1, 0)
            };
            SetDateTime();
            DateTimeTimer.Tick += (s, e) =>
            {
                SetDateTime();
            };
            DateTimeTimer.Start();

            CloudSyncStatusTimer = new DispatcherTimer(DispatcherPriority.Background)
            {
                Interval = new TimeSpan(0, 0, 30)
            };
            CloudSyncStatusTimer.Tick += (s, e) => UpdateCloudSyncStatus();
            CloudSyncStatusTimer.Start();

            Closed += MainWindow_Closed;

            //LoginControl.txtUser.TextChanged += TxtUser_TextChanged;
            //LoginControl.txtPswd.PasswordBox.PasswordChanged += PasswordBox_PasswordChanged;
            //LoginControl.LoginButton.Click += LoginButton_Click;


            //  LoadAssemblies();

            //  26 July 22 
            //GetProjectAssemblies("devexpress");
            //Main(new string[] { });

            /*
            try
            {
                XeConnectIntegration.RunXeConnect();
            }
            catch
            {

            }*/
        }

        public static IEnumerable<Assembly> GetProjectAssemblies(string prefixName)
        {
            var assemblies = new HashSet<Assembly> {
                    Assembly.GetEntryAssembly()
                };
            try
            {
                for (int i = 0; i < assemblies.Count; i++)
                {
                    try
                    {
                        var assembly = assemblies.ElementAt(i);

                        var referencedProjectAssemblies = assembly.GetReferencedAssemblies()
                            .Where(assemblyName => assemblyName.FullName.ToLower().StartsWith(prefixName))
                            .Select(assemblyName => Assembly.Load(assemblyName));

                        assemblies.UnionWith(referencedProjectAssemblies);

                    }
                    catch (Exception ee)
                    {

                    }
                }
            }
            catch (Exception ex)
            {

            }
            return assemblies;
        }
        private static String[] GetLocalServers()
        {
            String[] Local = new String[100];
            string sval = "";
            string ival = "";
            RegistryKey RegRootKey = Registry.LocalMachine;

            sval = System.Environment.MachineName;

            RegistryKey RegInstanceKey = RegRootKey.OpenSubKey("Software\\Microsoft\\Microsoft SQL Server\\");

            if (RegInstanceKey != null)
            {
                foreach (String iarry in RegInstanceKey.GetValueNames())
                {
                    if (iarry.ToString() == "InstalledInstances")
                    {
                        int i = 0;
                        foreach (String ival1 in (String[])(RegInstanceKey.GetValue(iarry)))
                        {
                            ival = ival1.ToString();
                            string svr = sval + "\\" + ival;
                            Local.SetValue(svr, i);
                            i++;
                        }
                    }
                }
            }

            RegistryKey RegInstanceKey64 = RegRootKey.OpenSubKey("Software\\Wow6432Node\\Microsoft\\Microsoft SQL Server\\");

            if (RegInstanceKey64 != null)
            {
                int i = 0;
                foreach (String iarry1 in RegInstanceKey64.GetSubKeyNames())
                {
                    if (iarry1.ToString() == "XEPOSRETAIL2020")
                    {
                        string svr = sval + "\\" + iarry1.ToString();
                        Local.SetValue(svr, i);
                        break;
                    }
                    i++;
                }
            }

            return Local;
        }
        private static string GetPOSServer()
        {
            bool ret = false;
            string strServer = "";

            String[] localinstance = GetLocalServers();
            foreach (string li in localinstance)
            {
                //if (li.ToString() == "") continue;
                if (li == null) continue;
                if (li.ToString().Contains("\\XEPOSRETAIL2020"))
                {
                    strServer = li.ToString().Remove(li.ToString().IndexOf("\\XEPOSRETAIL2020"));
                    ret = true;
                    break;
                }
            }

            if (!ret)
            {
                DataTable dtbl = SmoApplication.EnumAvailableSqlServers(false);

                foreach (DataRow dr in dtbl.Rows)
                {
                    if (dr["Instance"].ToString().ToUpper() == "XEPOSRETAIL2020")
                    {
                        strServer = dr["Server"].ToString();
                        ret = true;
                        break;
                    }
                }
            }
            return strServer;
        }
        public static bool SetGlobalConn()
        {
            string strconn = "";
            String ConnStr = "";
            System.Data.SqlClient.SqlConnection Conn;
            try
            {
                DataTable dtbl = new DataTable();
                dtbl = ConfigSettings.GetConnectionString();
                foreach (DataRow dr in dtbl.Rows)
                {
                    strconn = dr["conn"].ToString();
                }
                //string strconn = ConfigurationOfflineRetailV2.Data.Settings.AppOfflineRetailV2.Data.Settings.Get("ConnString").ToString();
                dtbl.Dispose();
                if (strconn == "server=%xy!z%\\XEPOSRETAIL2020;database=Retail2020DB;uid=sa;pwd=anymouse786")
                {
                    string servr = GetPOSServer();
                    if (servr != "")
                    {
                        ConfigSettings.RemoveConnection();
                        ConfigSettings.AddConnection("server=" + servr + "\\XEPOSRETAIL2020;database=Retail2020DB;uid=sa;pwd=anymouse786");
                        strconn = "server=" + servr + "\\XEPOSRETAIL2020;database=Retail2020DB;uid=sa;pwd=anymouse786";
                    }
                }
                ConnStr = strconn;
                usercountConn = ConnStr;
                Conn = new System.Data.SqlClient.SqlConnection(ConnStr);
                Conn.Open();
                Conn.Close();
                SystemVariables.ConnectionString = ConnStr;
                SystemVariables.Conn = Conn;
            }
            catch (Exception er)
            {
                return false;
            }
            return true;
        }

        public void Main(string[] args)
        {
            WindowState = WindowState.Maximized;
            WindowStyle = WindowStyle.None;

            btnFullScreen.Source = this.FindResource("FullScreenIn") as System.Windows.Media.ImageSource;

            PopulateThemes();

            boolFindConfig = GeneralFunctions.ExecuteCopyConfigFile();
            if (boolFindConfig)
            {
                GeneralFunctions.ExecuteCopyBackground();
                GeneralFunctions.ExecuteCopyLabelDesign();
                // LoginGrid keeps its plain navy from the XAML; the store photo belongs to LoginBorder.
                string arg = "";
                try
                {
                    arg = args[0].ToString();
                }
                catch
                {
                    arg = "";
                }

                if (arg == "t")
                {
                    OfflineRetailV2.Data.Settings.disableresource = "Y";
                }
                else
                {
                    OfflineRetailV2.Data.Settings.disableresource = "N";
                }



                //if (CheckLatestVersion(false))
                //return;

                if (SetGlobalConn()) // connected to database
                {
                    //string textstr = Convert.ToDateTime("04-24-2024").ToString();

                    Dispatcher.BeginInvoke(new System.Action(() => SetApplicationThemeFromSetup()));

                    if (OfflineRetailV2.Data.Settings.disableresource == "Y")
                    {
                        OfflineRetailV2.Data.Settings.default_culture = "en-US";
                    }
                    else
                    {
                        OfflineRetailV2.Data.Settings.GetLanguage();
                    }
                    // Set Culture of the Application
                    OfflineRetailV2.Data.Settings.POS_Culture = OfflineRetailV2.Data.Settings.SetCulture();
                    Thread.CurrentThread.CurrentUICulture = OfflineRetailV2.Data.Settings.POS_Culture;
                    Thread.CurrentThread.CurrentCulture = OfflineRetailV2.Data.Settings.POS_Culture;
                    // Set Culture of the Application

                    AppDomain.CurrentDomain.UnhandledException +=
                    new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);
                    //Application.EnableVisualStyles();
                    //Application.SetCompatibleTextRenderingDefault(false);

                    // Check DB Script

                    frm_dbUpdation frmDbUpdation = new frm_dbUpdation();
                    frmDbUpdation.CheckDbVersions();

                    // If DbVersion Table not found, then Create it ... //

                    if (frmDbUpdation.strDbVersionResult.ToUpper() == "")
                    {
                        if (frmDbUpdation.CreateDbVersionTable())
                        {
                            frmDbUpdation.InsertDefaltDbVersionData();
                            frmDbUpdation.CheckDbVersions();
                        }
                    }
                    // End Create //

                    if ((frmDbUpdation.strDbVersionResult.ToUpper() == "OLD"))
                    {
                        if (frmDbUpdation.ShowDialog() == false)
                        {
                            Application.Current.Shutdown();
                            return;
                        }
                    }
                    else if (frmDbUpdation.strDbVersionResult.ToUpper() == "NEW")
                    {
                        if (new MessageBoxWindow().Show(Properties.Resources.The_database_format_is_newer_than_the_software_version_ + "\n" + Properties.Resources.the_system_may_not_function_properly__Continue__, Properties.Resources.Database_Update_Validation, MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.No)
                        {
                            Application.Current.Shutdown();
                            return;
                        }
                    }
                    // Invalid Database //
                    else if (frmDbUpdation.strDbVersionResult.ToUpper() == "")
                    {
                        new MessageBoxWindow().Show(Properties.Resources.This_is_not_a_valid + " " + SystemVariables.BrandName + " " + Properties.Resources.Database, Properties.Resources.Database_Validation, MessageBoxButton.OK, MessageBoxImage.Information);
                    }

                    // Check GwarePOS Registration

                    PosDataObject.Login objLogin = new PosDataObject.Login();
                    objLogin.Connection = new SqlConnection(SystemVariables.ConnectionString);
                    OfflineRetailV2.Data.Settings.LoadRegistrationVariables();
                    OfflineRetailV2.Data.Settings.LoadMainHeader();
                    string KeyCode = "";
                    KeyCode = GeneralFunctions.CalculateKey();
                    int intRecCount = GeneralFunctions.GetRecordCount("REGISTRATION");
                    string RegModule = "";
                    string RegLabelDesigner = "";
                    if ((OfflineRetailV2.Data.Settings.RegPOSAccess == "Y") && (OfflineRetailV2.Data.Settings.RegScaleAccess == "N") && (OfflineRetailV2.Data.Settings.RegOrderingAccess == "N")) RegModule = "";
                    if ((OfflineRetailV2.Data.Settings.RegPOSAccess == "N") && (OfflineRetailV2.Data.Settings.RegScaleAccess == "Y") && (OfflineRetailV2.Data.Settings.RegOrderingAccess == "N")) RegModule = "10"; //10
                    if ((OfflineRetailV2.Data.Settings.RegPOSAccess == "Y") && (OfflineRetailV2.Data.Settings.RegScaleAccess == "Y") && (OfflineRetailV2.Data.Settings.RegOrderingAccess == "N")) RegModule = "1000"; // 1000

                    if ((OfflineRetailV2.Data.Settings.RegPOSAccess == "N") && (OfflineRetailV2.Data.Settings.RegScaleAccess == "N") && (OfflineRetailV2.Data.Settings.RegOrderingAccess == "Y")) RegModule = "100000";
                    if ((OfflineRetailV2.Data.Settings.RegPOSAccess == "Y") && (OfflineRetailV2.Data.Settings.RegScaleAccess == "N") && (OfflineRetailV2.Data.Settings.RegOrderingAccess == "Y")) RegModule = "10000000";
                    if ((OfflineRetailV2.Data.Settings.RegPOSAccess == "N") && (OfflineRetailV2.Data.Settings.RegScaleAccess == "Y") && (OfflineRetailV2.Data.Settings.RegOrderingAccess == "Y")) RegModule = "1000000000";
                    if ((OfflineRetailV2.Data.Settings.RegPOSAccess == "Y") && (OfflineRetailV2.Data.Settings.RegScaleAccess == "Y") && (OfflineRetailV2.Data.Settings.RegOrderingAccess == "Y")) RegModule = "100000000000";

                    if (OfflineRetailV2.Data.Settings.RegLabelDesigner == "Y") RegLabelDesigner = ""; else RegLabelDesigner = "100";

                    int intReturnCode = 0;
                    intReturnCode = GeneralFunctions.IsRegistrationValid(KeyCode, OfflineRetailV2.Data.Settings.RegCompanyName, OfflineRetailV2.Data.Settings.RegAddress1,
                        OfflineRetailV2.Data.Settings.RegAddress2, OfflineRetailV2.Data.Settings.RegCity, OfflineRetailV2.Data.Settings.RegZip, OfflineRetailV2.Data.Settings.RegState, OfflineRetailV2.Data.Settings.RegEMail, OfflineRetailV2.Data.Settings.NoUsers, OfflineRetailV2.Data.Settings.ActivationKey, intRecCount, RegModule, RegLabelDesigner);

                    if (intReturnCode <= 0)
                    {
                        GeneralFunctions.SetRegStatus(SystemVariables.InvalidLogon);
                        if (intReturnCode == -1)
                            new MessageBoxWindow().Show(Properties.Resources.Invalid_Registration_Key____, Properties.Resources.Registration_Validation, MessageBoxButton.OK, MessageBoxImage.Information);
                        frmRegistrationDlg frm_RegistrationDlg = new frmRegistrationDlg();
                        frm_RegistrationDlg.FirstTimeCall = true;
                        if (frm_RegistrationDlg.ShowDialog() != true)
                        {
                            Application.Current.Shutdown();
                            return;
                        }
                    }

                    // Proceed the followings after successful verification

                    // Register Devexpress Additional Skins

                    //DevExpress.Skins.SkinManager.Default.RegisterAssembly(typeof(DevExpress.UserSkins.OfficeSkins).Assembly);
                    //DevExpress.Skins.SkinManager.Default.RegisterAssembly(typeof(DevExpress.UserSkins.BonusSkins).Assembly);
                    //DevExpress.UserSkins.BonusSkins.Register();
                    //DevExpress.UserSkins.OfficeSkins.Register();

                    // Assign Spell Check Path

                    SystemVariables.DIRpath = GeneralFunctions.GetSpellChkDirectoryPath();
                    SystemVariables.GMRpath = GeneralFunctions.GetSpellChkGrammarPath();
                    SystemVariables.APHpath = GeneralFunctions.GetSpellChkAlphabetPath();

                    OfflineRetailV2.Data.Settings.UpdateStoreCodeForCentralExport(); // update customer, gift certificate data with Web Office Store Code
                    OfflineRetailV2.Data.Settings.InsertInitialPOSFunctionButtons(); // Add non existing POS functions
                    OfflineRetailV2.Data.Settings.LoadSettingsVariables(); // Assign general setup parameters
                    OfflineRetailV2.Data.Settings.GetSoftwareVersion();
                    if (Settings.DefautInternational == "N")
                        GeneralFunctions.SetCurrencyNDateformat();
                    OfflineRetailV2.Data.Settings.GetDataobjectCulture();

                    OfflineRetailV2.Data.Settings.LoadScaleGraduation();
                    OfflineRetailV2.Data.Settings.LoadStoreInfoVariables(); // Assign Store Info.
                    OfflineRetailV2.Data.Settings.LoadCentralStoreInfo(); // Assign Web Office Store Info
                    OfflineRetailV2.Data.Settings.LoadDisplayAgreement(); // Assign License Agreement
                    OfflineRetailV2.Data.Settings.GetLocalSetup(); // Assign local setup parameters ( for this terminal only )
                    OfflineRetailV2.Data.Settings.GetCustomTemplatePrinters();

                    OfflineRetailV2.Data.Settings.LoadMainHeader(); // Assign Receipt Header

                    OfflineRetailV2.Data.Settings.OSVersion = GeneralFunctions.GetOSVersion();



                    // Scale setup from sale and future price    ( *** This part transfered to Scale Scheduler *** )

                    /*
                    int scl1 = OfflineRetailV2.Data.Settings.Get_Scale_Com_Count();

                    OfflineRetailV2.Data.Settings.SetFuturePrice();

                    int scl2 = OfflineRetailV2.Data.Settings.Get_Scale_Com_Count();

                    if (scl1 != scl2) GeneralFunctions.Call_SendToScales_Routine();

                    int scl3 = OfflineRetailV2.Data.Settings.Get_Scale_Com_Count();

                    OfflineRetailV2.Data.Settings.SetScaleComOnSalePrice();

                    int scl4 = OfflineRetailV2.Data.Settings.Get_Scale_Com_Count();

                    if (scl3 != scl4) GeneralFunctions.Call_SendToScales_Routine();
                    */
                    OfflineRetailV2.Data.Settings.TerminalName = GeneralFunctions.GetHostName();

                    OfflineRetailV2.Data.Settings.TerminalTcpIp = GeneralFunctions.GetTCPIp();

                    //bool createdNew = true;
                    //using (Mutex mutex = new Mutex(true, "MyApplicationName", out createdNew))
                    //{
                    //    if (createdNew)
                    //    {
                    //        //Application.EnableVisualStyles();
                    //        //Application.SetCompatibleTextRenderingDefault(false);
                    //        Application.Run(new frmLogin());
                    //    }
                    //    else
                    //    {
                    //        Process current = Process.GetCurrentProcess();
                    //        foreach (Process process in Process.GetProcessesByName(current.ProcessName))
                    //        {
                    //            if (process.Id != current.Id)
                    //            {
                    //                SetForegroundWindow(process.MainWindowHandle);
                    //                break;
                    //            }
                    //        }
                    //    }
                    //}


                    if (Settings.POSCardPayment == "Y")
                    {
                        if (Settings.PaymentGateway == 8)
                        {
                            XeposExternal.XeConnectIntegration.RunXeConnect();
                        }
                    }

                    if (Settings.DemoVersion == "Y")
                    {
                        SoftwareNameTextBlock.Text = SystemVariables.BrandName + " - Demo Version";
                        this.Title = SystemVariables.BrandName + " - Demo Version";

                    }
                    else
                    {
                        SoftwareNameTextBlock.Text = SystemVariables.BrandName;
                        this.Title = SystemVariables.BrandName;
                    }

                    TillTextBlock.Text = GeneralFunctions.GetHostName();

                    PointOfSaleButton.Visibility = Settings.RegPOSAccess == "Y" ? Visibility.Visible : Visibility.Collapsed;
                    rbNavOrdering.Visibility = PointOfSaleButton.Visibility;


                    pnlMenuHeader.Width = 50.0;
                    imghide.Visibility = Visibility.Collapsed;
                    imgshow.Visibility = Visibility.Visible;
                    lbShowHideH.Text = "Show";
                    btnECHeader.SetValue(Canvas.LeftProperty, -15.0);

                    Settings.LoadInitialMenu();


                    _versionTimer = new DispatcherTimer();
                    _versionTimer.Interval = TimeSpan.Parse("0:5:0");
                    _versionTimer.Tick += delegate (object obj, EventArgs ea) { ExecuteVersionUpdate(); };

                    //_versionTimer.IsEnabled = true;
                    _versionTimer.Start();

                    _versionTimerNet = new DispatcherTimer();
                    _versionTimerNet.Interval = TimeSpan.Parse("0:0:1");
                    _versionTimerNet.Tick += delegate (object obj, EventArgs ea) { CheckInternet(); };

                    UpdateCloudSyncStatus();

                }
                else
                {
                    OfflineRetailV2.Data.Settings.default_culture = "en-US";
                    OfflineRetailV2.Data.Settings.POS_Culture = OfflineRetailV2.Data.Settings.SetCulture();
                    Thread.CurrentThread.CurrentUICulture = OfflineRetailV2.Data.Settings.POS_Culture;
                    Thread.CurrentThread.CurrentCulture = OfflineRetailV2.Data.Settings.POS_Culture;
                    // Set Culture of the Application

                    AppDomain.CurrentDomain.UnhandledException +=
                    new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);

                    //Application.EnableVisualStyles();
                    //Application.SetCompatibleTextRenderingDefault(false);

                    new MessageBoxWindow().Show(Properties.Resources.Could_not_connect_to_Database_ + "\n" + Properties.Resources.Terminating_Application___, Properties.Resources.Database_Validation, MessageBoxButton.OK, MessageBoxImage.Information);
                    Application.Current.Shutdown();
                    return;
                }
            }
            else
            {
                new MessageBoxWindow().Show("No configuration file found, Temnating Application...", "Application Startup Error", MessageBoxButton.OK, MessageBoxImage.Information);
                Application.Current.Shutdown();
                return;
            }
        }


        private void SetApplicationThemeFromSetup()
        {
            try
            {
                SystemVariables.SelectedTheme = ConfigSettings.GetTheme();
            }
            catch
            {
                SystemVariables.SelectedTheme = "Dark";
            }

            if (string.IsNullOrWhiteSpace(SystemVariables.SelectedTheme) ||
                (SystemVariables.SelectedTheme != "Light" && SystemVariables.SelectedTheme != "Dark"))
            {
                SystemVariables.SelectedTheme = "Dark";
            }

            if (SystemVariables.SelectedTheme == "Dark")
            {
                ApplicationThemeHelper.ApplicationThemeName = Theme.Office2019BlackName;
                Application.Current.Resources.MergedDictionaries.Clear();
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Resources/Images.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Resources/Icons.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Resources/Fonts.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Resources/GenericStyles.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Controls/CustomButtonStyle.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Controls/ListButtonStyle.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Controls/LinkButtonStyle.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Controls/CustomTextBoxStyle.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Controls/ModalWindowStyle.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Controls/ModalWindowWCStyle.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Resources/Themes/Dark/DarkTheme.xaml", UriKind.Relative)
                });
            }

            if (SystemVariables.SelectedTheme == "Light")
            {
                ApplicationThemeHelper.ApplicationThemeName = Theme.Office2019ColorfulName;
                Application.Current.Resources.MergedDictionaries.Clear();
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Resources/Images.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Resources/Icons.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Resources/Fonts.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Resources/GenericLightStyles.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Controls/CustomButtonLightStyle.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Controls/ListButtonStyle.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Controls/LinkButtonStyle.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Controls/CustomTextBoxLightStyle.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Controls/ModalWindowLightStyle.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Controls/ModalWindowWCLightStyle.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Resources/Themes/Light/LightTheme.xaml", UriKind.Relative)
                });
            }
        }

        private void ExecuteVersionUpdate()
        {

            string strNewVersion = IsUpdateAvailable();
            IsNewVerionCheck = true;
            if (strNewVersion != "")
            {
                _versionTimer.Stop();
                string str = "A new version of " + SystemVariables.BrandName + " (" + strNewVersion + ") is available for download." + '\n' +
                                "Please save your Incomplete Work and Restart Apliacation to Update";


                DocMessage.MsgInformationForVersionUpdate(str, SystemVariables.BrandName + " Version Update");
                // MessageBox.Show(str, "PowerSource Auto Update ", MessageBoxButtons.OK, MessageBoxIcon.None,
                //   MessageBoxDefaultButton.Button1, (MessageBoxOptions)0x40000);
                //Application.Restart();
                _versionTimer.Start();
                IsNewVerion = true;
            }
        }

        private bool inProcess = false;

        public void ProcessDone(Object s, EventArgs e)
        {
            inProcess = false;
            Console.WriteLine("Exit time:    {0}\r\n" +
            "Exit code:    {1}\r\n", (s as Process).ExitTime, (s as Process).ExitCode);
        }



        private void ExecuteSecondMonitorApplication()
        {
            if ((Settings.CheckSecondMonitor == "Y") && (System.Windows.Forms.Screen.AllScreens.Length >= Settings.ScreenCountForSecondMonitor))
            {
                if (Settings.ApplicationSecondMonitor == "") return;
                if (Settings.ApplicationSecondMonitor != "") if (!File.Exists(Settings.ApplicationSecondMonitor)) return;

                if (System.Windows.Forms.Screen.AllScreens.Length >= Settings.ScreenCountForSecondMonitor)
                {
                    string filetype = GetFileType(Settings.ApplicationSecondMonitor);

                    Process exeProcess = new Process();

                    if (filetype == "PowerPoint")
                    {
                        exeProcess.StartInfo.WindowStyle = ProcessWindowStyle.Normal;
                        exeProcess.StartInfo.FileName = "powerpnt.exe";
                        exeProcess.StartInfo.Arguments = "/S " + Settings.ApplicationSecondMonitor;
                        exeProcess.EnableRaisingEvents = true;
                        exeProcess.StartInfo.CreateNoWindow = true;
                        exeProcess.Start();
                        //exeProcess.WaitForInputIdle();
                    }

                    if (filetype == "OpenPowerPoint")
                    {
                        exeProcess.StartInfo.WindowStyle = ProcessWindowStyle.Normal;
                        exeProcess.StartInfo.FileName = "soffice.exe";
                        exeProcess.StartInfo.Arguments = "-show " + Settings.ApplicationSecondMonitor;
                        exeProcess.EnableRaisingEvents = true;
                        exeProcess.StartInfo.CreateNoWindow = true;
                        exeProcess.Start();
                        //exeProcess.WaitForInputIdle();
                    }

                    if (filetype == "Other")
                    {
                        ProcessStartInfo startInfo = new ProcessStartInfo();
                        startInfo.FileName = Settings.ApplicationSecondMonitor;
                        startInfo.WindowStyle = ProcessWindowStyle.Normal;
                        startInfo.FileName = Settings.ApplicationSecondMonitor;
                        startInfo.WorkingDirectory = Path.GetDirectoryName(Settings.ApplicationSecondMonitor);
                        startInfo.CreateNoWindow = true;
                        exeProcess.StartInfo = startInfo;
                        exeProcess.EnableRaisingEvents = true;
                        exeProcess.Exited += ProcessDone;
                        //exeProcess.Start(startInfo);
                        //exeProcess.StartInfo.WindowStyle = ProcessWindowStyle.Normal;
                        //exeProcess.StartInfo.FileName = Settings.ApplicationSecondMonitor;
                        //exeProcess.StartInfo.WorkingDirectory = Path.GetDirectoryName(Settings.ApplicationSecondMonitor);

                        //exeProcess.StartInfo.CreateNoWindow = true;

                        exeProcess.Start();
                        inProcess = true;
                        //Dispatcher.BeginInvoke(new Action(() => exeProcess.Start()));

                        //exeProcess.WaitForInputIdle();

                        /*while (inProcess)
                        {
                            exeProcess.Refresh();
                            System.Threading.Thread.Sleep(10);
                            if (exeProcess.HasExited)
                            {
                                inProcess = false;
                            }
                        }*/



                    }

                    if (filetype != "Media")
                    {
                        if (System.Windows.Forms.Screen.AllScreens.Length > 1)
                        {
                            if (System.Windows.Forms.Screen.AllScreens[1] != null)
                            {
                                Rectangle secondMonitor = System.Windows.Forms.Screen.AllScreens[1].WorkingArea;


                                //SetWindowPos(new WindowInteropHelper(Application.Current.MainWindow).Handle, new IntPtr(0), secondMonitor.Left, secondMonitor.Top, secondMonitor.Width, secondMonitor.Height, 0);
                            }
                        }
                        else
                        {
                            //SetWindowPos(new WindowInteropHelper(Application.Current.MainWindow).Handle, new IntPtr(0), 0, 0, 800, 600, 0);
                        }

                        //SystemVariables.SecondMonitorAppID = exeProcess.Id;
                    }
                    else
                    {
                        if ((winplay as WinMediaPlayer) == null)
                        {
                            winplay = new WinMediaPlayer();
                            WinMediaPlayer.playfile(Settings.ApplicationSecondMonitor);
                        }
                    }
                }
            }
        }

        private string GetFileType(string filepath)
        {
            string fext = Path.GetExtension(filepath).ToLower();
            if ((fext == ".ppt") || (fext == ".pps"))
            {
                return "PowerPoint";
            }
            else if ((fext == ".odp"))
            {
                return "OpenPowerPoint";
            }
            else if ((fext == ".asf") || (fext == ".wma") || (fext == ".wmv") || (fext == ".wm") || (fext == ".asx") || (fext == ".wax")
                    || (fext == ".wvx") || (fext == ".wpl") || (fext == ".wmx") || (fext == ".wmd") || (fext == ".mpg") || (fext == ".avi")
                || (fext == ".mpeg") || (fext == ".m1v") || (fext == ".mp2") || (fext == ".mp3") || (fext == ".mpa") || (fext == ".mpe")
                || (fext == ".mpv2") || (fext == ".m3u") || (fext == ".mid") || (fext == ".midi") || (fext == ".rmi") || (fext == ".aif")
                || (fext == ".aifc") || (fext == ".aiff") || (fext == ".au") || (fext == ".snd") || (fext == ".wav") || (fext == ".cda")
                || (fext == ".ivf") || (fext == ".wmz") || (fext == ".wms") || (fext == ".mov") || (fext == ".qt"))
            {
                return "Media";
            }
            else
            {
                return "Other";
            }
        }

        static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = e.ExceptionObject as Exception;
            try
            {
                GeneralFunctions.SetCrashLog("Fatal Error", ex,
                    "IsTerminating=" + e.IsTerminating +
                    "; User=" + (SystemVariables.CurrentUserName ?? "") +
                    "; Terminal=" + (Settings.TerminalName ?? ""));
            }
            catch { }

            try
            {
                frm_CustomErrorDlg frm_CustomErrorDlg = new frm_CustomErrorDlg();
                frm_CustomErrorDlg.Title.Text = Properties.Resources.Fatal_Error;
                frm_CustomErrorDlg.ErrorMsg = ex != null ? ex.Message : (e.ExceptionObject != null ? e.ExceptionObject.ToString() : "Unknown fatal error");
                frm_CustomErrorDlg.StackTrace = ex != null ? ex.StackTrace : "";
                frm_CustomErrorDlg.ShowDialog();
            }
            catch { }
        }

        // Unexpected Error Dialog

        public static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            try
            {
                GeneralFunctions.SetCrashLog("Application Error", e.Exception,
                    "User=" + (SystemVariables.CurrentUserName ?? "") +
                    "; Terminal=" + (Settings.TerminalName ?? ""));
            }
            catch { }

            try
            {
                frm_CustomErrorDlg frm_CustomErrorDlg = new frm_CustomErrorDlg();
                frm_CustomErrorDlg.Title.Text = Properties.Resources.Application_Error;
                frm_CustomErrorDlg.ErrorMsg = e.Exception.Message;
                frm_CustomErrorDlg.StackTrace = e.Exception.StackTrace;
                frm_CustomErrorDlg.ShowDialog();
            }
            catch { }
        }

        private DispatcherTimer DateTimeTimer { get; set; }
        private DispatcherTimer CloudSyncStatusTimer { get; set; }

        private void MainWindow_Closed(object sender, EventArgs e)
        {
            DateTimeTimer.Stop();
            if (CloudSyncStatusTimer != null)
            {
                CloudSyncStatusTimer.Stop();
            }

            Application.Current.Shutdown();
        }

        public void RefreshCloudSyncStatus()
        {
            UpdateCloudSyncStatus();
        }

        private static bool HasCloudSyncConfigurationAccess()
        {
            // Owner / super-admin always has Cloud Sync access
            if (SystemVariables.CurrentUserID <= 0)
            {
                return true;
            }

            return SecurityPermission.AcssCloudSyncConfiguration;
        }

        private void PnlCloudSyncStatus_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Connected / Sync stopped / Out of Sync = status only (not clickable).
            // Offline + Cloud Sync permission = navigate to Admin → Administrator → setup form.
            if (!HasCloudSyncConfigurationAccess())
            {
                return;
            }

            CloudSyncStatusInfo statusInfo = CloudSyncStatusHelper.GetCurrentStatus();
            if (statusInfo.Status != CloudSyncStatusKind.Offline)
            {
                return;
            }

            e.Handled = true;
            OpenCloudSyncSetupFromOfflineStatus();
        }

        private void OpenCloudSyncSetupFromOfflineStatus()
        {
            // When already in Admin or POS, do not open the dialog from the chip directly —
            // switch into Admin, select the Administrator tab, then open the form.
            if (LoginSection == LoginSection.Admin || LoginSection == LoginSection.POS)
            {
                SwitchToAdminAndOpenCloudSyncSetup();
                return;
            }
        }

        private void SwitchToAdminAndOpenCloudSyncSetup()
        {
            if (LoginSection == LoginSection.POS)
            {
                if (POSControl != null)
                {
                    POSControl.blInitAutoSignOutAfterTender = false;
                    POSControl.Visibility = Visibility.Collapsed;
                }

                LoginSection = LoginSection.Admin;
            }

            if (frm_MainAdmin == null || frm_MainAdmin.Visibility != Visibility.Visible)
            {
                GotoAdmin();
            }

            if (frm_MainAdmin != null)
            {
                frm_MainAdmin.NavigateToCloudSyncSetup();
            }
        }

        private void UpdateCloudSyncStatus()
        {
            try
            {
                CloudSyncStatusInfo statusInfo = CloudSyncStatusHelper.GetCurrentStatus();
                if (statusInfo.Status == CloudSyncStatusKind.Hidden)
                {
                    pnlCloudSyncStatus.Visibility = Visibility.Collapsed;
                    txtCloudSyncLastTime.Visibility = Visibility.Collapsed;
                    return;
                }

                pnlCloudSyncStatus.Visibility = Visibility.Visible;
                txtCloudSyncStatus.Text = statusInfo.StatusText;
                pnlCloudSyncStatus.ToolTip = statusInfo.ToolTipText;

                if (statusInfo.LastSyncDateTime.HasValue)
                {
                    txtCloudSyncLastTime.Text = "Last Sync: " + statusInfo.LastSyncDateTime.Value.ToString("yyyy-MM-dd HH:mm:ss");
                    txtCloudSyncLastTime.Visibility = Visibility.Visible;
                }
                else
                {
                    txtCloudSyncLastTime.Visibility = Visibility.Collapsed;
                }

                // Clickable only when Offline and user has Cloud Sync permission.
                // Connected = cloud enabled in DB + Sync Bridge running → status display only.
                bool canOpenSetupFromChip = HasCloudSyncConfigurationAccess()
                    && statusInfo.Status == CloudSyncStatusKind.Offline;
                pnlCloudSyncStatus.IsHitTestVisible = canOpenSetupFromChip;
                pnlCloudSyncStatus.Cursor = canOpenSetupFromChip ? Cursors.Hand : null;

                if (statusInfo.IsSyncedRecently)
                {
                    // Green button for synced in last 30 minutes
                    pnlCloudSyncStatus.Background = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#2D22C55E"));
                    pnlCloudSyncStatus.BorderBrush = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#22C55E"));
                    cloudSyncStatusDot.Fill = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#22C55E"));
                }
                else
                {
                    // Red button for not synced recently or stopped/offline
                    pnlCloudSyncStatus.Background = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#2DEF4444"));
                    pnlCloudSyncStatus.BorderBrush = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#EF4444"));
                    cloudSyncStatusDot.Fill = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#EF4444"));
                }
            }
            catch
            {
                pnlCloudSyncStatus.Visibility = Visibility.Collapsed;
                txtCloudSyncLastTime.Visibility = Visibility.Collapsed;
            }
            finally
            {
                CopyCloudStatusToLogin();
            }
        }

        /// <summary>The tag on the login page always shows the same cloud status as the one in the top bar.</summary>
        private void CopyCloudStatusToLogin()
        {
            pnlLoginOnline.Visibility = pnlCloudSyncStatus.Visibility;
            txtLoginOnline.Text = txtCloudSyncStatus.Text;
            dotLoginOnline.Fill = cloudSyncStatusDot.Fill;
            pnlLoginOnline.Background = pnlCloudSyncStatus.Background;
            pnlLoginOnline.BorderBrush = pnlCloudSyncStatus.BorderBrush;
            pnlLoginOnline.ToolTip = pnlCloudSyncStatus.ToolTip;
        }

        private void SetDateTime()
        {
            int hour = DateTime.Now.TimeOfDay.Hours;
            int minute = DateTime.Now.TimeOfDay.Minutes;
            TimeTextBlock.Text = (hour > 9 ? hour.ToString() : "0" + hour) + ":" + (minute > 9 ? minute.ToString() : "0" + minute);
            DateTextBlock.Text = DateTime.Now.ToString("d MMM yy");
            if (LoginBorder != null && LoginBorder.Visibility == Visibility.Visible) UpdateLoginInfo();
        }

        #region LoginMenuBorder

        public LoginSection LoginSection { get; private set; }

        private void AdminButton_Click(object sender, RoutedEventArgs e)
        {
            if (POSControl != null)
                POSControl.blInitAutoSignOutAfterTender = false;
            LoginSection = LoginSection.Admin;
            LoginMenuBorder.Visibility = Visibility.Collapsed;
            Dispatcher.BeginInvoke(new System.Action(() => LoadEmployees()));
            LoginBorder.Visibility = Visibility.Visible;
            pnllogininfo.Visibility = GeneralFunctions.GetRecordCount("Employee") == 0 ? Visibility.Visible : Visibility.Hidden;

            //this.Dispatcher.BeginInvoke(DispatcherPriority.Background, (Action)(() =>
            //{
            //  GeneralFunctions.SetDetailedTransactionLog("AdminButton_Click", "LoginSection = LoginSection.Admin;", (++idCounter).ToString());
            //    pnllogininfo.Visibility = GeneralFunctions.GetRecordCount("Employee") == 0 ? Visibility.Visible : Visibility.Hidden;
            //}));
        }

        private void CashOutButton_Click(object sender, RoutedEventArgs e)
        {
            if (POSControl != null)
                POSControl.blInitAutoSignOutAfterTender = false;
            LoginSection = LoginSection.CashOut_CloseOut;
            LoginMenuBorder.Visibility = Visibility.Collapsed;
            Dispatcher.BeginInvoke(new System.Action(() => LoadEmployees()));
            LoginBorder.Visibility = Visibility.Visible;
            pnllogininfo.Visibility = GeneralFunctions.GetRecordCount("Employee") == 0 ? Visibility.Visible : Visibility.Hidden;
        }

        private void ClockButton_Click(object sender, RoutedEventArgs e)
        {
            if (POSControl == null)
            {
                POSControl = new UserControls.POSControl();
                POSControl.Name = "POSControl";
                ControlsGrid.Children.Add(POSControl);
                POSControl.Visibility = Visibility.Collapsed;
            }

            POSControl.blInitAutoSignOutAfterTender = false;
            LoginSection = LoginSection.ClickInClockOut_Employee;
            LoginMenuBorder.Visibility = Visibility.Collapsed;
            Dispatcher.BeginInvoke(new System.Action(() => LoadEmployees()));
            LoginBorder.Visibility = Visibility.Visible;
            pnllogininfo.Visibility = GeneralFunctions.GetRecordCount("Employee") == 0 ? Visibility.Visible : Visibility.Hidden;
        }

        private async void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            if (!booldownloadCompleted)
            {
                if (IsNewVerionCheck)
                {
                    if (!IsNewVerion)
                    {
                        Application.Current.Shutdown();
                    }
                    else
                    {
                        if (CheckLatestVersion(false))
                        {
                            return;
                        }
                        else
                        {
                            Application.Current.Shutdown();
                        }
                    }
                }
                else
                {



                    if (CheckLatestVersion(false))
                    {
                        return;
                    }
                    else
                    {
                        Application.Current.Shutdown();
                    }
                }
            }
            else
            {
                Application.Current.Shutdown();
            }
        }

        private void PointOfSaleButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Settings.SpeedUpPOS)
            {
                Settings.SpeedUpPOS = true;
                try
                {
                    Thread newWindowThread = new Thread(new ThreadStart(() =>
                    {
                        UserControls.frm_SpeedPOS fakeWindow = new UserControls.frm_SpeedPOS();
                        System.Windows.Threading.Dispatcher.Run();
                    }));
                    newWindowThread.SetApartmentState(ApartmentState.STA);
                    newWindowThread.IsBackground = true;
                    newWindowThread.Start();
                }
                catch
                {

                }
            }

            if (POSControl != null)
                POSControl.blInitAutoSignOutAfterTender = false;
            LoginSection = LoginSection.POS;
            LoginMenuBorder.Visibility = Visibility.Collapsed;
            Dispatcher.BeginInvoke(new System.Action(() => LoadEmployees()));
            LoginBorder.Visibility = Visibility.Visible;
            //  POSControl.txtSearch.Focus();
            pnllogininfo.Visibility = GeneralFunctions.GetRecordCount("Employee") == 0 ? Visibility.Visible : Visibility.Hidden;
        }

        private void SalesSnapShotButton_Click(object sender, RoutedEventArgs e)
        {

            if (POSControl != null)
                POSControl.blInitAutoSignOutAfterTender = false;
            LoginSection = LoginSection.SalesSnapShot_Dashboard;
            LoginMenuBorder.Visibility = Visibility.Collapsed;
            Dispatcher.BeginInvoke(new System.Action(() => LoadEmployees()));
            LoginBorder.Visibility = Visibility.Visible;
            pnllogininfo.Visibility = GeneralFunctions.GetRecordCount("Employee") == 0 ? Visibility.Visible : Visibility.Hidden;
        }

        #endregion LoginMenuBorder

        #region LoginBorder


        private void BackLinkButton_Click(object sender, RoutedEventArgs e)
        {
            LoginSection = LoginSection.None;
            LoginBorder.Visibility = Visibility.Collapsed;
            LoginMenuBorder.Visibility = Visibility.Visible;
        }

        /// <summary>The 4th digit logs in by itself, or opens Attendance when a clock tile was tapped first.</summary>
        private void KeyPadPasswordControl_PasswordChanged(object sender, EventArgs e)
        {
            if (_passcodeSubmitting || !IsPasscodeComplete()) return;
            _passcodeSubmitting = true;
            // deferred so the 4th dot is drawn and the key press finishes before the login starts
            Dispatcher.BeginInvoke(new System.Action(SubmitPasscode), DispatcherPriority.Background);
        }

        /// <summary>LOGIN button: the 4th digit already logs in, so this only submits a complete passcode or asks for one.</summary>
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (_passcodeSubmitting) return;   // the 4th digit has already started the login
            if (IsPasscodeComplete())
            {
                _passcodeSubmitting = true;
                SubmitPasscode();
                return;
            }
            new MessageBoxWindow().Show("Please enter your 4-digit passcode.", Properties.Resources.Login_Validation, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private bool _passcodeSubmitting;

        private void SubmitPasscode()
        {
            try
            {
                if (!IsPasscodeComplete()) return;
                if (_clockMode) ClockLogin();
                else TryLogin();
            }
            finally
            {
                KeyPadPasswordControl.ResetPassCode();   // a wrong passcode can be typed again straight away
                _passcodeSubmitting = false;
            }
        }

        private bool IsPasscodeComplete()
        {
            return KeyPadPasswordControl.Password != null && KeyPadPasswordControl.Password.Length == 4;
        }

        // On after a Clock In / Start Break / Clock Out tile is tapped: the next passcode opens Attendance instead of logging in.
        private bool _clockMode;

        private void SetClockMode(bool on, Button tile = null)
        {
            _clockMode = on;
            foreach (Button b in new[] { btnClockIn, btnStartBreak, btnClockOut })
                if (b != null) b.Tag = on && ReferenceEquals(b, tile) ? "selected" : null;   // outlined by ND.LoginTile
        }

        /// <summary>Validates the entered passcode for the current LoginSection and logs in. Returns true on success.</summary>
        private bool TryLogin()
        {
            InitializeUserControls();
            if (!string.IsNullOrEmpty(KeyPadPasswordControl.Password))
            {
                bool bProcced = false;
                if (KeyPadPasswordControl.Password.Length == 4)
                {
                    if (KeyPadPasswordControl.Password == Settings.ADMINPASSWORD) bProcced = true;
                    else if ((KeyPadPasswordControl.Password == "1111") && (strSelectedUserID == ""))
                    {
                        if (GeneralFunctions.GetRecordCount("Employee") == 0)
                        {
                            bProcced = true;
                        }
                    }
                    else if ((KeyPadPasswordControl.Password != Settings.ADMINPASSWORD) && (strSelectedUserID != ""))
                    {
                        bProcced = true;
                    }
                    else
                    {

                    }
                }



                System.Threading.Thread.Sleep(10);
                if (bProcced)
                {
                    KeyPadPasswordControl.Refresh();
                    try
                    {
                        Cursor = Cursors.Wait;
                        int intLogID = 0;
                        string strLogCode = "";
                        string strLogName = "";
                        bool blNew = false;
                        bool bllocked = false;
                        bool blExpired = false;
                        string strExpireDue = "";
                        if (((strSelectedUserID == "1") || (strSelectedUserID == "")) && (KeyPadPasswordControl.Password == "1111"))
                        {
                            if (LoginSection != LoginSection.ClickInClockOut_Employee)
                            {
                                if (GeneralFunctions.GetRecordCount("Employee") == 0) blNew = true;
                            }
                        }

                        if (IsValid() || blNew)
                        {
                            if (blNew)
                            {
                                SystemVariables.CurrentUserCode = "";
                                SystemVariables.CurrentUserName = "STORE ADMIN";
                                SystemVariables.CurrentUserID = -1;
                            }
                            else if (KeyPadPasswordControl.Password == Settings.ADMINPASSWORD)
                            {
                                SystemVariables.CurrentUserCode = "";
                                SystemVariables.CurrentUserName = "ADMIN";
                                SystemVariables.CurrentUserID = 0;
                            }
                            else
                            {
                                string apswd = "";
                                bool freqd = false;

                                PosDataObject.Login objLogin = new PosDataObject.Login();
                                objLogin.Connection = SystemVariables.Conn;
                                int intreturn = objLogin.GetLoginDetails(0, strSelectedUserID, KeyPadPasswordControl.Password,
                                                                         freqd, apswd, ref intLogID, ref strLogCode, ref strLogName,
                                                                         ref bllocked, ref strExpireDue, ref blExpired);
                                if (intreturn == 0)
                                {
                                    new MessageBoxWindow().Show(Properties.Resources.Invalid_Login_ID___Password, Properties.Resources.Login_Validation, MessageBoxButton.OK, MessageBoxImage.Information);
                                    return false;
                                }

                                SystemVariables.CurrentUserCode = strLogCode;
                                SystemVariables.CurrentUserName = strLogName;
                                SystemVariables.CurrentUserID = intLogID;

                            }
                            Settings.GetUserCustomizationParameters();
                            // MBLW = new MessageBoxLoadingWindow();
                            // MBLW.Show();
                            try
                            {
                                FormAccessor.Forms.MsgLoadingBox.Show();
                            }
                            catch (Exception aex)
                            {

                            }
                            //FormAccessor.ThreadSafeObjectProvider<FormAccessor>.
                            DoLogin();
                            return true;
                        }
                        else
                        {
                            new MessageBoxWindow().Show(Properties.Resources.Invalid_Login_ID___Password, Properties.Resources.Login_Validation, MessageBoxButton.OK, MessageBoxImage.Information);
                            return false;
                        }


                    }
                    finally
                    {
                        Cursor = Cursors.Arrow;
                    }
                }
                else
                {
                    new MessageBoxWindow().Show(Properties.Resources.Invalid_Login_ID___Password, Properties.Resources.Login_Validation, MessageBoxButton.OK, MessageBoxImage.Information);
                    KeyPadPasswordControl.ResetPassCode();
                }
            }
            return false;
        }
        private int SignINOption = 0;
        private bool IsValid()
        {
            if (LoginSection == LoginSection.ClickInClockOut_Employee)
            {
                if (KeyPadPasswordControl.Password == Settings.ADMINPASSWORD)
                {
                    new MessageBoxWindow().Show(Properties.Resources.Invalid_Module, Properties.Resources.Module_Validation, MessageBoxButton.OK, MessageBoxImage.Information);
                    return false;
                }
            }

            /*if ((KeyPadPasswordControl.Password != Settings.ADMINPASSWORD) || ((KeyPadPasswordControl.Password != "1111") && (strSelectedUserID == "")))
            {
                return false;
            }*/

            return true;
        }
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if ((LoginSection == LoginSection.Admin) && (Settings.ActiveAdminPswdForMercury))
            {
                SignINOption = 0;
            }
            else
            {
                SignINOption = Settings.SignINOption;
            }






        }


        public void GoToFrontOffice()
        {
            LoginSection = LoginSection.POS;
            LoginMenuBorder.Visibility = Visibility.Collapsed;
            GoToPOSControl();
        }

        private void DoLogin()
        {
            if (LoginSection == LoginSection.None)
                return;

            LoginGrid.Visibility = Visibility.Collapsed;
            pnllogininfo.Visibility = Visibility.Collapsed;
            this.UpdateLayout();
            switch (LoginSection)
            {
                case LoginSection.POS:
                    GoToPOSControl();
                    //MBLW.Close has been done in POSControl.Load func after all the loading

                    break;
                case LoginSection.Admin:
                    GotoAdmin();
                    try
                    {
                        if (FormAccessor.Forms != null && FormAccessor.Forms.MsgLoadingBox != null)
                        {
                            FormAccessor.Forms.MsgLoadingBox.Hide();
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log error if needed
                    }
                    break;
                case LoginSection.ClickInClockOut_Employee:
                    GotoClickInClockOut_Employee();
                    try
                    {
                        if (FormAccessor.Forms != null && FormAccessor.Forms.MsgLoadingBox != null)
                        {
                            FormAccessor.Forms.MsgLoadingBox.Hide();
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log error if needed
                    }
                    break;
                case LoginSection.CashOut_CloseOut:
                    GotoCashOut_CloseOut();
                    try
                    {
                        if (FormAccessor.Forms != null && FormAccessor.Forms.MsgLoadingBox != null)
                        {
                            FormAccessor.Forms.MsgLoadingBox.Hide();
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log error if needed
                    }
                    break;
                case LoginSection.SalesSnapShot_Dashboard:
                    GotoSalesSnapShot_Dashboard();
                    try
                    {
                        if (FormAccessor.Forms != null && FormAccessor.Forms.MsgLoadingBox != null)
                        {
                            FormAccessor.Forms.MsgLoadingBox.Hide();
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log error if needed
                    }
                    break;
            }
            LoggedInUserTextBlock.Text = SystemVariables.CurrentUserName;
            //if (mblw != null)
            //{
            //    //mblw.Close();
            //    //mblw.Close();
            //}
        }
        private void PopupUnreadMessage(int UID)
        {
            PosDataObject.Messages objMsg = new PosDataObject.Messages();
            objMsg.Connection = new SqlConnection(SystemVariables.ConnectionString);
            int cnt = objMsg.CountUnreadMail(UID);
            if (cnt == 0) return;
            else
            {
                if (cnt == 1)
                {
                    new MessageBoxWindow().Show(Properties.Resources.You_have_1_unread_message_, Properties.Resources.Message, MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                else
                {
                    new MessageBoxWindow().Show(Properties.Resources.You_have + cnt.ToString() + Properties.Resources.unread_messages_, Properties.Resources.Message, MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
            }
        }
        private async void GotoAdmin()
        {
            if (GeneralFunctions.GetAppVersionFromDB() != GeneralFunctions.AppVersionInfo())
            {
                /*frmLicenceDlg frm_LicenceDlg = new frmLicenceDlg();
                try
                {
                    frm_LicenceDlg.ShowDialog();
                    if (frm_LicenceDlg.DialogResult == DialogResult.Cancel) return;
                }
                finally
                {
                    frm_LicenceDlg.Dispose();
                }*/

                GeneralFunctions.UpdateAppVersion();
            }

            PopupUnreadMessage(SystemVariables.CurrentUserID);

            SecurityPermission.LoadSecurityPermissionVariables();
            RefreshCloudSyncStatus();
            DefaultSecurityCheck();
            Settings.IsPOSSelected = false;

            CheckNoOfUser();

            if (Settings.ScaleDevice == "Live Weight")
            {
                if (_slport != null)
                {
                    if (_slport.IsOpen)
                    {
                        _slport.Close();
                        blAttachToLWTimer = false;
                    }
                }
            }



            try
            {
                // Hide loading popup before LoadAdmin — it can open General Settings
                // via ShowDialog when Setup is empty, which would leave the popup on top.
                try
                {
                    if (FormAccessor.Forms != null && FormAccessor.Forms.MsgLoadingBox != null)
                    {
                        FormAccessor.Forms.MsgLoadingBox.Hide();
                    }
                }
                catch
                {
                }

                if (frm_MainAdmin == null)
                {
                    frm_MainAdmin = new UserControls.frm_MainAdmin();
                    frm_MainAdmin.Name = "frm_MainAdmin";
                    ControlsGrid.Children.Add(frm_MainAdmin);
                    frm_MainAdmin.Visibility = Visibility.Visible;
                }
                else
                {
                    frm_MainAdmin.Visibility = Visibility.Visible;
                }

                //frm_MainAdmin.navControlMain.ActiveGroup = frm_MainAdmin.navGroupCustomer;
                //frm_MainAdmin.Visibility = Visibility.Visible;
                frm_MainAdmin.AdminCloseCommand = new CommandBase(OnAdminCloseCommand);
                btnFrontOffice.Visibility = Visibility.Visible;
                btnFrontOffice.Content = "FRONT OFFICE";
                frm_MainAdmin.LoadAdmin();
            }
            finally
            {

            }
        }
        private void OnAdminCloseCommand(object obj)
        {
            // Uncomment and use these if needed
            /*
            SystemVariables.DIRpath = GeneralFunctions.GetSpellChkDirectoryPath();
            SystemVariables.GMRpath = GeneralFunctions.GetSpellChkGrammarPath();
            SystemVariables.APHpath = GeneralFunctions.GetSpellChkAlphabetPath();
            Settings.LoadSettingsVariables();
            Settings.LoadStoreInfoVariables();
            Settings.LoadCentralStoreInfo();
            Settings.GetLocalSetup();
            Settings.LoadMainHeader();
            */

            if (Settings.CheckSecondMonitor == "Y" &&
                System.Windows.Forms.Screen.AllScreens.Length >= Settings.ScreenCountForSecondMonitor)
            {
                // Assign DualWindow instance
                dualWindowInstance = SharedData.DualWindowInstance;

                // Position DualWindow on the second monitor
                var screen = System.Windows.Forms.Screen.AllScreens[1];
                dualWindowInstance.WindowStartupLocation = WindowStartupLocation.Manual;
                dualWindowInstance.Left = screen.Bounds.Left;
                dualWindowInstance.Top = screen.Bounds.Top;
                dualWindowInstance.Width = screen.Bounds.Width;
                dualWindowInstance.Height = screen.Bounds.Height;
                dualWindowInstance.WindowState = WindowState.Maximized;

                // Show window
                dualWindowInstance.Show();

                // Update screen content
                if (Settings.DisplayLaneClosed == "Y")
                {
                    dualWindowInstance.HideFullScreenContent();
                    dualWindowInstance.WelcomeScreen();
                }
                else
                {
                    dualWindowInstance.HideFullScreenContent();
                    dualWindowInstance.UpdateScreen(new System.Data.DataTable(), 0, 0, 0, 0);
                }
            }
        }

        //private void OnAdminCloseCommand(object obj)
        //{
        //    /*
        //        SystemVariables.DIRpath = GeneralFunctions.GetSpellChkDirectoryPath();
        //        SystemVariables.GMRpath = GeneralFunctions.GetSpellChkGrammarPath();
        //        SystemVariables.APHpath = GeneralFunctions.GetSpellChkAlphabetPath();
        //        //Settings.InsertInitialPOSFunctionButtons();
        //        Settings.LoadSettingsVariables();
        //        Settings.LoadStoreInfoVariables();
        //        Settings.LoadCentralStoreInfo();
        //        Settings.GetLocalSetup();
        //        Settings.LoadMainHeader();*/

        //    if ((Settings.CheckSecondMonitor == "Y") && (System.Windows.Forms.Screen.AllScreens.Length >= Settings.ScreenCountForSecondMonitor))
        //    {
        //        if ((sm as SecondMonitor) != null)
        //        {
        //            SecondMonitor.ClearWeightInfo();
        //            if (Settings.DisplayLaneClosed == "Y") SecondMonitor.SetupDisplayOnLoad();
        //            else SecondMonitor.InsertItem(null, -1, "", 0, 0, 0, 0, 0, 0, 0);
        //        }
        //    }
        //}

        private async void GotoClickInClockOut_Employee()
        {
            if (GeneralFunctions.GetAppVersionFromDB() != GeneralFunctions.AppVersionInfo())
            {
                /*frmLicenceDlg frm_LicenceDlg = new frmLicenceDlg();
                try
                {
                    frm_LicenceDlg.ShowDialog();
                    if (frm_LicenceDlg.DialogResult == DialogResult.Cancel) return;
                }
                finally
                {
                    frm_LicenceDlg.Dispose();
                }*/

                GeneralFunctions.UpdateAppVersion();
            }

            PopupUnreadMessage(SystemVariables.CurrentUserID);
            //this.Visible = false;

            SecurityPermission.LoadSecurityPermissionVariables();
            RefreshCloudSyncStatus();
            DefaultSecurityCheck();

            Settings.IsPOSSelected = false;

            //  checking no. of user
            CheckNoOfUser();

            if (ClockInClockOutEmployeeControl == null)
            {
                ClockInClockOutEmployeeControl = new UserControls.ClockInClockOutEmployeeControl();
                ClockInClockOutEmployeeControl.Name = "ClockInClockOutEmployeeControl";
                ControlsGrid.Children.Add(ClockInClockOutEmployeeControl);
                ClockInClockOutEmployeeControl.Visibility = Visibility.Visible;
            }
            else
            {
                ClockInClockOutEmployeeControl.Visibility = Visibility.Visible;
            }

            //ClockInClockOutEmployeeControl.Visibility = Visibility.Visible;
            ClockInClockOutEmployeeControl.ClockInClockOutEmployeeControlClosed = new CommandBase(OnClockInClockOutEmployeeControlClosed);
            btnFrontOffice.Visibility = Visibility.Visible;
            btnFrontOffice.Content = "FRONT OFFICE";
            await ClockInClockOutEmployeeControl.Load();
        }

        private void OnClockInClockOutEmployeeControlClosed(object obj)
        {

        }

        private void GotoCashOut_CloseOut()
        {
            if (GeneralFunctions.GetAppVersionFromDB() != GeneralFunctions.AppVersionInfo())
            {
                /*frmLicenceDlg frm_LicenceDlg = new frmLicenceDlg();
                try
                {
                    frm_LicenceDlg.ShowDialog();
                    if (frm_LicenceDlg.DialogResult == DialogResult.Cancel) return;
                }
                finally
                {
                    frm_LicenceDlg.Dispose();
                }*/

                GeneralFunctions.UpdateAppVersion();
            }

            SecurityPermission.LoadSecurityPermissionVariables();
            RefreshCloudSyncStatus();
            DefaultSecurityCheck();

            Settings.IsPOSSelected = false;
            //SystemVariables.CloseOutID = GeneralFunctions.GetCloseOutID();
            //  checking no. of user
            CheckNoOfUser();
            btnFrontOffice.Visibility = Visibility.Visible;
            btnFrontOffice.Content = "FRONT OFFICE";

            if (frmCloseoutDlg_CashOut == null)
            {
                frmCloseoutDlg_CashOut = new UserControls.frmCloseoutDlg_CashOut();
                frmCloseoutDlg_CashOut.Name = "frmCloseoutDlg_CashOut";
                ControlsGrid.Children.Add(frmCloseoutDlg_CashOut);
                frmCloseoutDlg_CashOut.Visibility = Visibility.Visible;
            }
            else
            {
                frmCloseoutDlg_CashOut.Visibility = Visibility.Visible;
            }

            frmCloseoutDlg_CashOut.Visibility = Visibility.Visible;
            frmCloseoutDlg_CashOut.frmCloseoutDlg_CashOutClosed = new CommandBase(OnfrmCloseoutDlg_CashOutClosed);
            frmCloseoutDlg_CashOut.Load();
        }

        private void OnfrmCloseoutDlg_CashOutClosed(object obj)
        {

        }

        private async void GotoSalesSnapShot_Dashboard()
        {
            if (GeneralFunctions.GetRecordCount("StoreInfo") == 0)
            {
                new MessageBoxWindow().Show(Properties.Resources.You_must_login_to_ADMIN_module_and_complete_General_Setup_first_,
                    Properties.Resources.Application_Validation, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (GeneralFunctions.GetAppVersionFromDB() != GeneralFunctions.AppVersionInfo())
            {
                /*frmLicenceDlg frm_LicenceDlg = new frmLicenceDlg();
                try
                {
                    frm_LicenceDlg.ShowDialog();
                    if (frm_LicenceDlg.DialogResult == DialogResult.Cancel) return;
                }
                finally
                {
                    frm_LicenceDlg.Dispose();
                }*/

                GeneralFunctions.UpdateAppVersion();
            }

            SecurityPermission.LoadSecurityPermissionVariables();
            RefreshCloudSyncStatus();
            DefaultSecurityCheck();

            Settings.IsPOSSelected = false;

            CheckNoOfUser();

            if (frm_DashboardDlg_SalesSnapshot == null)
            {
                frm_DashboardDlg_SalesSnapshot = new UserControls.frm_DashboardDlg_SalesSnapshot();
                frm_DashboardDlg_SalesSnapshot.Name = "frm_DashboardDlg_SalesSnapshot";
                ControlsGrid.Children.Add(frm_DashboardDlg_SalesSnapshot);
                //frm_Dashboard.Visibility = Visibility.Visible;
            }
            else
            {
                //frm_Dashboard.Visibility = Visibility.Visible;
            }

            if ((SecurityPermission.AccessDashboard) || (SystemVariables.CurrentUserID <= 0))
            {
                frm_DashboardDlg_SalesSnapshot.Visibility = Visibility.Visible;
                frm_DashboardDlg_SalesSnapshot.frm_DashboardDlg_SalesSnapshotClosed = new CommandBase(Onfrm_DashboardDlg_SalesSnapshotClosed);
                btnFrontOffice.Visibility = Visibility.Visible;
                btnFrontOffice.Content = "FRONT OFFICE";
                await frm_DashboardDlg_SalesSnapshot.Load();
            }
            else
            {
                DocMessage.MsgPermission();
                LoginMenuBorder.Visibility = Visibility.Visible;
                LoginBorder.Visibility = Visibility.Collapsed;
                LoginGrid.Visibility = Visibility.Visible;
                btnFrontOffice.Visibility = Visibility.Hidden;
                LoginSection = LoginSection.None;
            }
        }

        private void Onfrm_DashboardDlg_SalesSnapshotClosed(object obj)
        {

        }

        private bool IsValidLoginID()
        {
            /*PosDataObject.Employee oemp = new PosDataObject.Employee();
            oemp.Connection = SystemVariables.Conn;
            return (oemp.DuplicateCount(LoginControl.txtUser.Text) == 1);*/
            return true;
        }
        private int CheckForClosedRegister(out bool isLoadingWindowClosed)
        {
            isLoadingWindowClosed = false;
            int closeoutId = GeneralFunctions.GetCloseOutID();
            PosDataObject.Closeout objc = new PosDataObject.Closeout();
            objc.Connection = SystemVariables.Conn;
            int trncnt = objc.FetchTransactionCount(closeoutId);
            if (trncnt == 0)
            {
                int cashfloatcnt = objc.FetchCashFloatCount(closeoutId);
                if (cashfloatcnt == 0)
                {

                    if ((SystemVariables.CurrentUserID > 0) && (!SecurityPermission.AccessCashFloat))
                    {
                        DocMessage.MsgPermission();
                        return 0;
                    }
                    else
                    {
                        bool bFlag = false;
                        blurGrid.Visibility = Visibility.Visible;
                        frm_OpenRegisterDlg frm = new frm_OpenRegisterDlg();
                        try
                        {
                            frm.CloseoutID = closeoutId;
                            try
                            {
                                if (FormAccessor.Forms != null && FormAccessor.Forms.MsgLoadingBox != null)
                                {
                                    FormAccessor.Forms.MsgLoadingBox.Close();
                                }
                            }
                            catch (Exception ex)
                            {
                                // Log error if needed
                            }
                            isLoadingWindowClosed = true;
                            frm.ShowDialog();
                            bFlag = frm.FinalFlag;
                        }
                        finally
                        {
                            frm.Close();
                            blurGrid.Visibility = Visibility.Collapsed;
                        }

                        if (bFlag)
                        {
                            return closeoutId;
                        }
                        else
                        {
                            return 0;
                        }
                    }

                }
                else
                {
                    return closeoutId;
                }
            }
            else
            {
                return closeoutId;
            }
        }
        private void DefaultSecurityCheck()
        {
            PosDataObject.Security objSecBlank = new PosDataObject.Security();
            objSecBlank.Connection = new SqlConnection(SystemVariables.ConnectionString);
            // Must run here: InsertDefaultSecurity() (below) is what seeds ShiftMaster / Employee /
            // SecurityGroup / GroupPermission. Blank check has to happen before that insert.
            bool setupEmpty = objSecBlank.IsBlankDatabase();
            // Also treat STORE ADMIN bootstrap (CurrentUserID < 0) as blank so seed still
            // gets -1 when the template already has a Setup stub.
            bool isBlankDb = setupEmpty || SystemVariables.CurrentUserID < 0;
            int auditUserId = isBlankDb ? -1 : SystemVariables.AuditUserID;

            PosDataObject.Security objSec2 = new PosDataObject.Security();
            objSec2.Connection = new SqlConnection(SystemVariables.ConnectionString);
            int ret1 = objSec2.InsertSecurityPermissionData();
            PosDataObject.Security objSec3 = new PosDataObject.Security();
            objSec3.Connection = new SqlConnection(SystemVariables.ConnectionString);
            // Bypass LoginUserID remapping (-1 → 1) so blank-DB defaults keep CreatedBy = -1
            objSec3.SetAuditUserID(auditUserId);
            int ret2 = objSec3.InsertDefaultSecurity();
            PosDataObject.Security objSec4 = new PosDataObject.Security();
            objSec4.Connection = new SqlConnection(SystemVariables.ConnectionString);
            objSec4.SetAuditUserID(auditUserId);
            int ret4 = objSec4.SetOwnerSecurity();
            if (isBlankDb)
            {
                PosDataObject.Security objSec5 = new PosDataObject.Security();
                objSec5.Connection = new SqlConnection(SystemVariables.ConnectionString);
                int ret5 = objSec5.SetBlankDbDefaultAuditUser();
            }
        }
        private void CheckNoOfUser()
        {
            Settings.LoadRegistrationVariables();
            Settings.LoadMainHeader();
            bool chkuser = true;
            if (Settings.NoUsers != 0)
            {
                int intactiveuser = GetActiveUser();
                if (intactiveuser > Settings.NoUsers) chkuser = false;
            }

            if (!chkuser)
            {
                new MessageBoxWindow().Show(Properties.Resources.No__of_users_exceed_the_registration_limit_ + "\n" + Properties.Resources.Terminating_Application___, Properties.Resources.Application_Validation, MessageBoxButton.OK, MessageBoxImage.Information);
                Application.Current.Shutdown();
            }
        }
        private int GetActiveUser()
        {
            PosDataObject.Login objlog = new PosDataObject.Login();
            objlog.Connection = new SqlConnection(SystemVariables.ConnectionString);
            return objlog.GetActiveUser();
        }
        private bool ContinueWithDemoVersion()
        {
            PosDataObject.POS clsPOS = new PosDataObject.POS();
            clsPOS.Connection = new SqlConnection(SystemVariables.ConnectionString);
            return clsPOS.ContinueWithDemoInvNo(Settings.MaxDemoInvoiceNo);
        }
        private bool IsPOSInstalled()
        {
            bool blf = false;
            try
            {
                PosExplorer psexp = new PosExplorer();
                blf = true;
            }
            catch (Exception ex)
            {
                blf = false;
            }
            return blf;
        }

        public void SetDefaultWindow()
        {
            WindowState = WindowState.Normal;
            WindowStyle = WindowStyle.SingleBorderWindow;
        }

        public void GoToPOSControl()
        {
            if (GeneralFunctions.GetAppVersionFromDB() != GeneralFunctions.AppVersionInfo())
            {
                GeneralFunctions.UpdateAppVersion();
            }

            SecurityPermission.LoadSecurityPermissionVariables();
            RefreshCloudSyncStatus();
            DefaultSecurityCheck();

            bool isLoadingWindowClosed = false;
            if (Settings.CloseoutOption == 1)
            {
                if (CheckForClosedRegister(out isLoadingWindowClosed) == 0)
                {
                    LoginMenuBorder.Visibility = Visibility.Visible;
                    LoginBorder.Visibility = Visibility.Collapsed;
                    LoginGrid.Visibility = Visibility.Visible;
                    LoginSection = LoginSection.None;
                    return;
                }
            }

            if (isLoadingWindowClosed)
            {
                //  MBLW = new MessageBoxLoadingWindow();
                try
                {
                    if (FormAccessor.Forms != null && FormAccessor.Forms.MsgLoadingBox != null)
                    {
                        FormAccessor.Forms.MsgLoadingBox.Show();
                    }

                }
                catch (Exception)
                {

                }
            }

            Settings.IsPOSSelected = true;

            //  checking no. of user
            CheckNoOfUser();

            if (Settings.DemoVersion == "Y")
            {
                if (!ContinueWithDemoVersion())
                {
                    try
                    {
                        if (FormAccessor.Forms != null && FormAccessor.Forms.MsgLoadingBox != null)
                        {
                            FormAccessor.Forms.MsgLoadingBox.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log error if needed
                    }
                    new MessageBoxWindow().Show(Properties.Resources.Maximum_no__of_invoices_exceeded_for_DEMO_Version_, Properties.Resources.DEMO_Version_Validation, MessageBoxButton.OK, MessageBoxImage.Information);
                    LoginMenuBorder.Visibility = Visibility.Visible;
                    LoginBorder.Visibility = Visibility.Collapsed;
                    LoginGrid.Visibility = Visibility.Visible;
                    LoginSection = LoginSection.None;
                    return;
                }
            }

            //if (IsPOSInstalled())
            //{

            if (Settings.ScaleDevice == "Live Weight")
            {
                if (_slport != null)
                {
                    if (_slport.IsOpen)
                    {
                        _slport.Close();
                        blAttachToLWTimer = false;
                    }
                }
            }



            try
            {
                if (POSControl == null)
                {
                    POSControl = new UserControls.POSControl();
                    ControlsGrid.Children.Add(POSControl);
                    POSControl.Visibility = Visibility.Visible;
                }
                else
                {
                    POSControl.Visibility = Visibility.Visible;
                }

                POSControl.StartServiceType = Settings.POSDefaultService;
                SetPriceLevelToday();
                POSControl.pLastLoggedTime = GetTickCount();

                POSControl.OnPOSCloseCommand = new CommandBase(OnOnPOSCloseCommand);
                //POSControl.Visibility = Visibility.Visible;
                SearchMemberTextBox.Visibility = Visibility.Hidden;
                btnFrontOffice.Visibility = Visibility.Visible;
                btnFrontOffice.Content = "SELECT CUSTOMER";
                POSControl.blfetchCustomer = false;
                POSControl.Load(FormAccessor.Forms.MsgLoadingBox);
                // GeneralFunctions.SetFocus( POSControl.txtSearch);

                try
                {

                    Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        POSControl.txtSearch.Focusable = true;
                        POSControl.txtSearch.Focus();
                    }), System.Windows.Threading.DispatcherPriority.Render);

                }
                catch
                {


                }

                Console.WriteLine("MainWindow POS Loaded");
            }
            finally
            {

            }
            //}
            //else
            //{
            //DocMessage.MsgInformation(Properties.Resources.You_must_install_POS_for__Net);
            //}


        }
        private void OnOnPOSCloseCommand(object obj)
        {
            if (obj is string param)
            {
                if (param == "timeout")
                {
                    LoginMenuBorder.Visibility = Visibility.Visible;
                    LoginBorder.Visibility = Visibility.Collapsed;
                    LoginGrid.Visibility = Visibility.Visible;
                    LoginSection = LoginSection.None;
                    return;
                }
            }

            if (Settings.CheckSecondMonitor == "Y" &&
                System.Windows.Forms.Screen.AllScreens.Length >= Settings.ScreenCountForSecondMonitor)
            {
                // Step 1: Create and assign DualWindow instance
                dualWindowInstance = SharedData.DualWindowInstance;

                // Step 2: Position on second monitor
                var screen = System.Windows.Forms.Screen.AllScreens[1];
                dualWindowInstance.WindowStartupLocation = WindowStartupLocation.Manual;
                dualWindowInstance.Left = screen.Bounds.Left;
                dualWindowInstance.Top = screen.Bounds.Top;
                dualWindowInstance.Width = screen.Bounds.Width;
                dualWindowInstance.Height = screen.Bounds.Height;
                dualWindowInstance.WindowState = WindowState.Maximized;

                dualWindowInstance.Show();

                // Step 3: Show appropriate content
                if (GeneralFunctions.RegisteredModules().Contains("POS"))
                {
                    if (Settings.DisplayLaneClosed == "Y")
                    {
                        dualWindowInstance.HideFullScreenContent();
                        dualWindowInstance.WelcomeScreen();
                    }
                    else
                    {
                        if (Settings.ScaleDevice == "Live Weight")
                        {
                            DummyCall_LiveWeightScale();
                        }
                        else
                        {
                            dualWindowInstance.HideFullScreenContent();
                        }

                        // Show empty or reset cart screen
                        //dualWindowInstance.UpdateScreen(new System.Data.DataTable(), 0, 0, 0, 0);
                    }
                }
            }
        }

        //private void OnOnPOSCloseCommand(object obj)
        //{
        //    if (obj is string param)
        //    {
        //        if (param == "timeout")
        //        {
        //            LoginMenuBorder.Visibility = Visibility.Visible;
        //            LoginBorder.Visibility = Visibility.Collapsed;
        //            LoginGrid.Visibility = Visibility.Visible;
        //            LoginSection = LoginSection.None;
        //            return;
        //        }
        //    }

        //    if ((Settings.CheckSecondMonitor == "Y") && (System.Windows.Forms.Screen.AllScreens.Length >= Settings.ScreenCountForSecondMonitor))
        //    {
        //        if ((sm as SecondMonitor) == null) sm = new SecondMonitor(true);
        //        SecondMonitor.ClearWeightInfo();
        //        if (GeneralFunctions.RegisteredModules().Contains("POS"))
        //        {
        //            if (Settings.DisplayLaneClosed == "Y")
        //            {
        //                SecondMonitor.ClearWeightInfo();
        //                SecondMonitor.SetupDisplayOnLoad();
        //            }
        //            else
        //            {
        //                if (Settings.ScaleDevice == "Live Weight")
        //                {
        //                    DummyCall_LiveWeightScale();
        //                }
        //                else
        //                {
        //                    SecondMonitor.ClearWeightInfo();
        //                }
        //                SecondMonitor.InsertItem(null, -1, "", 0, 0, 0, 0, 0, 0, 0);
        //            }
        //        }
        //    }
        //}

        public void DummyCall_LiveWeightScale()
        {
            try
            {
                if (Settings.COMPort != "(None)")
                {
                    int bd = GeneralFunctions.fnInt32(Settings.BaudRate);
                    int dbit = GeneralFunctions.fnInt32(Settings.DataBits);
                    Parity p = Parity.None;
                    StopBits sb = StopBits.One;
                    Handshake hshk = Handshake.None;
                    if (Settings.Parity == "Even") p = Parity.Even;
                    if (Settings.Parity == "Mark") p = Parity.Mark;
                    if (Settings.Parity == "None") p = Parity.None;
                    if (Settings.Parity == "Odd") p = Parity.Odd;
                    if (Settings.Parity == "Space") p = Parity.Space;

                    if (Settings.StopBits == "None") sb = StopBits.None;
                    if (Settings.StopBits == "One") sb = StopBits.One;
                    if (Settings.StopBits == "OnePointFive") sb = StopBits.OnePointFive;
                    if (Settings.StopBits == "Two") sb = StopBits.Two;

                    if (Settings.Handshake == "None") hshk = Handshake.None;
                    if (Settings.Handshake == "RequstToSend") hshk = Handshake.RequestToSend;
                    if (Settings.Handshake == "RequstToSendXOnXOff") hshk = Handshake.RequestToSendXOnXOff;
                    if (Settings.Handshake == "XOnXOff") hshk = Handshake.XOnXOff;

                    _slport = new SerialPort(Settings.COMPort, bd, p, dbit, sb);
                    _slport.Handshake = hshk;
                    _slport.ReadTimeout = GeneralFunctions.fnInt32(Settings.Timeout) < 3000 ? 3000 : GeneralFunctions.fnInt32(Settings.Timeout);
                    _slport.WriteTimeout = GeneralFunctions.fnInt32(Settings.Timeout) < 3000 ? 3000 : GeneralFunctions.fnInt32(Settings.Timeout);
                    try
                    {
                        if (!(_slport.IsOpen)) _slport.Open();
                    }
                    catch
                    {
                    }
                    finally
                    {
                        _slport.Close();
                        _slport.Dispose();
                    }
                }
                else
                {
                }
            }
            catch
            {
            }
        }
        private SecondMonitor sm;
        private DualWindow dualWindowInstance;

        [DllImport("kernel32.dll")]
        public static extern uint GetTickCount();
        private void SetPriceLevelToday()
        {
            string dtPL = GetPLDate();
            bool updt = false;
            if (dtPL == "")
            {
                updt = true;
            }
            else
            {
                if (GeneralFunctions.fnDate(dtPL).Date != DateTime.Now.Date) updt = true;
                else updt = false;
            }
            if (updt)
            {
                string updtstr = UpdatePLDate();
                Settings.LoadSettingsVariables();
                Settings.LoadScaleGraduation();
            }
        }
        private string GetPLDate()
        {
            PosDataObject.POS objPOS = new PosDataObject.POS();
            objPOS.Connection = new SqlConnection(SystemVariables.ConnectionString);
            return objPOS.GetPriceLevelApplicableDate();
        }

        private string UpdatePLDate()
        {
            PosDataObject.POS objPOS = new PosDataObject.POS();
            objPOS.Connection = new SqlConnection(SystemVariables.ConnectionString);
            objPOS.LoginUserID = SystemVariables.CurrentUserID;
            return objPOS.UpdatePriceLevelApplicableDate();
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            /*if (string.IsNullOrEmpty(LoginControl.txtUser.Text) && (!string.IsNullOrEmpty(LoginControl.txtPswd.PasswordBox.Password) && LoginControl.txtPswd.PasswordBox.Password == Settings.ADMINPASSWORD))
            {
                LoginControl.LoginButton.IsEnabled = true;
            }
            else
            {
                if (SignINOption == 0)
                {
                    LoginControl.LoginButton.IsEnabled = !string.IsNullOrEmpty(LoginControl.txtUser.Text) && !string.IsNullOrEmpty(LoginControl.txtPswd.PasswordBox.Password);
                }

                if (SignINOption == 1)
                {
                    LoginControl.LoginButton.IsEnabled = !string.IsNullOrEmpty(LoginControl.txtUser.Text);
                }

                if (SignINOption == 2)
                {
                    LoginControl.LoginButton.IsEnabled = !string.IsNullOrEmpty(LoginControl.txtPswd.PasswordBox.Password);
                }
            }*/
            //LoginControl.LoginButton.IsEnabled = !string.IsNullOrEmpty(LoginControl.txtUser.Text) && !string.IsNullOrEmpty(LoginControl.txtPswd.PasswordBox.Password);
        }

        private void ShowTouchKeyboardButton_Click(object sender, RoutedEventArgs e)
        {
            ResMan.ShowFullKeyboard();
        }

        private void TxtUser_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            /*if (string.IsNullOrEmpty(LoginControl.txtUser.Text) && (!string.IsNullOrEmpty(LoginControl.txtPswd.PasswordBox.Password) && LoginControl.txtPswd.PasswordBox.Password == Settings.ADMINPASSWORD))
            {
                LoginControl.LoginButton.IsEnabled = true;
            }
            else
            {
                if (SignINOption == 0)
                {
                    LoginControl.LoginButton.IsEnabled = !string.IsNullOrEmpty(LoginControl.txtUser.Text) && !string.IsNullOrEmpty(LoginControl.txtPswd.PasswordBox.Password);
                }

                if (SignINOption == 1)
                {
                    LoginControl.LoginButton.IsEnabled = !string.IsNullOrEmpty(LoginControl.txtUser.Text);
                }

                if (SignINOption == 2)
                {
                    LoginControl.LoginButton.IsEnabled = !string.IsNullOrEmpty(LoginControl.txtPswd.PasswordBox.Password);
                }
            }*/
            //LoginControl.LoginButton.IsEnabled = !string.IsNullOrEmpty(LoginControl.txtUser.Text) && !string.IsNullOrEmpty(LoginControl.txtPswd.PasswordBox.Password);
        }

        #endregion LoginBorder
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // New design: open straight on Select Employee (the old module menu is gone).
            // (LoginBorder is visible from the first frame, so nothing old or blank flashes before it fills in.)
            Dispatcher.BeginInvoke(new System.Action(() =>
            {
                if (!_loginHomeShown) ShowLoginHome();
            }), DispatcherPriority.Loaded);

            if (Settings.CheckSecondMonitor == "Y" &&
                System.Windows.Forms.Screen.AllScreens.Length >= Settings.ScreenCountForSecondMonitor)
            {
                bool blsm = false;
                if (GeneralFunctions.RegisteredModules().Contains("POS")) blsm = true;
                if (GeneralFunctions.RegisteredModules().Contains("SCALE")) blsm = true;

                if (blsm)
                {
                    dualWindowInstance = SharedData.DualWindowInstance;

                    if (dualWindowInstance != null)
                    {
                        try
                        {
                            if (!dualWindowInstance.IsLoaded)
                                dualWindowInstance.Show();

                            if (Settings.ApplicationSecondMonitor != string.Empty)
                                dualWindowInstance.ShowFullScreenContent();

                            if (Settings.DisplayLaneClosed == "Y")
                                dualWindowInstance.WelcomeScreen();
                            else
                            {
                                if (Settings.ScaleDevice == "Live Weight")
                                    DummyCall_LiveWeightScale();

                                dualWindowInstance.WelcomeScreen();
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.ToString());
                        }
                    }
                }
            }
        }

        //private void Window_Loaded(object sender, RoutedEventArgs e)
        //{
        //    if ((Settings.CheckSecondMonitor == "Y") && (System.Windows.Forms.Screen.AllScreens.Length >= Settings.ScreenCountForSecondMonitor))
        //    {
        //        bool blsm = false;
        //        if (GeneralFunctions.RegisteredModules().Contains("POS")) blsm = true;
        //        if (GeneralFunctions.RegisteredModules().Contains("SCALE")) blsm = true; // && (Settings.AdvtScale == "Y")

        //        if (blsm)
        //        {
        //            if ((sm as SecondMonitor) == null) sm = new SecondMonitor(true);
        //            SecondMonitor.ClearWeightInfo();
        //            if (GeneralFunctions.RegisteredModules().Contains("POS"))
        //            {
        //                if (Settings.DisplayLaneClosed == "Y")
        //                {
        //                    SecondMonitor.ClearWeightInfo();
        //                    SecondMonitor.SetupDisplayOnLoad();
        //                }
        //                else
        //                {
        //                    if (Settings.ScaleDevice == "Live Weight")
        //                    {
        //                        DummyCall_LiveWeightScale();
        //                        //tmrLW.Enabled = true;

        //                    }
        //                    else
        //                    {
        //                        SecondMonitor.ClearWeightInfo();
        //                    }
        //                    SecondMonitor.InsertItem(null, -1, "", 0, 0, 0, 0, 0, 0, 0);
        //                }
        //            }
        //            if (GeneralFunctions.RegisteredModules().Contains("SCALE") && !GeneralFunctions.RegisteredModules().Contains("POS"))
        //            {
        //                if (Settings.ScaleDevice == "Live Weight")
        //                {
        //                    DummyCall_LiveWeightScale();
        //                    //tmrLW.Enabled = true;
        //                }
        //                else
        //                {
        //                    SecondMonitor.ClearWeightInfo();
        //                }
        //                SecondMonitor.SetupDisplayOnScaleLoad();

        //                if ((Settings.ScaleDevice == "Live Weight") || (Settings.ScaleDevice == "Datalogic Scale"))
        //                {
        //                    SecondMonitor.AddScaleInfo("", "", "0.00", false, "", "", false);
        //                }
        //            }
        //            ExecuteSecondMonitorApplication();
        //        }
        //    }
        //}





        public void LoadEmployees()
        {
            strSelectedUserID = "";
            KeyPadPasswordControl.ResetPassCode();
            pnlEmp.Children.Clear();
            _empCards.Clear();
            _empDirectory.Clear();
            _empCardIndex = 0;
            _empRoles = null;
            UpdateLoggingInAs(null);
            PosDataObject.Login employee = new PosDataObject.Login();
            employee.Connection = SystemVariables.Conn;
            DataTable dtbl = new DataTable();
            dtbl = employee.FetchAllEmployees();
            if (dtbl == null) return;
            string firstEmpId = null;
            var cards = new List<FrameworkElement>();
            foreach (DataRow dr in dtbl.Rows)
            {
                if (firstEmpId == null) firstEmpId = dr["EmployeeID"].ToString();
                cards.Add(CreateEmployeeCard(dr));
            }
            LayoutEmpPages(cards);
            ScrollViewerEmp.ScrollToHorizontalOffset(0);
            UpdateEmpArrows();

            // The first employee is selected by default (requested). The passcode is checked against the
            // selected employee, so anyone else taps their own card before entering their PIN.
            if (firstEmpId != null)
            {
                strSelectedUserID = firstEmpId;
                string sel = firstEmpId;
                Dispatcher.BeginInvoke(new System.Action(() =>
                {
                    if (strSelectedUserID == sel) SetSeletionStyle(sel);
                    InitializeUserControls();
                }), DispatcherPriority.Loaded);
            }
        }

        /// <summary>
        /// Puts the employee cards into pages of up to _empCols across x 2 rows; the ScrollViewer shows one page at a time.
        /// Pages start top-left under the header: 1-3 people sit in one row, more use two rows (4 = 2 x 2, 5-6 = 3 x 2, 7-8 = 4 x 2).
        /// </summary>
        private void LayoutEmpPages(List<FrameworkElement> cards)
        {
            pnlEmp.Children.Clear();
            ScrollViewerEmp.Width = _empCols * EmpCardStep;
            System.Windows.Controls.Primitives.UniformGrid page = null;
            int total = cards.Count;
            for (int n = 0; n < total; n++)
            {
                if (n % EmpPageSize == 0)
                {
                    int left = Math.Min(EmpPageSize, total - n);
                    int rows = left > 3 ? 2 : 1;
                    int cols = rows == 1 ? left : (int)Math.Ceiling(left / 2.0);
                    page = new System.Windows.Controls.Primitives.UniformGrid
                    {
                        Columns = Math.Max(1, cols),
                        Rows = rows,
                        Width = Math.Max(1, cols) * EmpCardStep,
                        HorizontalAlignment = HorizontalAlignment.Left,
                        VerticalAlignment = VerticalAlignment.Top
                    };
                    var pageHost = new Grid { Width = _empCols * EmpCardStep };
                    pageHost.Children.Add(page);
                    pnlEmp.Children.Add(pageHost);
                }
                page.Children.Add(cards[n]);
            }
        }

        /// <summary>Switch between 4 and 3 cards per row (wide vs 4:3 screens), keeping the cards already built.</summary>
        private void SetEmpColumns(int cols)
        {
            if (cols == _empCols || pnlEmp == null) return;
            var cards = new List<FrameworkElement>();
            foreach (var host in pnlEmp.Children.OfType<Grid>())
                foreach (var pg in host.Children.OfType<System.Windows.Controls.Primitives.UniformGrid>())
                {
                    cards.AddRange(pg.Children.OfType<FrameworkElement>());
                    pg.Children.Clear();
                }
            _empCols = cols;
            LayoutEmpPages(cards);
            int index = _empDirectory.FindIndex(x => x.Id == strSelectedUserID);
            ScrollViewerEmp.ScrollToHorizontalOffset(index >= 0 ? (index / EmpPageSize) * EmpPageWidth : 0);
            Dispatcher.BeginInvoke(new System.Action(UpdateEmpArrows), DispatcherPriority.Loaded);
        }

        /// <summary>Visual parts of one employee card, kept so selection can restyle it.</summary>
        private class EmpCardParts
        {
            public string Name;
            public Border Card;
            public Border Ring;
            public Border Avatar;
            public TextBlock Initials;
            public System.Windows.Shapes.Path PersonIcon;
            public Border Tick;
            public System.Windows.Shapes.Path LockIcon;
            public TextBlock LockText;
            public System.Windows.Media.Brush AvatarBg;
            public System.Windows.Media.Brush AvatarFg;
            public string IdleText;
        }

        private readonly Dictionary<string, EmpCardParts> _empCards = new Dictionary<string, EmpCardParts>();
        private Dictionary<string, string> _empRoles;
        private int _empCardIndex;

        // Avatar tints from the mock-up (navy, teal, amber, purple) + green
        private static readonly string[][] EmpTints =
        {
            new[] { "#E6E8F3", "#2F3460" }, new[] { "#E3F1F4", "#2D7F8F" }, new[] { "#FBEEDD", "#A8661B" },
            new[] { "#EFE6F7", "#7647A3" }, new[] { "#E5F6EC", "#1F9D55" }
        };

        /// <summary>Employee role = security group name (Employee.ProfileID -> SecurityGroup.GroupName).</summary>
        private Dictionary<string, string> LoadEmployeeRoles()
        {
            var roles = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                using (var conn = new System.Data.SqlClient.SqlConnection(SystemVariables.ConnectionString))
                using (var cmd = new System.Data.SqlClient.SqlCommand(
                    "select e.EmployeeID, g.GroupName from Employee e left join SecurityGroup g on g.ID = e.ProfileID", conn))
                {
                    conn.Open();
                    using (var rd = cmd.ExecuteReader())
                        while (rd.Read())
                            roles[rd["EmployeeID"].ToString()] = rd["GroupName"] == DBNull.Value ? "" : rd["GroupName"].ToString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("LoadEmployeeRoles: " + ex.Message);
            }
            return roles;
        }

        private static System.Windows.Media.SolidColorBrush Hex(string hex)
        {
            return new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(hex));
        }

        /// <summary>Employee card (XeposDesign 03-employee-login): initials avatar, name, role, passcode status.</summary>
        private FrameworkElement CreateEmployeeCard(DataRow dr)
        {
            if (_empRoles == null) _empRoles = LoadEmployeeRoles();
            string empId = dr["EmployeeID"].ToString();
            string fullName = dr["UserName"].ToString().Trim();
            string initials = dr["DisplayName"].ToString().Trim();
            if (initials.Length == 0 && fullName.Length > 0) initials = fullName.Substring(0, 1).ToUpper();
            string role;
            if (!_empRoles.TryGetValue(empId, out role) || string.IsNullOrWhiteSpace(role)) role = "Employee";

            PosDataObject.Login objLogin3 = new PosDataObject.Login();
            objLogin3.Connection = SystemVariables.Conn;
            bool blClockedIn = objLogin3.IsNotClockoutEmployee(empId);
            _empDirectory.Add(new EmpDirEntry { Id = empId, Name = fullName, Initials = initials, ClockedIn = blClockedIn });   // for View all

            bool blNoPasscode = false;
            if (LoginSection == LoginSection.POS)
            {
                PosDataObject.Login objLogin = new PosDataObject.Login();
                objLogin.Connection = SystemVariables.Conn;
                blNoPasscode = objLogin.IsNotForcedPasscode(empId);
            }

            string[] tint = EmpTints[_empCardIndex++ % EmpTints.Length];
            var parts = new EmpCardParts
            {
                Name = fullName,
                AvatarBg = Hex(tint[0]),
                AvatarFg = Hex(tint[1]),
                IdleText = blNoPasscode ? "Tap to login" : "Passcode"
            };
            var semi = this.FindResource("ND.Font.SemiBold") as System.Windows.Media.FontFamily;

            // root: 206 x 178 card + 8px margin (= 16px gap); the ring sits 8px outside the card
            Grid root = new Grid { Width = 206, Height = 178, Margin = new Thickness(8, 18, 8, 0), Tag = empId, Cursor = Cursors.Hand, VerticalAlignment = VerticalAlignment.Top };
            root.PreviewMouseLeftButtonDown += ButtonEmpId_Click;
            root.RenderTransform = new TranslateTransform();

            parts.Ring = new Border { Margin = new Thickness(-8), CornerRadius = new CornerRadius(24), Background = Hex("#38FFFFFF"), Visibility = Visibility.Collapsed };
            root.Children.Add(parts.Ring);

            parts.Card = new Border
            {
                CornerRadius = new CornerRadius(18),
                Background = System.Windows.Media.Brushes.White,
                BorderThickness = new Thickness(3),
                BorderBrush = System.Windows.Media.Brushes.Transparent,
                Effect = this.FindResource("ND.Shadow") as System.Windows.Media.Effects.Effect,
                ToolTip = blClockedIn ? fullName + " - clocked in" : fullName
            };
            root.Children.Add(parts.Card);

            StackPanel stack = new StackPanel { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };
            parts.Initials = new TextBlock
            {
                Text = initials,
                FontFamily = this.FindResource("ND.Font.ExtraBold") as System.Windows.Media.FontFamily,
                FontSize = 22,
                Foreground = parts.AvatarFg,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            // new design: outline person icon (initials kept for code references, not shown)
            parts.AvatarBg = System.Windows.Media.Brushes.Transparent;
            parts.PersonIcon = NewIcon("ND.Icon.Person", "#1B1D33", 40, 42, 1.7);
            parts.Avatar = new Border
            {
                Width = 64, Height = 64, CornerRadius = new CornerRadius(32),
                Background = parts.AvatarBg, HorizontalAlignment = HorizontalAlignment.Center,
                Child = parts.PersonIcon
            };
            stack.Children.Add(parts.Avatar);
            stack.Children.Add(new TextBlock
            {
                Text = fullName,
                FontFamily = this.FindResource("ND.Font.Bold") as System.Windows.Media.FontFamily,
                FontSize = 21,
                Foreground = Hex("#1B1D33"),
                HorizontalAlignment = HorizontalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis,
                MaxWidth = 186,
                Margin = new Thickness(0, 8, 0, 0)
            });
            // role line dropped in the new design (name + passcode only); kept as the card's tooltip
            parts.Card.ToolTip = (blClockedIn ? fullName + " - clocked in" : fullName) + " (" + role + ")";
            StackPanel lockLine = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 6, 0, 0) };
            parts.LockIcon = NewIcon("ND.Icon.Lock", "#6B7389", 13, 15, 1.9);
            lockLine.Children.Add(parts.LockIcon);
            parts.LockText = new TextBlock { Text = parts.IdleText, FontFamily = semi, FontSize = 14, Foreground = Hex("#6B7389"), Margin = new Thickness(6, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
            lockLine.Children.Add(parts.LockText);
            stack.Children.Add(lockLine);
            root.Children.Add(stack);

            if (blClockedIn)
            {
                root.Children.Add(new System.Windows.Shapes.Ellipse
                {
                    Width = 10, Height = 10, Fill = Hex("#1F9D55"),
                    HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top,
                    Margin = new Thickness(16, 16, 0, 0), ToolTip = "Clocked in"
                });
            }

            var tickPath = NewIcon("ND.Icon.Check", "#FFFFFF", 15, 12, 3);
            parts.Tick = new Border
            {
                Width = 30, Height = 30, CornerRadius = new CornerRadius(15), Background = Hex("#1E88E5"),
                HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0, 12, 12, 0), Visibility = Visibility.Collapsed, Child = tickPath
            };
            root.Children.Add(parts.Tick);

            _empCards[empId] = parts;
            return root;
        }

        private System.Windows.Shapes.Path NewIcon(string key, string color, double w, double h, double thickness)
        {
            return new System.Windows.Shapes.Path
            {
                Data = this.FindResource(key) as System.Windows.Media.Geometry,
                Style = this.FindResource("ND.IconPath") as Style,
                Stroke = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(color)),
                StrokeThickness = thickness,
                Width = w,
                Height = h
            };
        }

        private void InitializeUserControls()
        {
            if (LoginSection == LoginSection.POS)
            {
                if (POSControl == null)
                {
                    POSControl = new UserControls.POSControl();
                    POSControl.Name = "POSControl";
                    ControlsGrid.Children.Add(POSControl);
                    POSControl.Visibility = Visibility.Collapsed;
                }
            }
            if (LoginSection == LoginSection.Admin)
            {
                if (frm_MainAdmin == null)
                {
                    frm_MainAdmin = new UserControls.frm_MainAdmin();
                    frm_MainAdmin.Name = "frm_MainAdmin";
                    ControlsGrid.Children.Add(frm_MainAdmin);
                    frm_MainAdmin.Visibility = Visibility.Collapsed;
                }
            }
            if (LoginSection == LoginSection.ClickInClockOut_Employee)
            {
                if (ClockInClockOutEmployeeControl == null)
                {
                    ClockInClockOutEmployeeControl = new UserControls.ClockInClockOutEmployeeControl();
                    ClockInClockOutEmployeeControl.Name = "ClockInClockOutEmployeeControl";
                    ControlsGrid.Children.Add(ClockInClockOutEmployeeControl);
                    ClockInClockOutEmployeeControl.Visibility = Visibility.Collapsed;
                }
            }
            if (LoginSection == LoginSection.CashOut_CloseOut)
            {
                if (frmCloseoutDlg_CashOut == null)
                {
                    frmCloseoutDlg_CashOut = new UserControls.frmCloseoutDlg_CashOut();
                    frmCloseoutDlg_CashOut.Name = "frmCloseoutDlg_CashOut";
                    ControlsGrid.Children.Add(frmCloseoutDlg_CashOut);
                    frmCloseoutDlg_CashOut.Visibility = Visibility.Collapsed;
                }
            }
            if (LoginSection == LoginSection.SalesSnapShot_Dashboard)
            {
                if (frm_DashboardDlg_SalesSnapshot == null)
                {
                    frm_DashboardDlg_SalesSnapshot = new UserControls.frm_DashboardDlg_SalesSnapshot();
                    frm_DashboardDlg_SalesSnapshot.Name = "frm_DashboardDlg_SalesSnapshot";
                    ControlsGrid.Children.Add(frm_DashboardDlg_SalesSnapshot);
                    frm_DashboardDlg_SalesSnapshot.Visibility = Visibility.Collapsed;
                }
            }
        }

        private void ButtonEmpId_Click(object sender, RoutedEventArgs e)
        {
            string selectedempId = (sender as FrameworkElement).Tag.ToString();
            Dispatcher.BeginInvoke(new System.Action(() => SetSeletionStyle(selectedempId)));
            strSelectedUserID = selectedempId;
            if (!string.IsNullOrEmpty(KeyPadPasswordControl.Password)) KeyPadPasswordControl.ResetPassCode();

            Dispatcher.BeginInvoke(new System.Action(() => InitializeUserControls()));

            if (LoginSection == LoginSection.POS && !_clockMode)   // a clock tile always needs the passcode
            {

                PosDataObject.Login objLogin = new PosDataObject.Login();
                objLogin.Connection = SystemVariables.Conn;
                bool blflg = objLogin.IsNotForcedPasscode(selectedempId);

                if (blflg)
                {
                    //Cursor = Cursors.Wait;
                    int intLogID = 0;
                    string strLogCode = "";
                    string strLogName = "";
                    bool blNew = false;
                    bool bllocked = false;
                    bool blExpired = false;
                    string strExpireDue = "";
                    if (((strSelectedUserID == "1") || (strSelectedUserID == "")) && (KeyPadPasswordControl.Password == "1111"))
                    {
                        if (LoginSection != LoginSection.ClickInClockOut_Employee)
                        {
                            if (GeneralFunctions.GetRecordCount("Employee") == 0) blNew = true;
                        }
                    }

                    if (IsValid() || blNew)
                    {
                        if (blNew)
                        {
                            SystemVariables.CurrentUserCode = "";
                            SystemVariables.CurrentUserName = "STORE ADMIN";
                            SystemVariables.CurrentUserID = -1;
                        }
                        else if (KeyPadPasswordControl.Password == Settings.ADMINPASSWORD)
                        {
                            SystemVariables.CurrentUserCode = "";
                            SystemVariables.CurrentUserName = "ADMIN";
                            SystemVariables.CurrentUserID = 0;
                        }
                        else
                        {
                            string apswd = "";
                            bool freqd = false;

                            PosDataObject.Login objLogin1 = new PosDataObject.Login();
                            objLogin1.Connection = SystemVariables.Conn;
                            int intreturn = objLogin1.GetLoginDetails(1, strSelectedUserID, KeyPadPasswordControl.Password,
                                                                     freqd, apswd, ref intLogID, ref strLogCode, ref strLogName,
                                                                     ref bllocked, ref strExpireDue, ref blExpired);
                            if (intreturn == 0)
                            {
                                new MessageBoxWindow().Show(Properties.Resources.Invalid_Login_ID___Password, Properties.Resources.Login_Validation, MessageBoxButton.OK, MessageBoxImage.Information);
                                return;
                            }

                            SystemVariables.CurrentUserCode = strLogCode;
                            SystemVariables.CurrentUserName = strLogName;
                            SystemVariables.CurrentUserID = intLogID;

                        }
                        Settings.GetUserCustomizationParameters();
                        DoLogin();
                    }
                }
            }
        }

        public void ResetSeletionStyle()
        {
            strSelectedUserID = "";
            SetSeletionStyle(null);
        }

        /// <summary>Selected card: lifted, navy ring + soft white halo, filled avatar, amber tick (null clears all).</summary>
        private void SetSeletionStyle(string seletedTag)
        {
            EmpCardParts selected = null;
            foreach (var kv in _empCards)
            {
                var c = kv.Value;
                bool isSel = seletedTag != null && kv.Key == seletedTag;
                if (isSel) selected = c;
                c.Card.BorderBrush = isSel ? (System.Windows.Media.Brush)Hex("#1E6FD9") : System.Windows.Media.Brushes.Transparent;
                c.Ring.Visibility = isSel ? Visibility.Visible : Visibility.Collapsed;
                c.Tick.Visibility = isSel ? Visibility.Visible : Visibility.Collapsed;
                c.Avatar.Background = c.AvatarBg;   // selected: white avatar, blue person icon
                c.Initials.Foreground = isSel ? (System.Windows.Media.Brush)Hex("#1E6FD9") : c.AvatarFg;
                if (c.PersonIcon != null) c.PersonIcon.Stroke = isSel ? (System.Windows.Media.Brush)Hex("#1E6FD9") : (System.Windows.Media.Brush)Hex("#1B1D33");
                if (c.PersonIcon != null) { c.PersonIcon.Width = 40; c.PersonIcon.Height = 42; }
                var accent = isSel ? Hex("#1E6FD9") : Hex("#6B7389");
                c.LockText.Text = isSel ? "Selected" : c.IdleText;
                c.LockText.Foreground = accent;
                c.LockIcon.Stroke = accent;
                c.LockIcon.Data = this.FindResource(isSel ? "ND.Icon.LockOpen" : "ND.Icon.Lock") as System.Windows.Media.Geometry;
                var root = c.Card.Parent as FrameworkElement;
                if (root != null && root.RenderTransform is TranslateTransform) ((TranslateTransform)root.RenderTransform).Y = isSel ? -10 : 0;
            }
            UpdateLoggingInAs(selected != null ? selected.Name : null);
        }

        /// <summary>"Logging in as <b>Name</b>" under Enter Passcode.</summary>
        private void UpdateLoggingInAs(string name)
        {
            if (txtLoggingInAs == null) return;
            txtLoggingInAs.Inlines.Clear();
            if (string.IsNullOrEmpty(name))
            {
                txtLoggingInAs.Inlines.Add(new System.Windows.Documents.Run("Select your account to continue"));
                return;
            }
            txtLoggingInAs.Inlines.Add(new System.Windows.Documents.Run("Logging in as "));
            txtLoggingInAs.Inlines.Add(new System.Windows.Documents.Run(name)
            {
                FontFamily = this.FindResource("ND.Font.Bold") as System.Windows.Media.FontFamily,
                Foreground = Hex("#1B1D33")
            });
        }

        /// <summary>Footer line (product, version, date and time).</summary>
        private void UpdateLoginInfo()
        {
            if (txtLoginFooter == null) return;
            try
            {
                var v = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
                string brand = SoftwareNameTextBlock != null && !string.IsNullOrWhiteSpace(SoftwareNameTextBlock.Text)
                    ? SoftwareNameTextBlock.Text : "XEPOS Retail";
                txtLoginFooter.Text = brand;
                txtLoginCopyright.Text = "© " + DateTime.Now.Year + " Express Payments. All Rights Reserved.";
                txtLoginVersion.Text = "Version " + v.Major + "." + v.Minor + "." + v.Build;
            }
            catch (Exception ex)
            {
                Console.WriteLine("UpdateLoginInfo: " + ex.Message);
            }
        }

        /// <summary>
        ///     Replica of SetSeletionStyle with additional dockpanel handled.
        ///     As button is added in dockpanel to make border/side area clickable too
        ///     Tanzeel.Ali
        /// </summary>
        /// <param name="seletedTag"></param>
        private void SetSeletionStyleNew(string seletedTag)
        {
            foreach (UIElement c in pnlEmp.Children)
            {
                if (c is Grid)
                {
                    foreach (UIElement c1 in (c as Grid).Children)
                    {
                        if (c1 is Grid)
                        {
                            foreach (UIElement c2Grid in (c1 as Grid).Children)
                            {
                                if (c2Grid is DockPanel)
                                {
                                    foreach (UIElement c2 in (c2Grid as DockPanel).Children)
                                    {
                                        if (c2 is System.Windows.Controls.Button)
                                        {
                                            if ((c2 as System.Windows.Controls.Button).Tag.ToString() != seletedTag)
                                            {
                                                if (SystemVariables.SelectedTheme == "Light")
                                                {
                                                    (c2 as System.Windows.Controls.Button).BorderBrush = new System.Windows.Media.SolidColorBrush(((System.Windows.Media.SolidColorBrush)(c2 as System.Windows.Controls.Button).Background).Color) { Opacity = 0.2 };
                                                }
                                                if (SystemVariables.SelectedTheme == "Dark")
                                                {
                                                    (c2 as System.Windows.Controls.Button).BorderBrush = new System.Windows.Media.SolidColorBrush(((System.Windows.Media.SolidColorBrush)(c2 as System.Windows.Controls.Button).Background).Color) { Opacity = 0.5 };
                                                }
                                            }
                                            else
                                            {
                                                if (SystemVariables.SelectedTheme == "Light")
                                                {
                                                    (c2 as System.Windows.Controls.Button).BorderBrush = new System.Windows.Media.SolidColorBrush(((System.Windows.Media.SolidColorBrush)(c2 as System.Windows.Controls.Button).Background).Color) { Opacity = 0.5 };
                                                }
                                                if (SystemVariables.SelectedTheme == "Dark")
                                                {
                                                    (c2 as System.Windows.Controls.Button).BorderBrush = new System.Windows.Media.SolidColorBrush(((System.Windows.Media.SolidColorBrush)(c2 as System.Windows.Controls.Button).Background).Color) { Opacity = 0.2 };
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        private string GetStyleIndex(string strch)
        {
            string indx = "";
            if ((strch.ToUpper() == "A") || (strch.ToUpper() == "B") || (strch == "0"))
            {
                indx = "1";
            }
            if ((strch.ToUpper() == "C") || (strch.ToUpper() == "D") || (strch == "1"))
            {
                indx = "2";
            }
            if ((strch.ToUpper() == "E") || (strch.ToUpper() == "F") || (strch == "2"))
            {
                indx = "3";
            }
            if ((strch.ToUpper() == "G") || (strch.ToUpper() == "H") || (strch == "3"))
            {
                indx = "4";
            }
            if ((strch.ToUpper() == "I") || (strch.ToUpper() == "J") || (strch == "4"))
            {
                indx = "5";
            }
            if ((strch.ToUpper() == "K") || (strch.ToUpper() == "L") || (strch == "5"))
            {
                indx = "6";
            }
            if ((strch.ToUpper() == "M") || (strch.ToUpper() == "N") || (strch == "6"))
            {
                indx = "7";
            }
            if ((strch.ToUpper() == "O") || (strch.ToUpper() == "P") || (strch == "7"))
            {
                indx = "8";
            }
            if ((strch.ToUpper() == "Q") || (strch.ToUpper() == "R") || (strch.ToUpper() == "S") || (strch == "8"))
            {
                indx = "9";
            }
            if ((strch.ToUpper() == "T") || (strch.ToUpper() == "U") || (strch.ToUpper() == "V") || (strch.ToUpper() == "W") || (strch.ToUpper() == "X") || (strch.ToUpper() == "Y") || (strch.ToUpper() == "Z") || (strch == "9"))
            {
                indx = "10";
            }

            if (indx == "") indx = "10";

            return indx;
        }

        private void BtnFullScreen_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            this.Topmost = false;
            if (WindowState != WindowState.Maximized)
            {
                WindowState = WindowState.Maximized;
                WindowStyle = WindowStyle.None;

                btnFullScreen.Source = this.FindResource("FullScreenIn") as System.Windows.Media.ImageSource;

                this.ResizeMode = ResizeMode.NoResize;
                this.Visibility = Visibility.Collapsed;
                // this.Topmost = true;

                //// re-show the window after changing style
                this.Visibility = Visibility.Visible;
                MaxHeight = SystemParameters.VirtualScreenHeight; MaxWidth = SystemParameters.VirtualScreenWidth;
            }
            else
            {
                WindowState = WindowState.Normal;
                WindowStyle = WindowStyle.SingleBorderWindow;
                ResizeMode = ResizeMode.CanResize;

                //WindowStartupLocation = WindowStartupLocation.CenterScreen;
                Top = 0.0;
                double screenWidth = System.Windows.SystemParameters.PrimaryScreenWidth;
                double screenHeight = System.Windows.SystemParameters.PrimaryScreenHeight;
                double windowWidth = this.Width;
                double windowHeight = this.Height;
                this.Left = (screenWidth / 2) - (windowWidth / 2);
                btnFullScreen.Source = this.FindResource("FullScreenOut") as System.Windows.Media.ImageSource;

            }
        }

        private void CmbTheme_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DevExpress.Xpf.Editors.ComboBoxEdit editor = sender as DevExpress.Xpf.Editors.ComboBoxEdit;
            if (editor != null)
            {
                editor.IsPopupOpen = true;
                editor.ShowPopup();
                e.Handled = true;
            }
        }

        private void PopulateThemes()
        {
            /* DataTable dtbl = new DataTable();
             dtbl.Columns.Add("Name");

             dtbl.Rows.Add(new object[] { "Dark" });
             dtbl.Rows.Add(new object[] { "Light" });


             cmbTheme.ItemsSource = dtbl;*/
        }

        private void CmbTheme_EditValueChanged(object sender, DevExpress.Xpf.Editors.EditValueChangedEventArgs e)
        {
            /*
            SystemVariables.SelectedTheme = cmbTheme.EditValue.ToString();
            if (SystemVariables.SelectedTheme == "Dark")
            {
                ApplicationThemeHelper.ApplicationThemeName = Theme.Office2019BlackName;
                Application.Current.Resources.MergedDictionaries.Clear();
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Resources/Images.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Resources/Icons.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Resources/Fonts.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Resources/GenericStyles.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Controls/CustomButtonStyle.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Controls/ListButtonStyle.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Controls/LinkButtonStyle.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Controls/CustomTextBoxStyle.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Controls/ModalWindowStyle.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Resources/Themes/Dark/DarkTheme.xaml", UriKind.Relative)
                });
            }

            if (SystemVariables.SelectedTheme == "Light")
            {
                ApplicationThemeHelper.ApplicationThemeName = Theme.Office2019ColorfulName;
                Application.Current.Resources.MergedDictionaries.Clear();
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Resources/Images.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Resources/Icons.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Resources/Fonts.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Resources/GenericLightStyles.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Controls/CustomButtonLightStyle.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Controls/ListButtonStyle.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Controls/LinkButtonStyle.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Controls/CustomTextBoxStyle.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Controls/ModalWindowLightStyle.xaml", UriKind.Relative)
                });
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary()
                {
                    Source = new Uri("OfflineRetailV2;component/Resources/Themes/Light/LightTheme.xaml", UriKind.Relative)
                });
            }*/
        }

        private void BtnECHeader_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (pnlMenuHeader.Width > 50.0)
            {
                pnlMenuHeader.Width = 50.0;
                imghide.Visibility = Visibility.Collapsed;
                imgshow.Visibility = Visibility.Visible;
                lbShowHideH.Text = "Show";
                btnECHeader.SetValue(Canvas.LeftProperty, -15.0);
            }
            else
            {
                pnlMenuHeader.Width = 100.0;
                imghide.Visibility = Visibility.Visible;
                imgshow.Visibility = Visibility.Collapsed;
                lbShowHideH.Text = "Hide";
                btnECHeader.SetValue(Canvas.LeftProperty, -15.0);
            }
        }

        private void NavGroupExit1_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            LoginSection = LoginSection.None;
            LoginBorder.Visibility = Visibility.Collapsed;
            LoginMenuBorder.Visibility = Visibility.Visible;
        }

        public void InitializeLoginScreenAfterReset()
        {
            LoginSection = LoginSection.POS;
            LoginMenuBorder.Visibility = Visibility.Collapsed;
            LoginBorder.Visibility = Visibility.Visible;
            Dispatcher.BeginInvoke(new System.Action(() => LoadEmployees()));
            LoginGrid.Visibility = Visibility.Visible;

        }

        public bool IsUserSelected()
        {
            if (GeneralFunctions.GetRecordCount("Employee") == 0)
            {
                return true;
            }
            else
            {
                if (strSelectedUserID == "")
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }




        #region Version Update

        private bool CheckLatestVersion(bool silent)
        {
            try
            {
                bool boolResult = false;
                Cursor = Cursors.Wait;

                //string strresult = ""; string strCurrentVersion = "";

                //if (!IsNewVerionCheck)
                //{
                //    LoginMenuBorder.Visibility = Visibility.Collapsed;
                //    pnlAutoUpdate.Visibility = Visibility.Collapsed;

                //    pnlAutoUpdateCheck.Visibility = Visibility.Visible;
                //    this.Refresh();
                //}

                //long versiontxtfile = GetFtpFileSizeVersionText(new Uri(@"ftp://ftp.eweb803.discountasp.net/VersionUpdate/Retail/Version.txt"), new NetworkCredential("0141654|xeposhqcom0", "ddrN4C3YnxY&Mbt@"));
                //long msiFile = GetFtpFileSizeMsi(new Uri(@"ftp://ftp.eweb803.discountasp.net/VersionUpdate/Retail/Retail2020Setup.msi"), new NetworkCredential("0141654|xeposhqcom0", "ddrN4C3YnxY&Mbt@"));

                //if ((versiontxtfile.ToString() == "0") || (msiFile.ToString() == "0"))
                //{

                //}
                //else
                //{

                //    using (var client = new WebClient())
                //    {


                //        client.Credentials = new NetworkCredential("0141654|xeposhqcom0", "ddrN4C3YnxY&Mbt@");
                //        strresult = client.DownloadString("ftp://ftp.eweb803.discountasp.net/VersionUpdate/Retail/Version.txt");



                //    }



                //    if (strresult != "")
                //    {
                //        strCurrentVersion = GeneralFunctions.VersionInfoForUpdate();
                //        strresult = strresult.Replace(".", "");
                //        strCurrentVersion = strCurrentVersion.Replace(".", "");
                //        if (Convert.ToInt16(strCurrentVersion) < Convert.ToInt16(strresult))
                //        {
                //            _versionTimer.Stop();

                //            if (!(silent))
                //            {
                //                pnlAutoUpdateCheck.Visibility = Visibility.Collapsed;
                //                DocMessage.MsgInformation(SystemVariables.BrandName + " Application will be updated");
                //                //CustMessage.MsgInformation("PowerSource Application will be updated");


                //            }

                //            _versionTimerNet.Start();

                //            MsiSize = GetFtpFileSize(new Uri(@"ftp://ftp.eweb803.discountasp.net/VersionUpdate/Retail/Retail2020Setup.msi"), new NetworkCredential("0141654|xeposhqcom0", "ddrN4C3YnxY&Mbt@"));

                //            // MsiSize = GetFtpFileSize(new Uri(@"ftp://ftp.ennovativetechnologies.com//rajib/MyProducts/XePos%20WPF%20Retail/Retail2020Setup.msi"), new NetworkCredential("rajib", "rajib123"));



                //            booldownloadStarted = true;
                //            WebClient DownloadClient = new WebClient();
                //            DownloadClient.Credentials = new NetworkCredential("0141654|xeposhqcom0", "ddrN4C3YnxY&Mbt@");
                //            DownloadClient.DownloadProgressChanged += new DownloadProgressChangedEventHandler(DownloadClient_DownloadProgress);
                //            DownloadClient.DownloadFileCompleted += new AsyncCompletedEventHandler(DownloadClient_DownloadDataCompleted);


                //            DownloadClient.DownloadFileAsync(new Uri(@"ftp://ftp.eweb803.discountasp.net/VersionUpdate/Retail/Retail2020Setup.msi"),
                //                GeneralFunctions.DownloadPath() + "Retail2020Setup.msi");
                //            // DownloadClient.DownloadFileAsync(new Uri(@"ftp://ftp.ennovativetechnologies.com//rajib/MyProducts/XePos%20WPF%20Retail/Retail2020Setup.msi"),
                //            //GeneralFunctions.DownloadPath() + "Retail2020Setup.msi");

                //            LoginMenuBorder.Visibility = Visibility.Collapsed;
                //            pnlAutoUpdateCheck.Visibility = Visibility.Collapsed;
                //            pnlAutoUpdate.Visibility = Visibility.Visible;
                //            txtVersionUpdateCaption.Text = "Downloading Version Update ...";
                //            /*tcSearch.SelectedTabPage = tpLookup;
                //            tcSearch.Enabled = false;
                //            pnlBottom.Enabled = false;
                //            barProgress.Visible = true;
                //            lblProgress.Visible = true;
                //            lblUpdate.Visible = true;*/
                //            boolResult = true;
                //        }
                //    }


                //}
                return boolResult;
            }
            catch (Exception ex)
            {
                string xxx = ex.Message;
                DocMessage.MsgError("Can not Connect to Server");
                LoginMenuBorder.Visibility = Visibility.Visible;
                pnlAutoUpdate.Visibility = Visibility.Collapsed;
                pnlAutoUpdateCheck.Visibility = Visibility.Collapsed;
                _versionTimer.Start();
                Cursor = Cursors.Arrow;
                booldownloadCompleted = true;
                return false;
            }
            finally
            {
                Cursor = Cursors.Arrow;
            }
        }


        private long GetFtpFileSizeVersionText(Uri requestUri, NetworkCredential networkCredential)
        {

            var ftpWebRequest = GetFtpWebRequest(requestUri, networkCredential, WebRequestMethods.Ftp.GetFileSize);

            try { return ((FtpWebResponse)ftpWebRequest.GetResponse()).ContentLength; } //Incase of success it'll return the File Size.
            catch (Exception) { return default(long); } //Incase of fail it'll return default value to check it later.
        }

        private long GetFtpFileSizeMsi(Uri requestUri, NetworkCredential networkCredential)
        {

            var ftpWebRequest = GetFtpWebRequest(requestUri, networkCredential, WebRequestMethods.Ftp.GetFileSize);

            try { return ((FtpWebResponse)ftpWebRequest.GetResponse()).ContentLength; } //Incase of success it'll return the File Size.
            catch (Exception) { return default(long); } //Incase of fail it'll return default value to check it later.
        }


        private long GetFtpFileSize(Uri requestUri, NetworkCredential networkCredential)
        {
            //Create ftpWebRequest object with given options to get the File Size. 
            var ftpWebRequest = GetFtpWebRequest(requestUri, networkCredential, WebRequestMethods.Ftp.GetFileSize);

            try { return ((FtpWebResponse)ftpWebRequest.GetResponse()).ContentLength; } //Incase of success it'll return the File Size.
            catch (Exception) { return default(long); } //Incase of fail it'll return default value to check it later.
        }
        private FtpWebRequest GetFtpWebRequest(Uri requestUri, NetworkCredential networkCredential, string method = null)
        {
            var ftpWebRequest = (FtpWebRequest)WebRequest.Create(requestUri); //Create FtpWebRequest with given Request Uri.
            ftpWebRequest.Credentials = networkCredential; //Set the Credentials of current FtpWebRequest.

            if (!string.IsNullOrEmpty(method))
                ftpWebRequest.Method = method; //Set the Method of FtpWebRequest incase it has a value.
            return ftpWebRequest; //Return the configured FtpWebRequest.
        }

        private string IsUpdateAvailable()
        {
            try
            {
                string boolResult = "";
                string strresult = ""; string strCurrentVersion = "";

                //long versiontxtfile = GetFtpFileSizeVersionText(new Uri(@"ftp://ftp.eweb803.discountasp.net/VersionUpdate/Retail/Version.txt"), new NetworkCredential("0141654|xeposhqcom0", "ddrN4C3YnxY&Mbt@"));
                //long msiFile = GetFtpFileSizeMsi(new Uri(@"ftp://ftp.eweb803.discountasp.net/VersionUpdate/Retail/Retail2020Setup.msi"), new NetworkCredential("0141654|xeposhqcom0", "ddrN4C3YnxY&Mbt@"));

                //if ((versiontxtfile.ToString() == "0") || (msiFile.ToString() == "0"))
                //{

                //}
                //else
                //{
                //    using (var client = new WebClient())
                //    {
                //        //strresult = client.DownloadString("http://www.photosurfer.com/PowerSourceUpdate/version.txt");



                //        client.Credentials = new NetworkCredential("0141654|xeposhqcom0", "ddrN4C3YnxY&Mbt@");

                //        strresult = client.DownloadString("ftp://ftp.eweb803.discountasp.net/VersionUpdate/Retail/Version.txt");
                //    }

                //    if (strresult != "")
                //    {
                //        string NewVersion = strresult;
                //        strCurrentVersion = GeneralFunctions.VersionInfoForUpdate();
                //        strresult = strresult.Replace(".", "");
                //        strCurrentVersion = strCurrentVersion.Replace(".", "");
                //        if (Convert.ToInt16(strCurrentVersion) < Convert.ToInt16(strresult))
                //        {
                //            boolResult = NewVersion;
                //        }
                //    }
                //}

                return boolResult;

            }
            catch (Exception ex)
            {
                string errmsg = ex.Message;
                return "";
            }
        }


        private void DownloadClient_DownloadDataCompleted(object sender, AsyncCompletedEventArgs e)
        {
            try
            {
                pnlAutoUpdate.Visibility = Visibility.Collapsed;
                System.Diagnostics.Process.Start(GeneralFunctions.DownloadPath() + "Retail2020Setup.msi");
                booldownloadCompleted = true;
                _versionTimer.Stop();
                Close();
            }
            catch
            {
                DocMessage.MsgError("Can not Connect to Server");
                _versionTimer.Stop();
                Close();
            }

        }

        private void DownloadClient_DownloadProgress(object sender, DownloadProgressChangedEventArgs e)
        {

            Duration duration = new Duration(TimeSpan.FromSeconds(20));
            double pval = Math.Ceiling(((double)e.BytesReceived / (double)MsiSize) * 100);
            barProgress.Value = pval;
            barProgress.Refresh();
            lblProgress.Text = SizeSuffix(e.BytesReceived) + " of " + SizeSuffix(MsiSize);
        }


        private string SizeSuffix(Int64 value, int decimalPlaces = 1)
        {
            if (decimalPlaces < 0) { throw new ArgumentOutOfRangeException("decimalPlaces"); }
            if (value < 0) { return "-" + SizeSuffix(-value); }
            if (value == 0) { return string.Format("{0:n" + decimalPlaces + "} bytes", 0); }

            // mag is 0 for bytes, 1 for KB, 2, for MB, etc.
            int mag = (int)Math.Log(value, 1024);

            // 1L << (mag * 10) == 2 ^ (10 * mag) 
            // [i.e. the number of bytes in the unit corresponding to mag]
            decimal adjustedSize = (decimal)value / (1L << (mag * 10));

            // make adjustment when the value is large enough that
            // it would round up to 1000 or more
            if (Math.Round(adjustedSize, decimalPlaces) >= 1000)
            {
                mag += 1;
                adjustedSize /= 1024;
            }

            return string.Format("{0:n" + decimalPlaces + "} {1}",
                adjustedSize,
                SizeSuffixes[mag]);
        }


        private void CheckInternet()
        {

            //_versionTimerNet.Start();
            if (InternetChecker.IsConnectedToInternet())
            {

            }
            else
            {
                _versionTimerNet.Stop();
                _versionTimer.Stop();
                DocMessage.MsgError("Can not Connect to Server");
                Close();
            }
        }

        public void StopVersionTimer()
        {
            _versionTimer.Stop();
        }

        public void RestartVersionTimer()
        {
            _versionTimer.Start();
        }

        public void ShutDown()
        {
            Application.Current.Shutdown();
        }


        #endregion

        private void Window_Closing(object sender, CancelEventArgs e)
        {

        }

        private void ScrlViewer_ManipulationBoundaryFeedback(object sender, ManipulationBoundaryFeedbackEventArgs e)
        {
            e.Handled = true;
        }

        #region New design - Select Employee screen

        private DateTime _supportPopupClosedAt = DateTime.MinValue;

        private void btnModule_T_Click(object sender, RoutedEventArgs e)
        {
            // StaysOpen=False closes the popup on the same click that hits this button; don't reopen it.
            if ((DateTime.Now - _supportPopupClosedAt).TotalMilliseconds < 300) return;
            // Right-align the popup with the header navigation (as in the design).
            popupTooltip.HorizontalOffset = pnlLoginNav.ActualWidth * _loginScale - popupTooltip.Width + 8;
            popupTooltip.IsOpen = !popupTooltip.IsOpen;
        }

        private void PopupTooltip_Opened(object sender, EventArgs e)
        {
            btnModule_T.Tag = "Active";
        }

        private void PopupTooltip_Closed(object sender, EventArgs e)
        {
            btnModule_T.Tag = null;
            _supportPopupClosedAt = DateTime.Now;
        }

        /// <summary>
        /// Code across the app returns to the login screen by making the old module menu (LoginMenuBorder)
        /// visible. The new design has no separate menu, so redirect to the Select Employee screen.
        /// </summary>
        private void LoginMenuBorder_VisibilityChanged(object sender, EventArgs e)
        {
            if (LoginMenuBorder.Visibility != Visibility.Visible) return;
            LoginMenuBorder.Visibility = Visibility.Collapsed;
            // Callers go on to hide LoginBorder, so wait for them to finish, but run before the next paint
            // (Normal is above Render): otherwise the bare LoginGrid backdrop flashes before the login screen.
            Dispatcher.BeginInvoke(new System.Action(ShowLoginHome), DispatcherPriority.Normal);
        }

        /// <summary>Shows Select Employee with the default section (Ordering, or Admin when POS is not registered).</summary>
        private bool _loginHomeShown;

        public void ShowLoginHome()
        {
            if (LoginGrid.Visibility != Visibility.Visible) return;   // a module is open
            _loginHomeShown = true;
            LoginMenuBorder.Visibility = Visibility.Collapsed;
            popupTooltip.IsOpen = false;
            KeyPadPasswordControl.ShowHeader = false;   // the pad shows its own centred title
            SetClockMode(false);
            UpdateLoginInfo();

            RadioButton target = rbNavOrdering.Visibility == Visibility.Visible ? rbNavOrdering : rbNavAdmin;
            if (target.IsChecked == true)
                ActivateNavSection(target);
            else
                target.IsChecked = true;   // fires Checked -> ActivateNavSection
        }

        private void ActivateNavSection(RadioButton rb)
        {
            SetClockMode(false);
            if (rb == rbNavAdmin) AdminButton_Click(rb, null);
            else if (rb == rbNavRegister) CashOutButton_Click(rb, null);
            else PointOfSaleButton_Click(rb, null);
        }

        private void RbNavAdmin_Checked(object sender, RoutedEventArgs e) { ActivateNavSection(rbNavAdmin); }
        private void RbNavOrdering_Checked(object sender, RoutedEventArgs e) { ActivateNavSection(rbNavOrdering); }
        private void RbNavRegister_Checked(object sender, RoutedEventArgs e) { ActivateNavSection(rbNavRegister); }

        // Header "Exit" (new design): the open screen registers what Exit should do, e.g. Manage Register.
        private System.Action _headerExitAction;

        public void SetHeaderExit(System.Action action)
        {
            _headerExitAction = action;
            if (btnHeaderExit != null) btnHeaderExit.Visibility = action != null ? Visibility.Visible : Visibility.Collapsed;
        }

        private void BtnHeaderExit_Click(object sender, RoutedEventArgs e)
        {
            var a = _headerExitAction;
            if (a != null) a();
        }

        private void BtnSalesSnapshotLink_Click(object sender, RoutedEventArgs e)
        {
            rbNavAdmin.IsChecked = rbNavOrdering.IsChecked = rbNavRegister.IsChecked = false;
            SalesSnapShotButton_Click(sender, e);
        }

        /// <summary>Clock In / Start Break / Clock Out tiles: tap one, then enter the passcode. Tapping it again cancels.</summary>
        private void BtnClockAction_Click(object sender, RoutedEventArgs e)
        {
            Button tile = sender as Button;
            bool cancel = tile != null && (tile.Tag as string) == "selected";
            SetClockMode(!cancel, tile);
        }

        /// <summary>Opens Attendance for the selected employee; a wrong passcode keeps the tile selected for another try.</summary>
        private void ClockLogin()
        {
            LoginSection previous = LoginSection;
            ClockButton_ClickKeepSelection();
            if (TryLogin()) SetClockMode(false);
            else LoginSection = previous;
        }

        /// <summary>Same as ClockButton_Click but keeps the selected employee and passcode.</summary>
        private void ClockButton_ClickKeepSelection()
        {
            if (POSControl == null)
            {
                POSControl = new UserControls.POSControl();
                POSControl.Name = "POSControl";
                ControlsGrid.Children.Add(POSControl);
                POSControl.Visibility = Visibility.Collapsed;
            }
            POSControl.blInitAutoSignOutAfterTender = false;
            LoginSection = LoginSection.ClickInClockOut_Employee;
        }

        /// <summary>Keypad menu key: Sales Snapshot (no top-bar slot in the design) and Clear.</summary>
        private void KeyPadPasswordControl_MenuRequested(object sender, EventArgs e)
        {
            ContextMenu menu = new ContextMenu();
            MenuItem snapshot = new MenuItem { Header = Properties.Resources.SalesSnapShot };
            snapshot.Click += (s, a) =>
            {
                rbNavAdmin.IsChecked = rbNavOrdering.IsChecked = rbNavRegister.IsChecked = false;
                SalesSnapShotButton_Click(s, a);
            };
            MenuItem clear = new MenuItem { Header = "Clear" };
            clear.Click += (s, a) => KeyPadPasswordControl.ClearPassCode();
            menu.Items.Add(snapshot);
            menu.Items.Add(clear);
            menu.PlacementTarget = sender as UIElement;
            menu.Placement = System.Windows.Controls.Primitives.PlacementMode.Top;
            menu.IsOpen = true;
        }

        private const double EmpCardStep = 222;   // card 206 + 16 gap
        private int _empCols = 4;                 // cards per row: 4 on wide screens, 3 on 4:3
        private int EmpPageSize { get { return _empCols * 2; } }
        private double EmpPageWidth { get { return _empCols * EmpCardStep; } }

        private const double DesignCanvasHeight = 941;   // XeposDesign login frame is 1672 x 941 (header included)
        private const double DesignCanvasMinWidth = 1440; // 3 cards per row + passcode pad (4:3 screens)
        private const double DesignCanvasWideWidth = 1640; // room for 4 cards per row
        private double _loginScale = 1.0;

        /// <summary>
        /// Keeps the Select Employee layout identical to the PDF at any resolution: the canvas is laid out
        /// at 1024 x 712 and scaled to the available height; its width stretches so the keypad card stays
        /// on the right edge on wide screens.
        /// </summary>
        /// <summary>
        /// The window's height is locked to the screen height measured at start-up; when the resolution changes
        /// (e.g. 1920x1080 -> 1024x768) re-measure so the window, and the login/POS layouts, fit the new screen.
        /// </summary>
        private void NdDisplaySettingsChanged(object sender, EventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    bool fullScreen = WindowStyle == WindowStyle.None;
                    MinHeight = 0;
                    MaxHeight = fullScreen ? SystemParameters.VirtualScreenHeight : SystemParameters.MaximizedPrimaryScreenHeight;
                    MaxWidth = fullScreen ? SystemParameters.VirtualScreenWidth : double.PositiveInfinity;
                    if (!fullScreen) MinHeight = SystemParameters.MaximizedPrimaryScreenHeight;
                    if (WindowState == WindowState.Maximized)
                    {
                        // re-maximise so Windows sizes the window to the new screen
                        WindowState = WindowState.Normal;
                        WindowState = WindowState.Maximized;
                    }
                    else
                    {
                        Width = Math.Min(Width, SystemParameters.PrimaryScreenWidth);
                        Left = Math.Max(0, (SystemParameters.PrimaryScreenWidth - Width) / 2);
                        Top = 0;
                    }
                    LoginBorder_SizeChanged(LoginBorder, null);
                }
                catch { }
            }), System.Windows.Threading.DispatcherPriority.Background);
        }

        private void LoginBorder_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            double h = LoginBorder.ActualHeight, w = LoginBorder.ActualWidth;
            if (h < 1 || w < 1) return;
            // Never lay the login out past the screen's edge: if the window is taller/wider than the display
            // (e.g. the resolution was lowered to 1024x768 while the app was open) fit to the part that is visible.
            try
            {
                var src = PresentationSource.FromVisual(LoginBorder);
                if (src != null && src.CompositionTarget != null)
                {
                    System.Windows.Point tl = src.CompositionTarget.TransformFromDevice.Transform(LoginBorder.PointToScreen(new System.Windows.Point(0, 0)));
                    double visH = SystemParameters.PrimaryScreenHeight - tl.Y, visW = SystemParameters.PrimaryScreenWidth - tl.X;
                    if (visH > 300 && visH < h) h = visH;
                    if (visW > 400 && visW < w) w = visW;
                }
            }
            catch { }
            double s = h / DesignCanvasHeight;
            if (w / s < DesignCanvasMinWidth) s = w / DesignCanvasMinWidth;   // narrower screens (4:3): fit the width
            _loginScale = s;
            LoginCanvas.LayoutTransform = new System.Windows.Media.ScaleTransform(s, s);
            LoginCanvas.Width = w / s;
            LoginCanvas.Height = Math.Max(DesignCanvasHeight, h / s);
            SetEmpColumns(LoginCanvas.Width >= DesignCanvasWideWidth ? 4 : 3);
            // taller screens (4:3): centre the welcome copy, employees and passcode pad between header and footer
            var shift = new System.Windows.Media.TranslateTransform(0, Math.Round((LoginCanvas.Height - DesignCanvasHeight) / 2));
            pnlLoginWelcome.RenderTransform = shift;
            pnllogininfo.RenderTransform = shift;
            pnlLoginEmployees.RenderTransform = shift;
            pnlLoginPad.RenderTransform = shift;
            LoginCanvas.HorizontalAlignment = HorizontalAlignment.Left;
            LoginCanvas.VerticalAlignment = VerticalAlignment.Top;
        }

        // ===================== View all / Find your profile =====================
        private class EmpDirEntry
        {
            public string Id;
            public string Name;
            public string Initials;
            public bool ClockedIn;
        }

        private readonly List<EmpDirEntry> _empDirectory = new List<EmpDirEntry>();

        private void BtnEmpViewAll_Click(object sender, RoutedEventArgs e)
        {
            txtFindProfile.Text = "";
            FillFindProfileList();
            pnlFindProfile.Visibility = Visibility.Visible;
            Dispatcher.BeginInvoke(new System.Action(() => txtFindProfile.Focus()), DispatcherPriority.Input);
        }

        private void CloseFindProfile()
        {
            pnlFindProfile.Visibility = Visibility.Collapsed;
        }

        private void BtnFindProfileClose_Click(object sender, RoutedEventArgs e) { CloseFindProfile(); }

        // a click on the dimmed background closes the dialog; clicks on the card itself do not
        private void PnlFindProfile_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) { CloseFindProfile(); }
        private void FindProfileCard_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) { e.Handled = true; }

        private void TxtFindProfile_TextChanged(object sender, TextChangedEventArgs e) { FillFindProfileList(); }
        private void BtnFindProfileSearch_Click(object sender, RoutedEventArgs e) { FillFindProfileList(); txtFindProfile.Focus(); }

        /// <summary>Employee cards (initials, name, clocked in / out) matching the search text.</summary>
        private void FillFindProfileList()
        {
            if (pnlFindProfileList == null) return;
            pnlFindProfileList.Children.Clear();
            string q = (txtFindProfile.Text ?? "").Trim();
            var navy = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFromString("#0B1F4D");
            var grey = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFromString("#6B7389");
            var semi = TryFindResource("ND.Font.SemiBold") as System.Windows.Media.FontFamily;
            var bold = TryFindResource("ND.Font.Bold") as System.Windows.Media.FontFamily;
            var reg = TryFindResource("ND.Font.Regular") as System.Windows.Media.FontFamily;
            int count = 0;
            foreach (var emp in _empDirectory)
            {
                if (q.Length > 0 && (emp.Name ?? "").IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0) continue;
                count++;
                string ini = (emp.Initials ?? "").Trim();
                if (ini.Length == 0 && !string.IsNullOrEmpty(emp.Name)) ini = emp.Name.Substring(0, Math.Min(2, emp.Name.Length));
                ini = ini.Length > 2 ? ini.Substring(0, 2).ToUpper() : ini.ToUpper();
                bool selected = emp.Id == strSelectedUserID;

                var row = new Grid();
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                var avatar = new Border
                {
                    Width = 48, Height = 48, CornerRadius = new CornerRadius(24), Margin = new Thickness(0, 0, 14, 0),
                    Background = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFromString("#E6ECF6"),
                    Child = new TextBlock { Text = ini, FontFamily = bold, FontSize = 15, Foreground = navy, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }
                };
                row.Children.Add(avatar);
                var info = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                info.Children.Add(new TextBlock { Text = emp.Name, FontFamily = semi, FontSize = 18, Foreground = navy, TextTrimming = TextTrimming.CharacterEllipsis });
                var status = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 3, 0, 0) };
                status.Children.Add(new System.Windows.Shapes.Ellipse
                {
                    Width = 8, Height = 8, Margin = new Thickness(0, 0, 7, 0), VerticalAlignment = VerticalAlignment.Center,
                    Fill = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFromString(emp.ClockedIn ? "#22C55E" : "#9AA3B5")
                });
                status.Children.Add(new TextBlock { Text = emp.ClockedIn ? "Clocked in" : "Clocked out", FontFamily = reg, FontSize = 14, Foreground = grey });
                info.Children.Add(status);
                Grid.SetColumn(info, 1);
                row.Children.Add(info);

                var card = new Border
                {
                    Margin = new Thickness(6), Padding = new Thickness(16, 14, 16, 14), CornerRadius = new CornerRadius(14), Cursor = Cursors.Hand,
                    Background = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFromString(selected ? "#EAF2FD" : "#FFFFFF"),
                    BorderBrush = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFromString(selected ? "#1E6FD9" : "#E3E9F2"),
                    BorderThickness = new Thickness(selected ? 1.5 : 1), Child = row, Tag = emp.Id, ToolTip = emp.Name
                };
                card.MouseEnter += (s, e) => { if (!selected) card.Background = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFromString("#F5F8FD"); };
                card.MouseLeave += (s, e) => { if (!selected) card.Background = System.Windows.Media.Brushes.White; };
                card.MouseLeftButtonUp += FindProfileEmployee_Click;
                pnlFindProfileList.Children.Add(card);
            }
            txtFindProfileCount.Text = count + (count == 1 ? " result" : " results");
            txtFindProfileNone.Visibility = count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>Pick an employee in the dialog: select them exactly as a tap on their card would, and bring their page into view.</summary>
        private void FindProfileEmployee_Click(object sender, MouseButtonEventArgs e)
        {
            var fe = sender as FrameworkElement;
            if (fe == null || fe.Tag == null) return;
            string id = fe.Tag.ToString();
            e.Handled = true;
            CloseFindProfile();
            int index = _empDirectory.FindIndex(x => x.Id == id);
            if (index >= 0) ScrollViewerEmp.ScrollToHorizontalOffset((index / EmpPageSize) * EmpPageWidth);
            ButtonEmpId_Click(new FrameworkElement { Tag = id }, new RoutedEventArgs());
        }

        private void BtnEmpPrev_Click(object sender, RoutedEventArgs e)
        {
            ScrollViewerEmp.ScrollToHorizontalOffset(Math.Max(0, ScrollViewerEmp.HorizontalOffset - EmpPageWidth));
        }

        private void BtnEmpNext_Click(object sender, RoutedEventArgs e)
        {
            ScrollViewerEmp.ScrollToHorizontalOffset(Math.Min(ScrollViewerEmp.ScrollableWidth, ScrollViewerEmp.HorizontalOffset + EmpPageWidth));
        }

        private void ScrollViewerEmp_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            UpdateEmpArrows();
        }

        private void UpdateEmpArrows()
        {
            if (btnEmpPrev == null || ScrollViewerEmp == null) return;
            btnEmpPrev.IsEnabled = ScrollViewerEmp.HorizontalOffset > 0.5;
            btnEmpNext.IsEnabled = ScrollViewerEmp.HorizontalOffset < ScrollViewerEmp.ScrollableWidth - 0.5;
            // "Select employee (N)" badge and "Showing a-b of N employees"
            int total = _empDirectory.Count;
            if (txtEmpCount != null) txtEmpCount.Text = total.ToString();
            if (txtEmpShowing != null)
            {
                int page = (int)Math.Round(ScrollViewerEmp.HorizontalOffset / EmpPageWidth);
                int from = Math.Min(total, page * EmpPageSize + 1), to = Math.Min(total, (page + 1) * EmpPageSize);
                txtEmpShowing.Text = total == 0 ? "" : "Showing " + from + "\u2013" + to + " of " + total + (total == 1 ? " employee" : " employees");
            }
        }

        #endregion

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://xepos.co.uk/livesupport/",
                UseShellExecute = true
            });
        }
    }

    public class InternetChecker
    {
        [System.Runtime.InteropServices.DllImport("wininet.dll")]
        private extern static bool InternetGetConnectedState(out int Description, int ReservedValue);

        //Creating a function that uses the API function...
        public static bool IsConnectedToInternet()
        {
            int Desc;
            return InternetGetConnectedState(out Desc, 0);
        }

    }
}