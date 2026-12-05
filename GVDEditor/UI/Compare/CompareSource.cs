using GVDEditor.Domain.Entities;

namespace GVDEditor.UI.Compare;

/// <summary>
/// S cim sa porovna otvoreny grafikon: ulozeny stav (bez grafikonu aj priecinka), iny grafikon instalacie alebo grafikon
/// z priecinka.
/// </summary>
/// <param name="Grafikon">Iny grafikon otvorenej instalacie.</param>
/// <param name="Folder">Priecinok grafikonu (ina instalacia alebo zaloha).</param>
/// <param name="Settings">Porovnat aj nastavenia stanice.</param>
internal sealed record CompareSource(GVDDirectory? Grafikon, string? Folder, bool Settings)
{
    /// <summary>
    /// Porovnanie s ulozenym stavom otvoreneho grafikonu.
    /// </summary>
    public bool IsSaved => Grafikon is null && Folder is null;
}
