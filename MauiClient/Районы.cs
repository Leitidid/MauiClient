namespace MauiClient;

public partial class Районы
{
    public int Код { get; set; }
    public string Название { get; set; } = null!;
    public string? Область { get; set; }
    public string ГлаваАдминистрации { get; set; } = null!;
}