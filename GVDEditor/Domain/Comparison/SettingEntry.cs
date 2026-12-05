using ToolsCore.Iniss.Comparison;

namespace GVDEditor.Domain.Comparison;

/// <summary>
/// Polozka nastavenia stanice (kolaj, dopravca, tabula...) opisana na porovnanie.
/// </summary>
/// <param name="Area">Oblast vo vysledku (napr. „Kolaj“).</param>
/// <param name="Key">Kluc na sparovanie.</param>
/// <param name="Title">Nazov vo vysledku.</param>
/// <param name="Fields">Udaje; kod je v udaji <c>Compare_Code</c> celym textom, vo vysledku pocet riadkov.</param>
/// <param name="Target">Co otvori dvojklik; <see langword="null" /> = nic.</param>
internal sealed record SettingEntry(string Area, string Key, string Title, IReadOnlyList<FieldValue> Fields, SettingsTarget? Target);
