using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopList.Gui.Models;

namespace ShopList.Gui.ViewModels
{
    public partial class ItemDetailsViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _nombre = string.Empty;
        [ObservableProperty]
        private int _cantidad = 1;
        private readonly Action<ShopListItem> _returnDataCallback;

        public ItemDetailsViewModel(Action<ShopListItem> returnDataCallback)
        {
            _returnDataCallback = returnDataCallback;
        }

        [RelayCommand]
        public async Task Guardar()
        {
            if (!string.IsNullOrEmpty(this.Nombre)
                && this.Cantidad >= 1)
            {

            }
            var item = new ShopListItem()
            {
                Nombre = this.Nombre,
                Cantidad = this.Cantidad,
                Comprado = false,

            };
            _returnDataCallback(item);

            //Shell.Current.GoToAsync("..");
            _returnDataCallback(item);
            await Shell.Current.Navigation.PopAsync();
        }
        [RelayCommand]
        public async Task Cancelar()
        {
            //await Shell.Current.GoToAsync("..");
            await Shell.Current.Navigation.PopAsync();
        }
    }
}