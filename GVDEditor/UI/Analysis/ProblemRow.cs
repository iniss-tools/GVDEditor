using GVDEditor.Domain.Analysis;
using ToolsCore.Forms.Problems;

namespace GVDEditor.UI.Analysis;

/// <summary>
/// Riadok panela Problemy.
/// </summary>
/// <param name="problem">problem analyzy</param>
internal sealed class ProblemRow(IProblem problem) : IProblemRow
{
    /// <summary>Problem analyzy.</summary>
    public IProblem Problem { get; } = problem;

    /// <inheritdoc />
    public ProblemSeverity Severity => Problem.ProblemType switch
    {
        ProblemType.Error => ProblemSeverity.Error,
        ProblemType.Warning => ProblemSeverity.Warning,
        _ => ProblemSeverity.Info
    };

    /// <inheritdoc />
    /// <remarks>Kazda analyza vytvori nove problemy - rovnaky problem sa spozna podla druhu, miesta a textu.</remarks>
    public object Key { get; } = (problem.Code, problem.Location, problem.Text);

    /// <inheritdoc />
    public string Code => Problem.Code;

    /// <inheritdoc />
    public string Description => Problem.Text;

    /// <inheritdoc />
    public string Solution => Problem.Solution;

    /// <inheritdoc />
    public string Location => Problem.Location;

    /// <summary>
    /// Problem sa opravuje v okne, ktore Prejst na miesto otvori; inak ho program opravi sam (Opravit).
    /// </summary>
    public bool OpensPlace => Problem.FixType == FixType.Manual;
}
