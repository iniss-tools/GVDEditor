using System.ComponentModel;
using System.Globalization;
using GVDEditor.Domain.Analysis;
using GVDEditor.Properties;
using Serilog;
using ToolsCore.Forms.Problems;
using ToolsCore.Tools;

namespace GVDEditor.UI.Analysis;

/// <summary>
/// Panel Problemy (analyza grafikonu) v hlavnom okne: spolocny panel ToolsCore s problemami otvoreneho grafikonu.
/// Problem, ktory sa opravuje v okne (vlak, lokalne nastavenia, TabTab…), otvori Prejst na miesto (aj dvojklik
/// a Enter); problem, ktory program opravi sam, opravi Opravit. Analyza bezi sama na pozadi chvilu po zmene grafikonu
/// (<see cref="Changed" />), skryty panel ju odlozi az do zobrazenia (<see cref="Active" />). Zmena pocas analyzy jej
/// vysledok zahodi a analyza bezi znova - zoznam nikdy neukaze starsi stav grafikonu ako platny. Kym zoznam nezodpoveda
/// grafikonu, opravy su nedostupne - problemy by mohli patrit uz neexistujucim udajom.
/// </summary>
internal sealed class AnalysisView : ProblemsView
{
    // analyza az po chvili bez dalsej zmeny (pisanie v tabulke, viac krokov za sebou)
    private const int Delay = 500;

    // priebeh az pri dlhsej analyze - kratka by panel nastrojov len rozblikala
    private const int ProgressDelay = 400;

    private readonly Func<IProgress<int>, Task<List<IProblem>>?> _analyze;
    private readonly Action<IProblem> _fixed;
    private readonly System.Windows.Forms.Timer _delay = new() { Interval = Delay };
    private readonly System.Windows.Forms.Timer _progressDelay = new() { Interval = ProgressDelay };
    private readonly Progress<int> _progress;
    private int _percent;
    private bool _showProgress;

    // poradie zmeny grafikonu - analyza, ktora zacala pred poslednou zmenou, vysledok zahodi
    private int _version;

    // grafikon sa od posledneho vysledku zmenil
    private bool _pending;

    // cas po zmene uplynul pocas analyzy - po jej skonceni sa zopakuje
    private bool _rerun;
    private bool _running;
    private bool _active = true;
    private Task _analysis = Task.CompletedTask;

    /// <param name="analyze">
    /// spusti analyzu otvoreneho grafikonu na pozadi s priebehom v percentach; null = ziadny grafikon nie je otvoreny
    /// </param>
    /// <param name="fixed">oprava problemu prebehla (hlavne okno oznaci grafikon ako zmeneny)</param>
    public AnalysisView(Func<IProgress<int>, Task<List<IProblem>>?> analyze, Action<IProblem> @fixed)
    {
        _analyze = analyze;
        _fixed = @fixed;
        CanNavigate = true;
        CanFix = true;
        NavigateEnabled = row => Ready && ((ProblemRow)row).OpensPlace;
        FixEnabled = row => Ready && !((ProblemRow)row).OpensPlace;
        NavigateRequested += (_, e) => Open(((ProblemRow)e.Row).Problem);
        FixRequested += (_, e) => Repair(((ProblemRow)e.Row).Problem);

        _progress = new Progress<int>(percent =>
        {
            _percent = percent;
            if (_showProgress)
                ShowProgress(percent);
        });
        _progressDelay.Tick += (_, _) =>
        {
            _progressDelay.Stop();
            _showProgress = _running;
            if (_showProgress)
                ShowProgress(_percent);
        };
        _delay.Tick += (_, _) =>
        {
            // otvorene okno (napr. lokalne nastavenia) moze grafikon prave menit - analyza az po jeho zatvoreni
            if (Application.OpenForms.Cast<Form>().Any(form => form.Modal))
                return;
            _ = AnalyzeAsync();
        };
    }

    // zoznam zodpoveda grafikonu - problemy starsieho stavu by mohli patrit uz neexistujucim udajom
    private bool Ready => !_pending && !_running;

    /// <summary>
    /// Prebiehajuca alebo posledna analyza (harness snimok na nu caka).
    /// </summary>
    public Task Analysis => _analysis;

    /// <summary>
    /// Panel je zobrazeny. Skryty panel analyzu odlozi, po zobrazeni analyzuje hned, ak sa grafikon medzitym zmenil.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Active
    {
        get => _active;
        set
        {
            _active = value;
            if (!value)
                _delay.Stop();
            else if (_pending && !_delay.Enabled)
                _ = AnalyzeAsync();
        }
    }

    /// <summary>
    /// Grafikon sa zmenil (aj otvorenie, ulozenie a navrat do programu - subory mohol zmenit iny program): analyza po
    /// chvili bez dalsej zmeny, pri skrytom paneli az po zobrazeni. Opravy su dovtedy nedostupne.
    /// </summary>
    public void Changed()
    {
        _version++;
        _pending = true;
        UpdateActions();
        _delay.Stop();
        if (_active)
            _delay.Start();
    }

    /// <summary>
    /// Iny alebo ziadny grafikon - problemy predchadzajuceho sa zahodia aj s vysledkom beziacej analyzy.
    /// </summary>
    public void Reset()
    {
        _version++;
        _pending = false;
        _rerun = false;
        _delay.Stop();
        StatusText = "";
        Clear();
        UpdateActions();
    }

    /// <summary>
    /// Analyzuje grafikon hned; ak analyza uz bezi a grafikon sa medzitym zmenil, po skonceni sa zopakuje.
    /// </summary>
    public Task AnalyzeAsync()
    {
        _delay.Stop();
        if (_running)
            _rerun = true;
        else
            _analysis = RunAsync();
        return _analysis;
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _delay.Dispose();
            _progressDelay.Dispose();
        }

        base.Dispose(disposing);
    }

    private async Task RunAsync()
    {
        _running = true;
        _percent = 0;
        UpdateActions();
        _progressDelay.Start();
        try
        {
            while (true)
            {
                _rerun = false;
                var version = _version;
                List<IProblem>? problems = null;
                Exception? error = null;
                try
                {
                    if (_analyze(_progress) is not { } analysis)
                    {
                        // ziadny grafikon
                        _pending = false;
                        ShowResult([]);
                        return;
                    }

                    problems = await analysis;
                }
                catch (Exception e)
                {
                    error = e;
                }

                if (IsDisposed)
                    return;
                if (version != _version)
                {
                    // grafikon sa pocas analyzy zmenil (chyba mohla byt len nasledok zmeny) - vysledok neplati
                    if (error is not null)
                        Log.Debug(error, "Analyza grafikonu zmeneneho pocas behu zlyhala");
                    if (_rerun)
                        continue;
                    return;
                }

                _pending = false;
                if (error is null)
                {
                    ShowResult(problems!);
                    return;
                }

                Log.Error(error, "Analyza grafikonu zlyhala");
                ShowResult([]);
                StatusText = string.Format(CultureInfo.CurrentCulture, Resources.Analysis_Failed, error.Message);
                return;
            }
        }
        finally
        {
            _running = false;
            _showProgress = false;
            _progressDelay.Stop();
            if (!IsDisposed)
            {
                ShowProgress(null);
                UpdateActions();
            }
        }
    }

    private void ShowResult(List<IProblem> problems)
    {
        StatusText = "";
        ShowProblems(problems.Select(problem => new ProblemRow(problem)));
    }

    // otvori okno, v ktorom sa problem opravi
    private void Open(IProblem problem)
    {
        if (Run(problem) is FixResult.Done)
            Done(problem);
        else
            Recheck(problem);
    }

    // program problem opravi sam
    private void Repair(IProblem problem)
    {
        var result = Run(problem);
        if (result is FixResult.Done)
        {
            Done(problem);
            return;
        }

        // null = vynimka, uz je ohlasena
        if (result is not null)
            Utils.ShowWarning(Resources.Analyzer_NotFixed);
        Recheck(problem);
    }

    // vysledok opravy; null = oprava spadla s vynimkou (ohlasena chybou)
    private static FixResult? Run(IProblem problem)
    {
        try
        {
            return problem.FixProblem();
        }
        catch (Exception e)
        {
            Log.Error(e, "Oprava problemu analyzy {Code} {Location} zlyhala", problem.Code, problem.Location);
            Utils.ShowError(string.Format(CultureInfo.CurrentCulture, Resources.Analyzer_FixError, e.Message));
            return null;
        }
    }

    // hned bez opraveneho - analyza po zmene grafikonu ukaze aj dosledky opravy
    private void Done(IProblem problem)
    {
        ShowResult([.. Rows.Cast<ProblemRow>().Select(row => row.Problem).Where(other => other != problem)]);
        _fixed(problem);
        Recheck(problem);
    }

    // okno mohlo zmenit aj udaje mimo grafikonu (stavovy diagram, nastavenia INISSu), ktore krok historie nezachyti
    private void Recheck(IProblem problem)
    {
        if (!problem.ChangesGrafikon)
            Changed();
    }
}
