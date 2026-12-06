using System.Globalization;
using GVDEditor.Domain.Entities;
using GVDEditor.Properties;
using GVDEditor.UI.Settings;

namespace GVDEditor.Domain.Analysis.Problems;

internal class TableTextWithoutTrains : IProblem
{
    private AnalysisScope Scope { get; }

    /// <summary>Initializes a new instance of the <see cref="TableTextWithoutTrains" /> class.</summary>
    public TableTextWithoutTrains(TableText text, AnalysisScope scope)
    {
        Scope = scope;
        TText = text;
    }

    private TableText TText { get; }

    public string Code => ProblemCodes.TextWithoutTrains;

    public string Location => string.Format(CultureInfo.CurrentCulture, Resources.Analyzer_Loc_ItemText, Resources.Analyzer_ItemText, TText.Key);

    public string Text => Resources.Analyzer_TextNoTrains;

    public string Solution => Resources.Analyzer_TextNoTrains_Fix;

    public ProblemType ProblemType => ProblemType.Warning;

    public FixType FixType => FixType.Manual;

    public FixResult FixProblem()
    {
        // text sa upravuje na stranke Texty na tabuliach - okno sa otvori s tymto textom
        Scope.Host.ShowLocalSettings(LocalSettingsPage.Texty, select: TText);

        //Check if the problem was solved
        return TText.Trains.Count == 0 ? FixResult.NotSolved : FixResult.Done;
    }
}
