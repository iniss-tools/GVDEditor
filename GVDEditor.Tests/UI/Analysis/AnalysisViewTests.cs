using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using GVDEditor.Domain.Analysis;
using GVDEditor.UI.Analysis;
using ToolsCore.Forms.Problems;

namespace GVDEditor.Tests.UI.Analysis;

/// <summary>
/// Panel Problemy (analyza grafikonu) bez hlavneho okna: poradie a filtre s poctom, analyza po zmene grafikonu (zmena
/// pocas analyzy jej vysledok zahodi, skryty panel analyzuje az po zobrazeni), oprava len nad aktualnym vysledkom
/// a rozdelenie akcii: problem opravovany v okne otvori Prejst na miesto, ostatne opravi Opravit.
/// </summary>
[STATestClass]
[SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores")]
public class AnalysisViewTests
{
    private sealed record Problem(string Text, ProblemType ProblemType, FixType FixType = FixType.Auto) : IProblem
    {
        public int Fixes { get; private set; }

        public string Code => "Test";

        public string Location => "";

        public string Solution => "";

        public FixResult FixProblem()
        {
            Fixes++;
            return FixResult.Done;
        }
    }

    private static readonly List<IProblem> Problems =
    [
        new Problem("info", ProblemType.Hint), new Problem("upozornenie", ProblemType.Warning), new Problem("chyba", ProblemType.Error),
        new Problem("druha chyba", ProblemType.Error)
    ];

    private static AnalysisView View(Func<Task<List<IProblem>>?> analyze, Action<IProblem>? @fixed = null)
    {
        var view = new AnalysisView(_ => analyze(), @fixed ?? (_ => { }));
        view.CreateControl();
        return view;
    }

    private static AnalysisView View(List<IProblem>? problems) => View(() => problems is null ? null : Task.FromResult(problems));

    // pole spolocneho panela (ProblemsView) alebo panela analyzy
    private static T Field<T>(AnalysisView view, string name) =>
        (T)(typeof(AnalysisView).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)
            ?? typeof(ProblemsView).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance))!.GetValue(view)!;

    private static List<string> Texts(AnalysisView view) =>
        view.Grid.Rows.Cast<DataGridViewRow>().Select(row => ((ProblemRow)row.DataBoundItem!).Description).ToList();

    // pokracovanie analyzy ide cez slucku sprav okna
    private static void Wait(Task task)
    {
        while (!task.IsCompleted)
            Application.DoEvents();
    }

    [TestMethod]
    public void Analyza_ChybyNaZaciatkuAFiltreSPoctom()
    {
        using var view = View(Problems);

        Wait(view.AnalyzeAsync());

        CollectionAssert.AreEqual(new[] { "chyba", "druha chyba", "upozornenie", "info" }, Texts(view));
        var errors = Field<ToolStripButton>(view, "tsbErrors");
        StringAssert.EndsWith(errors.Text, ": " + 2.ToString(CultureInfo.CurrentCulture));

        errors.Checked = false;

        CollectionAssert.AreEqual(new[] { "upozornenie", "info" }, Texts(view));
        Assert.AreEqual(2, view.Count(ProblemSeverity.Error), "pocet ostava aj pre skryte");
    }

    [TestMethod]
    public void Analyza_ZmenaGrafikonuZablokujeOpravuDoNovejAnalyzy()
    {
        using var view = View(Problems);
        Wait(view.AnalyzeAsync());
        view.Grid.CurrentCell = view.Grid.Rows[1].Cells[1];
        Assert.IsTrue(view.FixButton.Enabled);

        view.Changed();

        Assert.IsFalse(view.FixButton.Enabled);

        Wait(view.AnalyzeAsync());

        Assert.IsTrue(view.FixButton.Enabled);
        Assert.AreEqual("druha chyba", ((ProblemRow)view.Selected!).Description, "vybrany problem ostal vybrany");
    }

    [TestMethod]
    public void Akcie_ProblemVOkneOtvoriPrejstNaMiestoOstatneOpravi()
    {
        var manual = new Problem("vlak", ProblemType.Error, FixType.Manual);
        var auto = new Problem("tabula", ProblemType.Warning);
        IProblem? @fixed = null;
        using var view = View(() => Task.FromResult<List<IProblem>>([manual, auto]), problem => @fixed = problem);
        Wait(view.AnalyzeAsync());

        view.Grid.CurrentCell = view.Grid.Rows[1].Cells[1];
        Assert.IsFalse(view.NavigateButton.Enabled, "tabulu program opravi sam");
        Assert.IsTrue(view.FixButton.Enabled);

        view.Grid.CurrentCell = view.Grid.Rows[0].Cells[1];
        Assert.IsTrue(view.NavigateButton.Enabled, "vlak sa opravi v okne");
        Assert.IsFalse(view.FixButton.Enabled);

        view.NavigateButton.PerformClick();

        Assert.AreEqual(1, manual.Fixes);
        Assert.AreSame(manual, @fixed);
        CollectionAssert.AreEqual(new[] { "tabula" }, Texts(view), "opraveny problem zmizne hned");
    }

    [TestMethod]
    public void Akcie_DvojklikNaProblemOpravovanyProgramomNicNeurobi()
    {
        var auto = new Problem("tabula", ProblemType.Warning);
        using var view = View(() => Task.FromResult<List<IProblem>>([auto]));
        Wait(view.AnalyzeAsync());

        view.Grid.CurrentCell = view.Grid.Rows[0].Cells[1];
        typeof(DataGridView).GetMethod("OnCellDoubleClick", BindingFlags.NonPublic | BindingFlags.Instance)!
            .Invoke(view.Grid, [new DataGridViewCellEventArgs(1, 0)]);

        Assert.AreEqual(0, auto.Fixes, "mazanie tabule len tlacidlom Opravit");
    }

    [TestMethod]
    public void Analyza_ZmenaPocasBehuZahodiVysledokAZopakujeSa()
    {
        var first = new TaskCompletionSource<List<IProblem>>();
        var calls = 0;
        using var view = View(() => ++calls == 1 ? first.Task : Task.FromResult<List<IProblem>>([new Problem("nova", ProblemType.Error)]));

        var analysis = view.AnalyzeAsync();
        view.Changed();
        // cas po zmene uplynul pocas analyzy
        view.AnalyzeAsync();
        first.SetResult([new Problem("stara", ProblemType.Error)]);
        Wait(analysis);

        Assert.AreEqual(2, calls);
        CollectionAssert.AreEqual(new[] { "nova" }, Texts(view));
    }

    [TestMethod]
    public void Analyza_InyGrafikonZahodiBeziacuAnalyzu()
    {
        var first = new TaskCompletionSource<List<IProblem>>();
        using var view = View(() => first.Task);

        var analysis = view.AnalyzeAsync();
        view.Reset();
        first.SetResult(Problems);
        Wait(analysis);

        Assert.AreEqual(0, view.Grid.Rows.Count);
    }

    [TestMethod]
    public void Analyza_SkrytyPanelAnalyzujeAzPoZobrazeni()
    {
        var calls = 0;
        using var view = View(() =>
        {
            calls++;
            return Task.FromResult(Problems);
        });
        view.Active = false;

        view.Changed();

        Assert.IsFalse(Field<System.Windows.Forms.Timer>(view, "_delay").Enabled);
        Assert.AreEqual(0, calls);

        view.Active = true;
        Wait(view.Analysis);

        Assert.AreEqual(1, calls);
        Assert.AreEqual(Problems.Count, view.Grid.Rows.Count);
    }

    [TestMethod]
    public void Analyza_ChybaAnalyzyVStavePanela()
    {
        using var view = View(() => Task.FromException<List<IProblem>>(new InvalidOperationException("pokazene")));

        Wait(view.AnalyzeAsync());

        Assert.AreEqual(0, view.Grid.Rows.Count);
        StringAssert.Contains(view.StatusText, "pokazene");
    }

    [TestMethod]
    public void Analyza_BezGrafikonuPrazdnyZoznamBezTextu()
    {
        using var view = View((List<IProblem>?)null);

        Wait(view.AnalyzeAsync());

        Assert.AreEqual(0, view.Grid.Rows.Count);
        Assert.AreEqual("", view.StatusText);
    }
}
