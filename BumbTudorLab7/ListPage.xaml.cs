using BumbTudorLab7.Data;
using BumbTudorLab7.Models;
using SQLite;

namespace BumbTudorLab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    readonly ShoppingListDatabase database;

    public ListPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("ShopList", out var value) && value is ShopList slist)
            BindingContext = slist;
        else
            BindingContext = new ShopList();
    }

    async void OnSaveButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (string.IsNullOrWhiteSpace(slist.Description))
        {
            await DisplayAlertAsync("Date incomplete", "Introduceți descrierea listei de cumpărături.", "OK");
            return;
        }

        // Sarcina 2: Validare buget pozitiv
        if (slist.Budget <= 0)
        {
            await DisplayAlertAsync("Buget invalid", "Bugetul trebuie să fie un număr strict pozitiv (mai mare decât 0).", "OK");
            return; // Oprim salvarea
        }

        slist.Date = DateTime.Now;
        try
        {
            await database.SaveShopListAsync(slist);
            await Shell.Current.GoToAsync("..");
        }
        catch (SQLiteException)
        {
            await DisplayAlertAsync("Eroare", "Există deja o listă cu această descriere.", "OK");
        }
    }

    async void OnDeleteButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        if (slist.ID != 0)
        {
            bool confirm = await DisplayAlertAsync("Confirmare", $"Ștergeți lista „{slist.Description}”?", "Da", "Nu");
            if (!confirm)
                return;
            await database.DeleteShopListAsync(slist);
        }
        await Shell.Current.GoToAsync("..");
    }
}