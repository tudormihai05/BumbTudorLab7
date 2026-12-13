using BumbTudorLab7.Data;
using BumbTudorLab7.Models;

namespace BumbTudorLab7;

public partial class ListEntryPage : ContentPage
{
    readonly ShoppingListDatabase database;

    public ListEntryPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Încărcăm toate listele când pagina devine vizibilă
        collectionView.ItemsSource = await database.GetShopListsAsync();
    }

    // Sarcina 1: Logica pentru căutare
    async void OnSearchBarTextChanged(object? sender, TextChangedEventArgs e)
    {
        collectionView.ItemsSource = await database.SearchShopListsAsync(e.NewTextValue);
    }

    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = new ShopList()
        });
    }

    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        collectionView.SelectedItem = null;
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = slist
        });
    }
}