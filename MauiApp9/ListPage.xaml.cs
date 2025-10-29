using System.ComponentModel;

namespace MauiApp9;

public partial class ListPage : ContentPage
{
    int count = 0;
    private readonly ListViewModel? vm;
    public ListPage(ListViewModel vm)
    {
        InitializeComponent();
        this.vm = vm;
        this.BindingContext = vm;
        vm.PropertyChanged+= Vm_PropertyChanged;
    }

    private async void Vm_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == "IsBusy" && vm.IsBusy)
        {
            await Task.Delay(100);
            RefreshView.IsRefreshing = true;
        }
        else if(e.PropertyName == "IsBusy" && !vm.IsBusy)
        {
            RefreshView.IsRefreshing = false;
        }
    }
}