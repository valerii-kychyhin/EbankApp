using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;

namespace EbankApp.ViewModels;

public partial class HomeViewModel : ObservableObject
{
    [RelayCommand]
    public async Task LogoutAsync()
    {
        // Очистка сессии или токенов здесь, если нужно
        // ...

        // Переход на SmartIdPage через маршрут
        await Shell.Current.GoToAsync("//smartid");
    }
}