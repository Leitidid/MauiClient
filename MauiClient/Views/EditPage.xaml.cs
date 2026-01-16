using MauiClient.Views;

namespace MauiClient.Views;

[QueryProperty("Район", "region")]
[QueryProperty("Культура", "culture")]
[QueryProperty("Год", "year")]
public partial class EditPage : ContentPage
{
    private readonly ApiService _api = new();
    private List<Районы> _районы = new();
    private List<Культуры> _культуры = new();

    public string? Район { get; set; }
    public string? Культура { get; set; }
    public string? Год { get; set; }

    private bool _isEditMode => !string.IsNullOrEmpty(Район);

    public EditPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            _районы = await _api.GetРайоныAsync();
            _культуры = await _api.GetКультурыAsync();

            РайонPicker.ItemsSource = _районы.Select(r => r.Название).ToList();
            КультураПicker.ItemsSource = _культуры.Select(k => k.Название).ToList();

            if (_isEditMode)
            {
                var районКод = int.Parse(Район!);
                var культураКод = int.Parse(Культура!);
                var год = int.Parse(Год!);

                var район = _районы.First(r => r.Код == районКод);
                var культура = _культуры.First(k => k.Код == культураКод);

                РайонPicker.SelectedItem = район.Название;
                КультураПicker.SelectedItem = культура.Название;

                var урожай = await _api.GetУрожайностьAsync();
                var запись = урожай.First(u => u.Район == районКод && u.Культура == культураКод && u.Год == год);

                УрожайностьEntry.Text = запись.УрожайностьЦГа.ToString();
                ГодEntry.Text = запись.Год.ToString();

                DeleteButton.IsVisible = true;
            }
            // Если НЕ режим редактирования — очистить поля
            if (!_isEditMode)
            {
                РайонPicker.SelectedItem = null;
                КультураПicker.SelectedItem = null;
                УрожайностьEntry.Text = "";
                ГодEntry.Text = "";
                DeleteButton.IsVisible = false;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", ex.Message, "OK");
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        try
        {
            System.Diagnostics.Debug.WriteLine($"Режим: {(_isEditMode ? "Редактирование" : "Создание")}");
            System.Diagnostics.Debug.WriteLine($"Параметры: Район={Район}, Культура={Культура}, Год={Год}");
            if (РайонPicker.SelectedItem == null || КультураПicker.SelectedItem == null)
            {
                await DisplayAlert("Ошибка", "Выберите район и культуру", "OK");
                return;
            }

            var районНазвание = РайонPicker.SelectedItem.ToString()!;
            var культураНазвание = КультураПicker.SelectedItem.ToString()!;

            var район = _районы.First(r => r.Название == районНазвание);
            var культура = _культуры.First(k => k.Название == культураНазвание);

            if (!int.TryParse(УрожайностьEntry.Text, out int урожайность))
            {
                await DisplayAlert("Ошибка", "Введите корректную урожайность", "OK");
                return;
            }

            if (!int.TryParse(ГодEntry.Text, out int год))
            {
                await DisplayAlert("Ошибка", "Введите корректный год", "OK");
                return;
            }

            var запись = new УрожайностьКультур
            {
                Район = район.Код,
                Культура = культура.Код,
                УрожайностьЦГа = урожайность,
                Год = год
            };

            if (_isEditMode)
            {
                await _api.UpdateУрожайностьAsync(
                    int.Parse(Район!), int.Parse(Культура!), int.Parse(Год!), запись);
            }
            else
            {
                await _api.CreateУрожайностьAsync(запись);
            }

            await Shell.Current.GoToAsync("///MainPage");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", ex.Message, "OK");
        }
    }
    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///MainPage");
    }
    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (await DisplayAlert("Подтверждение", "Удалить запись?", "Да", "Нет"))
        {
            try
            {
                await _api.DeleteУрожайностьAsync(
                    int.Parse(Район!), int.Parse(Культура!), int.Parse(Год!));
                await Shell.Current.GoToAsync("///MainPage");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", ex.Message, "OK");
            }
        }
    }
}