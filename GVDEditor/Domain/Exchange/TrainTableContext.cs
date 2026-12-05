using GVDEditor.Domain.Entities;
using ToolsCore.Iniss.Entities;

namespace GVDEditor.Domain.Exchange;

/// <summary>
/// Udaje grafikonu, podla ktorych sa vlaky z tabulky importu prevedu na entity (druhy, dopravcovia, kolaje, jazyky,
/// stanice) a doplnia (stanica a obdobie grafikonu).
/// </summary>
/// <param name="Gvd">Grafikon, do ktoreho sa vlaky importuju.</param>
/// <param name="TrainTypes">Druhy vlakov instalacie.</param>
/// <param name="Operators">Dopravcovia grafikonu.</param>
/// <param name="Tracks">Kolaje grafikonu.</param>
/// <param name="Languages">Jazyky hlaseni grafikonu.</param>
/// <param name="Stations">Stanice zo zvukovej banky a grafikonu.</param>
internal sealed record TrainTableContext(
    GVDInfo Gvd,
    IEnumerable<TrainType> TrainTypes,
    IEnumerable<Operator> Operators,
    IEnumerable<Track> Tracks,
    IEnumerable<FyzLanguage> Languages,
    StationDirectory Stations)
{
    /// <summary>
    /// Udaje otvoreneho grafikonu editora.
    /// </summary>
    public static TrainTableContext From(EditorContext context, GVDInfo gvd) =>
        new(gvd, context.Workspace.TrainsTypes, context.Document.Operators, context.Document.Tracks, context.Document.LocalLanguages,
            context.Stations);
}
