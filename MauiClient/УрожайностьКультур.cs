namespace MauiClient;

public partial class УрожайностьКультур
{
    public int Район { get; set; }
    public int Культура { get; set; }
    public int? УрожайностьЦГа { get; set; } // соответствует [Урожайность(ц/га)]
    public int Год { get; set; }
}