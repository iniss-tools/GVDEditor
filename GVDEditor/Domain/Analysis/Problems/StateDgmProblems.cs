using System.Globalization;
using GVDEditor.Properties;
using GVDEditor.UI.Settings;
using ToolsCore.Iniss.StateDgm;

namespace GVDEditor.Domain.Analysis.Problems;

/// <summary>
/// Stavovy diagram sa neda nacitat, alebo ma chyby ci upozornenia validatora.
/// </summary>
internal sealed class StateDgmProblems(string dir, List<StateDgmDiagnostic> diagnostics, string? readError, AnalysisScope scope) : IProblem
{
    // prve zistenie, chyby pred upozorneniami - ostatne ukaze editor diagramu
    private StateDgmDiagnostic First => diagnostics.OrderByDescending(d => d.IsError).First();

    public string Code => readError is not null ? ProblemCodes.StateDgmUnreadable : ProblemCodes.StateDgmErrors;

    public string Location => readError is not null || string.IsNullOrEmpty(First.Path)
        ? Resources.Analyzer_Loc_StateDgm
        : string.Format(CultureInfo.CurrentCulture, Resources.Analyzer_Loc_StateDgmPath, First.Path);

    public string Text
    {
        get
        {
            if (readError is not null)
                return string.Format(CultureInfo.CurrentCulture, Resources.Analyzer_StateDgmRead, readError);

            var errors = diagnostics.Count(d => d.IsError);
            return string.Format(CultureInfo.CurrentCulture, Resources.Analyzer_StateDgmProblems, First.Message, errors, diagnostics.Count - errors);
        }
    }

    public string Solution => Resources.Analyzer_StateDgmProblems_Fix;

    public ProblemType ProblemType => readError is not null || diagnostics.Any(d => d.IsError) ? ProblemType.Error : ProblemType.Warning;

    public FixType FixType => FixType.Manual;

    // diagram sa zapise hned v editore, nie pri ulozeni grafikonu
    public bool ChangesGrafikon => false;

    public FixResult FixProblem()
    {
        scope.Host.ShowLocalSettings(LocalSettingsPage.StavovyDiagram, LocalSettingsAction.OpenStateDgmEditor);
        var again = GrafikonChecks.ValidateStateDgm(dir, scope, out var error);
        return error is null && again.Count == 0 ? FixResult.Done : FixResult.NotSolved;
    }
}
