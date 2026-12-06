using System.Globalization;
using GVDEditor.Properties;

namespace GVDEditor.Domain.Analysis.Problems;

internal class UnusedTabTab : IProblem
{
    private AnalysisScope Scope { get; }

    /// <summary>Initializes a new instance of the <see cref="UnusedTabTab" /> class.</summary>
    public UnusedTabTab(TableTabTab table, AnalysisScope scope)
    {
        Scope = scope;
        TabTab = table;
    }

    private TableTabTab TabTab { get; }

    public string Code => ProblemCodes.UnusedTabTab;

    public string Location => string.Format(CultureInfo.CurrentCulture, Resources.Analyzer_Loc_TabTab, TabTab.Key);

    public string Text => Resources.Analyzer_TabTabUnused;

    public string Solution => Resources.Analyzer_TabTabUnused_Fix;

    public ProblemType ProblemType => ProblemType.Hint;

    public FixType FixType => FixType.Auto;

    public FixResult FixProblem()
    {
        return Scope.Document.TabTabs.Remove(TabTab) ? FixResult.Done : FixResult.NotSolved;
    }
}
