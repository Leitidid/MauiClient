public class УрожайностьItem
{
    public int РайонКод { get; set; }
    public int КультураКод { get; set; }
    public int УрожайностьЦГа { get; set; }
    public int Год { get; set; }

    public string РайонНазвание { get; set; } = string.Empty;
    public string КультураНазвание { get; set; } = string.Empty;

    public string DisplayText => $"{РайонНазвание} – {КультураНазвание}";
    public string DetailText => $"Урожайность: {УрожайностьЦГа} ц/га ({Год})";
}