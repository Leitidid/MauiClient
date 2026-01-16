using MauiClient.Views;
using System.Collections.ObjectModel;

namespace MauiClient;

public partial class MainPage : ContentPage
{
    private readonly ApiService _api = new();
    private List<Культуры> _культуры = new();
    private List<Районы> _районы = new();
    private ObservableCollection<УрожайностьItem> _items = new();

    public MainPage()
    {
        InitializeComponent();
        ItemsListView.ItemsSource = _items;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            // Загружаем справочники
            _культуры = await _api.GetКультурыAsync();
            _районы = await _api.GetРайоныAsync();

            // Загружаем урожайность
            var урожай = await _api.GetУрожайностьAsync();

            // Преобразуем в удобный вид
            _items.Clear();
            foreach (var u in урожай)
            {
                var район = _районы.FirstOrDefault(r => r.Код == u.Район)?.Название ?? "???";
                var культура = _культуры.FirstOrDefault(k => k.Код == u.Культура)?.Название ?? "???";

                _items.Add(new УрожайностьItem
                {
                    РайонКод = u.Район,
                    КультураКод = u.Культура,
                    УрожайностьЦГа = (int)u.УрожайностьЦГа,
                    Год = u.Год,
                    РайонНазвание = район,
                    КультураНазвание = культура
                });
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", ex.Message, "OK");
        }
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///EditPage");
    }

 
  private async void OnItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is УрожайностьItem item)
        {
            var query = $"?region={item.РайонКод}&culture={item.КультураКод}&year={item.Год}";
            await Shell.Current.GoToAsync($"///EditPage{query}");
            ((ListView)sender).SelectedItem = null;
        }
    }
}