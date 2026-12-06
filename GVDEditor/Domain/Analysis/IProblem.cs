namespace GVDEditor.Domain.Analysis;

internal interface IProblem
{
    /// <summary>
    /// Kod druhu problemu (<see cref="ProblemCodes" />).
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Kde problem je (vlak, tabula, TabTab…), bez opakovania v <see cref="Text" />.
    /// </summary>
    public string Location { get; }

    /// <summary>
    /// Co je zle.
    /// </summary>
    public string Text { get; }

    public string Solution { get; }

    public ProblemType ProblemType { get; }

    public FixType FixType { get; }

    public FixResult FixProblem();

    /// <summary>
    /// Ci oprava meni grafikon v pamati (a treba ho potom ulozit). Oprava mimo grafikonu, napr. zmazanie
    /// vyrovnavacej pamate INISSu, sa zapise hned.
    /// </summary>
    public bool ChangesGrafikon => true;
}
