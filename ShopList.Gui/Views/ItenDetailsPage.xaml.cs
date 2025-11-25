using ShopList.Gui.Models;
using ShopList.Gui.ViewModels;

namespace ShopList.Gui.Views;


public partial class ItemDetailsPage : ContentPage
{

    public ItemDetailsPage(
        Action<ShopListItem> returnDataCallback
        )
    {
        InitializeComponent();
        BindingContext =
            new ItemDetailsViewModel(returnDataCallback);
    }
}