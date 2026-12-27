using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using SadrApp.Data;
using SadrApp.Infrastructure;

namespace SadrApp.Views.Pages;

/// <summary>Start page: greeting, live counts, quick action cards, shortcut tips and help links.</summary>
public partial class WelcomePage : UserControl
{
    private readonly Action<string> _navigate;
    private bool _statsLoaded;

    public WelcomePage(Action<string> navigate)
    {
        InitializeComponent();
        _navigate = navigate;

        var user = UserSession.Username ?? "کاربر";
        TxtWelcome.Text = $"خوش آمدید، {user} 👋";
        TxtSub.Text = $"{RoleLabel(UserSession.Role)} • امروز {PersianDate.Today} — برای شروع یک گزینه را انتخاب کنید یا از منوها استفاده کنید.";

        BtnSell.Click += (_, _) => _navigate("sell");
        BtnMoney.Click += (_, _) => _navigate("money");
        BtnChequeDue.Click += (_, _) => _navigate("chequedue");
        BtnWarehouse.Click += (_, _) => _navigate("warehouse");
        BtnProducts.Click += (_, _) => _navigate("products");
        BtnPeople.Click += (_, _) => _navigate("people");
        BtnTasks.Click += (_, _) => _navigate("tasks");
        BtnSettings.Click += (_, _) => _navigate("settings");
        BtnHelp.Click += (_, _) => _navigate("help");
        BtnQuickStart.Click += (_, _) => _navigate("quickstart");
        BtnAllShortcuts.Click += (_, _) => _navigate("shortcuts");
        BtnOpenHelpCard.Click += (_, _) => _navigate("help");

        Loaded += async (_, _) =>
        {
            if (_statsLoaded) return;
            _statsLoaded = true;
            await LoadStatsAsync();
        };
    }

    private static string RoleLabel(string? role) => role switch
    {
        "Admin" => "مدیر سیستم",
        "Sales" => "فروشنده",
        "Warehouse" => "انباردار",
        "User" => "کاربر عادی",
        string s when !string.IsNullOrWhiteSpace(s) => s,
        _ => "کاربر"
    };

    private async Task LoadStatsAsync()
    {
        try
        {
            await using var db = SadrDb.New();
            var products = await db.Products.CountAsync(x => !x.Deleted);
            var invoices = await db.Invoices.CountAsync(x => !x.Deleted);
            var openTasks = await db.ProjectTasks.CountAsync(x =>
                !x.Deleted && x.Status != TaskStatusConsts.Done && x.Status != TaskStatusConsts.Failed);
            var parties = await db.CustomersProviders.CountAsync(x => !x.Deleted);

            TxtStatProducts.Text = products.ToString("N0");
            TxtStatInvoices.Text = invoices.ToString("N0");
            TxtStatTasks.Text = openTasks.ToString("N0");
            TxtStatParties.Text = parties.ToString("N0");
        }
        catch
        {
            // The dashboard is informational; a database hiccup must not break the page.
            TxtStatProducts.Text = TxtStatInvoices.Text = TxtStatTasks.Text = TxtStatParties.Text = "—";
        }
    }
}
