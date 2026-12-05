namespace GVDEditor.Domain.Comparison;

/// <summary>
/// Co otvori dvojklik na polozku nastaveni vo vysledku porovnania.
/// </summary>
/// <param name="Area">Cast nastaveni (hlavne okno ju prevedie na stranku nastaveni).</param>
/// <param name="Item">Polozka otvoreneho grafikonu, ktora sa na stranke vyberie; <see langword="null" /> = ziadna.</param>
internal sealed record SettingsTarget(SettingsArea Area, object? Item);
