using ToolsCore.Iniss.Comparison;

namespace GVDEditor.Domain.Comparison;

/// <summary>
/// Vlak (varianta) opisany na porovnanie - texty udajov a dni jazdy; neobsahuje odkazy na menitelne data okrem ciela.
/// </summary>
/// <param name="Key">Kluc vlaku - cislo a druh; varianty maju rovnaky kluc.</param>
/// <param name="Title">Nazov vo vysledku (napr. „Os 3611“).</param>
/// <param name="Variant">Cislo varianty na zobrazenie; prazdne = bez varianty.</param>
/// <param name="Days">Dni jazdy.</param>
/// <param name="Arrival">Prichod (pri parovani variant).</param>
/// <param name="Departure">Odchod (pri parovani variant).</param>
/// <param name="Fields">Udaje.</param>
/// <param name="Target">Vlak otvoreneho grafikonu na dvojklik; <see langword="null" /> = nacitany grafikon.</param>
internal sealed record TrainEntry(string Key, string Title, string Variant, IReadOnlySet<DateOnly> Days, TimeOnly? Arrival, TimeOnly? Departure,
    IReadOnlyList<FieldValue> Fields, object? Target);
