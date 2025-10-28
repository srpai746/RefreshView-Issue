namespace MauiApp9;

public partial class ListPage : ContentPage
{
    int count = 0;

    public ListPage(ListViewModel vm)
    {
        InitializeComponent();
        this.BindingContext = vm;
    }
}