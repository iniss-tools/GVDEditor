namespace GVDEditor.Domain.Comparison;

/// <summary>
/// Grafikon opisany na porovnanie: vlaky a nastavenia stanice ako texty, aby porovnanie mohlo bezat na pozadi, kym
/// pouzivatel otvoreny grafikon dalej upravuje.
/// </summary>
/// <param name="Name">Popis grafikonu vo vysledku.</param>
/// <param name="From">Zaciatok obdobia grafikonu.</param>
/// <param name="To">Koniec obdobia grafikonu.</param>
/// <param name="Trains">Vlaky v poradi grafikonu.</param>
/// <param name="Settings">Nastavenia stanice; prazdne = neporovnavaju sa.</param>
internal sealed record GrafikonDescription(string Name, DateOnly From, DateOnly To, IReadOnlyList<TrainEntry> Trains, IReadOnlyList<SettingEntry> Settings);
