using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using SadrApp.Data;
using SadrApp.Infrastructure;
using SadrApp.Views.Controls;
using SadrApp.Views.Pages;

namespace SadrApp.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        MnuPreInvoices.Click += (_, _) => OpenTab(new InvoiceListPage(InvoiceTypeConsts.PreInvoice), "پیش‌فاکتورها");
        MnuSellInvoices.Click += (_, _) => OpenTab(new InvoiceListPage(InvoiceTypeConsts.Sell), "فاکتورهای فروش");
        MnuBuyInvoices.Click += (_, _) => OpenTab(new InvoiceListPage(InvoiceTypeConsts.Buy), "فاکتورهای خرید");
        MnuAllInvoices.Click += (_, _) => OpenTab(new InvoiceListPage(null), "همه فاکتورها");
        MnuAccountGroups.Click += (_, _) => OpenTab(new AccountingPage(AccountingPage.Level.Groups, "گروه‌های حساب"), "گروه‌های حساب");
        MnuGeneralAccounts.Click += (_, _) => OpenTab(new AccountingPage(AccountingPage.Level.Generals, "حساب‌های کل"), "حساب‌های کل");
        MnuSubSidiaryAccounts.Click += (_, _) => OpenTab(new AccountingPage(AccountingPage.Level.Subsidiaries, "حساب‌های معین"), "حساب‌های معین");
        MnuDetailAccounts.Click += (_, _) => OpenTab(new AccountingPage(AccountingPage.Level.Details, "حساب‌های تفصیلی"), "حساب‌های تفصیلی");
        MnuProductCategories.Click += (_, _) => OpenTab(new CategoryTreePage(true, "مدیریت دسته‌بندی کالا"), "دسته‌بندی کالا");
        MnuProducts.Click += (_, _) => OpenTab(new ProductListPage(), "کالاها");
        MnuWarehouseTransfers.Click += (_, _) => OpenTab(new WarehouseTransfersPage(), "حواله‌های انبار");
        MnuWarehouseStockReport.Click += (_, _) => OpenTab(new WarehouseStockReportPage(), "گزارش موجودی انبار");
        MnuBrands.Click += (_, _) => OpenTab(new SimpleListPage(SimpleListPage.Kind.Brands, "برندها"), "برندها");
        MnuUnits.Click += (_, _) => OpenTab(new SimpleListPage(SimpleListPage.Kind.Units, "واحدهای شمارش"), "واحدهای شمارش");
        MnuAttributes.Click += (_, _) => OpenTab(new SimpleListPage(SimpleListPage.Kind.Attributes, "ویژگی‌های کالا"), "ویژگی‌های کالا");
        MnuProjectCategories.Click += (_, _) => OpenTab(new CategoryTreePage(false, "مدیریت دسته‌بندی پروژه"), "دسته‌بندی پروژه");
        MnuProjects.Click += (_, _) => OpenTab(new ProjectListPage(), "پروژه‌ها");
        MnuTasks.Click += (_, _) => OpenTasksForProject(null);
        MnuPeople.Click += (_, _) => OpenTab(new PeopleListPage(), "اشخاص");
        MnuCompanies.Click += (_, _) => OpenTab(new CompanyListPage(), "شرکت‌ها");
        MnuCustomersProviders.Click += (_, _) => OpenTab(new SimpleListPage(SimpleListPage.Kind.CustomersProviders, "مشتریان و تأمین‌کنندگان"), "مشتریان و تأمین‌کنندگان");
        MnuUsers.Click += (_, _) => OpenTab(new UserListPage(), "کاربران برنامه");
        MnuBanks.Click += (_, _) => OpenTab(new SimpleListPage(SimpleListPage.Kind.Banks, "بانک‌ها"), "بانک‌ها");
        MnuBankBranches.Click += (_, _) => OpenTab(new BankPage(), "شعب بانک‌ها");
        MnuBankAccounts.Click += (_, _) => OpenBankAccounts();
        MnuCheques.Click += (_, _) => OpenTab(new ChequesPage(), "مدیریت چک‌ها");
        MnuChequeDashboard.Click += (_, _) => OpenTab(new ChequeDashboardPage(), "سررسید چک‌ها");
        MnuBankTransactions.Click += (_, _) => OpenTab(new BankTransactionsPage(), "دفتر تراکنش‌های بانکی");
        MnuWarehouses.Click += (_, _) => OpenTab(new SimpleListPage(SimpleListPage.Kind.Warehouses, "انبارها"), "انبارها");
        MnuCurrencies.Click += (_, _) => OpenTab(new SimpleListPage(SimpleListPage.Kind.Currencies, "واحدهای پول"), "واحدهای پول");
        MnuRoles.Click += (_, _) => OpenTab(new SimpleListPage(SimpleListPage.Kind.Roles, "نقش‌ها"), "نقش‌ها");
        MnuCashes.Click += (_, _) => OpenTab(new CashesPage(), "صندوق‌ها");
        MnuMoneyTransactions.Click += (_, _) => OpenTab(new AccountTransactionsPage(), "تراکنش‌های مالی");
        MnuBalancesDashboard.Click += (_, _) => OpenTab(new BalancesDashboardPage(), "موجودی صندوق‌ها و بانک");

        // Role-based visibility: invoices for sales people, warehouse transfers for
        // warehouse keepers. Admin (CanRegisterInvoices/CanManageWarehouse both true)
        // and existing plain "User" accounts see everything as before.
        MnuSellInvoices.Visibility = MnuBuyInvoices.Visibility = MnuPreInvoices.Visibility
            = MnuAllInvoices.Visibility = UserSession.CanRegisterInvoices
                ? Visibility.Visible : Visibility.Collapsed;
        MnuWarehouseTransfers.Visibility = MnuWarehouseStockReport.Visibility = UserSession.CanManageWarehouse
            ? Visibility.Visible : Visibility.Collapsed;
        QAInvoice.Visibility = UserSession.CanRegisterInvoices
            ? Visibility.Visible : Visibility.Collapsed;
        QAWarehouse.Visibility = UserSession.CanManageWarehouse
            ? Visibility.Visible : Visibility.Collapsed;

        // Quick access toolbar
        QAInvoice.Click += (_, _) => OpenByKey("sell");
        QAMoney.Click += (_, _) => OpenByKey("money");
        QAChequeDue.Click += (_, _) => OpenByKey("chequedue");
        QAWarehouse.Click += (_, _) => OpenByKey("warehouse");
        QAProducts.Click += (_, _) => OpenByKey("products");
        QAPeople.Click += (_, _) => OpenByKey("people");
        QATasks.Click += (_, _) => OpenByKey("tasks");
        QAHelp.Click += (_, _) => OpenByKey("help");

        // Help menu
        MnuHome.Click += (_, _) => OpenByKey("home");
        MnuHelpFull.Click += (_, _) => OpenByKey("help");
        MnuHelpStart.Click += (_, _) => OpenByKey("quickstart");
        MnuHelpShortcuts.Click += (_, _) => OpenByKey("shortcuts");
        MnuHelpAbout.Click += (_, _) => OpenByKey("about");
        MnuConnection.Click += (_, _) => ShowConnectionSettings();
        MnuAppSettings.Click += (_, _) => OpenTab(new SettingsPage(), "تنظیمات برنامه");
        MnuBackup.Click += (_, _) => new BackupWindow { Owner = this }.ShowDialog();
        MnuPrintSettings.Click += (_, _) => new SadrApp.Views.PrintSettingsWindow { Owner = this }.ShowDialog();
        MnuFontSettings.Click += (_, _) => new FontSettingsWindow { Owner = this }.ShowDialog();
        MnuDbUpgrade.Click += (_, _) => RunDbUpgrade();
        MnuExit.Click += (_, _) => Close();
        Loaded += (_, _) =>
        {
            ShowConnectionSummary();
            // Apply the saved fonts to this window's menu bar (styles were already applied at startup).
            FontSettingsService.ApplyToMenu(MainMenu);
            ShowUserSummary();
            OpenByKey("home");
        };
    }

    private void ShowUserSummary()
    {
        var role = UserSession.Role switch
        {
            "Admin" => "مدیر سیستم",
            "Sales" => "فروشنده",
            "Warehouse" => "انباردار",
            "User" => "کاربر عادی",
            string s when !string.IsNullOrWhiteSpace(s) => s,
            _ => "کاربر"
        };
        UserText.Text = $"👤 {UserSession.Username} ({role}) • 📅 {PersianDate.Today}";
    }

    /// <summary>Opens a page/help target by a short stable key (used by the home page, quick access and shortcuts).</summary>
    private void OpenByKey(string key)
    {
        switch (key)
        {
            case "home": OpenTab(new WelcomePage(OpenByKey), "خانه"); break;
            case "sell": OpenTab(new InvoiceListPage(InvoiceTypeConsts.Sell), "فاکتورهای فروش"); break;
            case "money": OpenTab(new AccountTransactionsPage(), "تراکنش‌های مالی"); break;
            case "balances": OpenTab(new BalancesDashboardPage(), "موجودی صندوق‌ها و بانک"); break;
            case "chequedue": OpenTab(new ChequeDashboardPage(), "سررسید چک‌ها"); break;
            case "cheques": OpenTab(new ChequesPage(), "مدیریت چک‌ها"); break;
            case "warehouse": OpenTab(new WarehouseTransfersPage(), "حواله‌های انبار"); break;
            case "stockreport": OpenTab(new WarehouseStockReportPage(), "گزارش موجودی انبار"); break;
            case "products": OpenTab(new ProductListPage(), "کالاها"); break;
            case "people": OpenTab(new PeopleListPage(), "اشخاص"); break;
            case "projects": OpenTab(new ProjectListPage(), "پروژه‌ها"); break;
            case "tasks": OpenTasksForProject(null); break;
            case "settings": OpenTab(new SettingsPage(), "تنظیمات برنامه"); break;
            case "help": HelpService.ShowHelp(this); break;
            case "quickstart": HelpService.ShowHelp(this, HelpService.QuickStart); break;
            case "shortcuts": HelpService.ShowHelp(this, HelpService.Shortcuts); break;
            case "about": HelpService.ShowHelp(this, HelpService.About); break;
        }
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        var mods = Keyboard.Modifiers;
        var ctrl = mods == ModifierKeys.Control;
        var ctrlShift = mods == (ModifierKeys.Control | ModifierKeys.Shift);

        if (e.Key == Key.F1) { OpenByKey("help"); e.Handled = true; return; }

        if (ctrlShift)
        {
            switch (e.Key)
            {
                case Key.I: OpenByKey("sell"); e.Handled = true; return;
                case Key.T: OpenByKey("money"); e.Handled = true; return;
                case Key.B: OpenByKey("balances"); e.Handled = true; return;
                case Key.C: OpenByKey("cheques"); e.Handled = true; return;
                case Key.D: OpenByKey("chequedue"); e.Handled = true; return;
                case Key.W: OpenByKey("warehouse"); e.Handled = true; return;
                case Key.R: OpenByKey("stockreport"); e.Handled = true; return;
                case Key.K: OpenByKey("products"); e.Handled = true; return;
                case Key.P: OpenByKey("people"); e.Handled = true; return;
                case Key.J: OpenByKey("projects"); e.Handled = true; return;
                case Key.M: OpenByKey("tasks"); e.Handled = true; return;
            }
        }
        if (ctrl && e.Key == Key.OemComma) { OpenByKey("settings"); e.Handled = true; return; }

        var list = ActiveListControl();
        if (list is null) return;

        if (ctrl && e.Key == Key.N) { list.TriggerNew(); e.Handled = true; }
        else if (e.Key == Key.F2 || (ctrl && e.Key == Key.E)) { list.TriggerEdit(); e.Handled = true; }
        else if (e.Key == Key.F5) { list.TriggerRefresh(); e.Handled = true; }
        else if (ctrl && e.Key == Key.F) { list.FocusSearch(); e.Handled = true; }
        else if (ctrl && e.Key == Key.P) { if (list.HasPrintButton) { list.TriggerPrint(); e.Handled = true; } }
        else if (e.Key == Key.Delete && mods == ModifierKeys.None && !IsTextInputFocused()) { list.TriggerDelete(); e.Handled = true; }
        else if (e.Key == Key.Escape && mods == ModifierKeys.None && list.SearchTextLength > 0) { list.ClearSearch(); e.Handled = true; }
    }

    private static bool IsTextInputFocused() =>
        Keyboard.FocusedElement is TextBoxBase or PasswordBox or ComboBox;

    private ListTableControl? ActiveListControl()
    {
        if (Tabs.SelectedItem is not TabItem { Content: DependencyObject root }) return null;
        return FindVisualChild<ListTableControl>(root);
    }

    private static T? FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
    {
        int count;
        try { count = VisualTreeHelper.GetChildrenCount(parent); }
        catch { return null; }
        for (int i = 0; i < count; i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T match) return match;
            var found = FindVisualChild<T>(child);
            if (found is not null) return found;
        }
        return null;
    }

    /// <summary>Opens (or re-selects) the bank-accounts management tab.</summary>
    public void OpenBankAccounts() => OpenTab(new BankAccountsPage(), "حساب‌های بانکی");

    /// <summary>Opens (or re-selects) the tasks tab, optionally filtered to one project.</summary>
    public void OpenTasksForProject(int? projectId)
    {
        var title = projectId is int pid ? $"وظایف پروژه #{pid}" : "وظایف پروژه‌ها";
        foreach (TabItem existing in Tabs.Items)
        {
            if ((string)existing.Tag == title) { existing.IsSelected = true; return; }
        }
        OpenTab(new TaskListPage(projectId), title);
    }

    private void OpenTab(UserControl page, string title)
    {
        foreach (TabItem existing in Tabs.Items)
        {
            if ((string)existing.Tag == title)
            {
                existing.Content = page;
                existing.IsSelected = true;
                return;
            }
        }
        var tab = new TabItem { Content = page, Tag = title };
        tab.Header = MakeTabHeader(title, tab);
        Tabs.Items.Add(tab);
        tab.IsSelected = true;
    }

    private object MakeTabHeader(string title, TabItem owner)
    {
        var panel = new StackPanel { Orientation = Orientation.Horizontal };
        panel.Children.Add(new TextBlock { Text = title, VerticalAlignment = VerticalAlignment.Center });
        var close = new Button
        {
            Content = "✕",
            Background = System.Windows.Media.Brushes.Transparent,
            BorderThickness = new Thickness(0),
            Margin = new Thickness(8, 0, 0, 0),
            Cursor = System.Windows.Input.Cursors.Hand,
            FontWeight = FontWeights.Bold,
            Foreground = System.Windows.Media.Brushes.Gray
        };
        close.Click += (_, _) => Tabs.Items.Remove(owner);
        panel.Children.Add(close);
        return panel;
    }

    /// <summary>
    /// Runs the schema upgrade (same idempotent routine as startup) and reports the result.
    /// Existing data is never touched: only missing tables/columns/indexes are added.
    /// </summary>
    private void RunDbUpgrade()
    {
        var answer = MessageBox.Show(this,
            "ساختار پایگاه داده با نسخهٔ جدید برنامه هماهنگ می‌شود.\n" +
            "هیچ داده‌ای حذف یا تغییر نمی‌کند؛ فقط جدول‌ها و ستون‌های جدید ساخته می‌شوند.\n\n" +
            "توصیه: قبل از ادامه یک نسخهٔ پشتیبان بگیرید. ادامه می‌دهید؟",
            "بروزرسانی پایگاه داده", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes) return;

        try
        {
            DbBootstrapper.EnsureDatabase();
            MessageBox.Show(this,
                "ساختار پایگاه داده بروزرسانی شد.\n\n" +
                $"پایگاه داده: {DbBootstrapper.DatabaseName}\n" +
                "برای استفاده از امکانات جدید، صفحه‌ها را ببندید و دوباره باز کنید.",
                "انجام شد", MessageBoxButton.OK, MessageBoxImage.Information);
            StatusText.Text = "ساختار پایگاه داده بروزرسانی شد — " + DateTime.Now.ToString("yyyy/MM/dd HH:mm");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "بروزرسانی ناموفق بود:\n" + ex.Message,
                "خطا", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ShowConnectionSettings()
    {
        var dlg = new ConnectionSettingsWindow { Owner = this };
        if (dlg.ShowDialog() == true)
        {
            ShowConnectionSummary();
            StatusText.Text = "اتصال به‌روزرسانی شد — صفحه‌ها را بازخوانی کنید.";
        }
    }

    private void ShowConnectionSummary()
    {
        try
        {
            var cs = Database.ConnectionString;
            var parts = cs.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var server = parts.FirstOrDefault(p => p.StartsWith("Data Source", StringComparison.OrdinalIgnoreCase));
            var db = parts.FirstOrDefault(p => p.StartsWith("Initial Catalog", StringComparison.OrdinalIgnoreCase));
            var auth = cs.Contains("Integrated Security", StringComparison.OrdinalIgnoreCase) ? "Windows Auth" : "SQL Auth";
            ConnText.Text = $"سرور: {server?["Data Source=".Length..]} | پایگاه داده: {db?["Initial Catalog=".Length..]} | {auth} | فایل: Connection.dat";
        }
        catch
        {
            ConnText.Text = "رشته اتصال معتبر نیست — از منوی سیستم تنظیمات را ویرایش کنید.";
        }
    }
}
