namespace GVDEditor.Mcp.Results;

/// <summary>Problem z analyzy.</summary>
internal sealed record ProblemInfo(
    [property: Description("hint, warning or error.")] string Severity,
    [property: Description("Kind of the problem, the same as in the Code column of the Problems panel and in the documentation.")] string Code,
    [property: Description("What is wrong.")] string Text,
    [property: Description("How to fix it.")] string Solution,
    [property: Description("Where: table, TabTab, train, station, local settings item or INISS settings.")] string Location,
    [property: Description("auto or semiAuto = Fix in the Problems panel of GVDEditor fixes it; manual = Go to location opens the window where the user fixes it.")] string Fix);
