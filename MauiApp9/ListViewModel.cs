using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MauiApp9;

[QueryProperty(nameof(Refresh), nameof(Refresh))]
public partial class ListViewModel : ObservableObject, IQueryAttributable
{
    bool isBusy = false;

    public bool IsBusy
    {
        get { return isBusy; }
        set { SetProperty(ref isBusy, value); }
    }

    public ObservableCollection<string> Items { get; } = new ObservableCollection<string>();

    [RelayCommand]
    private void Search() => IsBusy = true;

    public string Refresh
    {
        set
        {
            if (value == "true")
            {
                IsBusy = true;
            }
        }
    }

    public ListViewModel()
    {
    }

    /// <summary>
    /// Calls web service to get list items and binds them to the list
    /// </summary>
    /// <returns></returns>
    [RelayCommand]
    async Task ExecuteLoadItems()
    {
        Items.Clear();
        IsBusy = true;
        await Task.Delay(5000);
        Items.Add("Item 1");
        Items.Add("Item 2");
        Items.Add("Item 3");
        Items.Add("Item 4");
        Items.Add("Item 5");
        Items.Add("Item 6");
        Items.Add("Item 7");
        Items.Add("Item 8");
        Items.Add("Item 9");
        Items.Add("Item 10");
        Items.Add("Item 11");
        Items.Add("Item 12");
        Items.Add("Item 13");
        Items.Add("Item 14");
        Items.Add("Item 15");
        Items.Add("Item 16");
        IsBusy = false;
    }


    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
    }
}