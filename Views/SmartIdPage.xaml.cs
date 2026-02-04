using EbankApp.ViewModels;
using Microsoft.Maui.Controls;

namespace EbankApp.Views;

public partial class SmartIdPage : ContentPage
{
    public SmartIdPage(SmartIdViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}