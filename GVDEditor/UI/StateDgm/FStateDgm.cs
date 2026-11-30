using System.Globalization;
using ExControls;
using GVDEditor.Domain.Editing;
using GVDEditor.Domain.Entities;
using GVDEditor.Formats;
using GVDEditor.TabTabEditor;
using GVDEditor.UI.Controls;
using GVDEditor.Properties;
using JetBrains.Annotations;
using ScintillaNET;
using Serilog;
using ToolsCore.Commands;
using ToolsCore.Icons;
using ToolsCore.Iniss.Expressions;
using ToolsCore.Iniss.StateDgm;
using ToolsCore.Iniss.Tools;
using ToolsCore.Tools;

namespace GVDEditor.UI.StateDgm;

/// <summary>
/// Editor stavoveho diagramu vlaku (StateDgm.txt): navigator (kategorie → stavy, vzhlady, casove body),
/// panel vlastnosti, akcie s tlacidlami a startery vybraneho stavu, kontrola diagramu a text suboru.
/// </summary>
public partial class FStateDgm : Form
{
    /// <summary>
    /// Kontext editora - nastavenia programu, instalacia INISS a otvoreny grafikon.
    /// </summary>
    private readonly EditorContext _ctx;
    private readonly CommandSet _commands = new();

    private const string TAG_HEADER = "header";
    private const string TAG_DESIGNS = "designs";

    // ikony uzlov stromu (nazvy z banky AppIcons)
    private const string IconFile = "flowchart";
    private const string IconDesigns = "color";
    private const string IconDesign = "button";
    private const string IconTimePoint = "clock";
    private const string IconCategories = "folder";
    private const string IconState = "train";
    private const string IconDeparture = "departure";
    private const string IconPassThrough = "pass-through";
    private const string IconArrival = "arrival";

    // ikony uzlov stromu (kluc obrazka = nazov ikony z banky)
    private static readonly string[] TreeIcons =
        [IconFile, IconDesigns, IconTimePoint, IconCategories, IconDeparture, IconPassThrough, IconArrival, IconState, IconDesign];

    private const string TAG_TIMEPOINTS = "timepoints";
    private const string TAG_CATEGORIES = "categories";

    private readonly string _dir;
    private readonly string _stationName;
    private readonly string _homeStationId;
    private StateDgmDiagram _d;
    private bool _dirty;
    private bool _textStale = true;

    private readonly SdHeaderEditor _headerEditor;
    private readonly SdCategoryEditor _categoryEditor;
    private readonly SdStateEditor _stateEditor;
    private readonly SdDesignEditor _designEditor;
    private readonly SdTimePointEditor _timePointEditor;
    private readonly SdEditorContext _sd;
    private readonly Label _emptyEditor = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = SystemColors.GrayText };

    private readonly System.Windows.Forms.Timer _validateTimer = new() { Interval = 500 };
    private readonly ExBindingList<ProblemRow> _problems = new() { Sortable = true };
    private readonly BindingList<EventRow> _eventRows = [];
    private readonly BindingList<StarterRow> _starterRows = [];
    private readonly ImageList _treeImages = new();

    private StateDgmCategory? _selCategory;
    private StateDgmState? _selState;
    private bool _suppressTree;
    private readonly Scintilla _sc;
    private readonly StateDgmGraphPanel _graph = new() { Dock = DockStyle.Fill };
    private readonly ToolStrip _graphBar = new() { GripStyle = ToolStripGripStyle.Hidden, Dock = DockStyle.Top };
    private readonly ToolStripButton _tsbAllEdges = new() { CheckOnClick = true, Checked = true, DisplayStyle = ToolStripItemDisplayStyle.Text };
    private readonly ToolStripLabel _graphLegend = new();
    private FStateDgmCalendar? _calendar;

    /// <summary>Znacka riadka s chybou syntaxe v rezime upravy textu.</summary>
    private const int ERROR_MARKER = 1;

    /// <summary>
    /// Rezim upravy textu: subor sa nedal rozlozit, zalozka Text je editovatelna a ostatne casti su vypnute,
    /// kym sa text neopravi (Nacitat text) alebo nenahradi predlohou.
    /// </summary>
    private bool _rawMode;

    /// <summary>Text suboru, ktory sa pri otvoreni nedal rozlozit (do FStateDgm_Load).</summary>
    private string? _rawText;

    /// <summary>Posledna chyba syntaxe textu v rezime upravy textu.</summary>
    private StateDgmParseException? _rawError;

    private bool _settingText;
    private readonly ToolStrip _rawBar = new() { GripStyle = ToolStripGripStyle.Hidden, Dock = DockStyle.Top, Visible = false };
    private readonly IconToolStripButton _tsbRawApply = new() { DisplayStyle = ToolStripItemDisplayStyle.ImageAndText, IconName = "checkmark" };
    private readonly IconToolStripLabel _rawInfo = new() { IconName = "status-error" };

    /// <summary>
    /// Otvori editor diagramu grafikonu.
    /// </summary>
    /// <param name="dir">Priecinok grafikonu.</param>
    internal FStateDgm(EditorContext context, GVDDirectory dir) : this(context, dir.Dir.FullPath, dir.GVD.ThisStation?.Name ?? dir.Dir.DirName, dir.GVD.ThisStation?.ID)
    {
    }

    /// <summary>
    /// Otvori editor diagramu v danom priecinku.
    /// </summary>
    /// <param name="dirPath">Priecinok grafikonu so suborom StateDgm.txt.</param>
    /// <param name="stationName">Meno stanice do titulku.</param>
    internal FStateDgm(EditorContext context, string dirPath, string stationName, string? homeStationId = null)
    {
        _ctx = context;
        InitializeComponent();
        this.ApplyThemeAndFonts();
        if (_ctx.UsingStyle.DarkTitleBar) ExTools.SetImmersiveDarkMode(Handle, true);

        _dir = dirPath;
        _stationName = stationName;
        _homeStationId = homeStationId ?? "";
        _sc = scText.Scintilla;
        SetupTextView();

        _sd = new SdEditorContext(new GvdExprSymbols(_ctx.Workspace, _ctx.Document),
            _ctx.Document.ReportTypes ?? [], _ctx.Config.Fonts.EditorFont);
        _headerEditor = new SdHeaderEditor(_sd);
        _categoryEditor = new SdCategoryEditor(_sd);
        _stateEditor = new SdStateEditor(_sd);
        _designEditor = new SdDesignEditor(_sd);
        _timePointEditor = new SdTimePointEditor(_sd);

        // kluce obrazkov uzlov su nazvy ikon z banky; strom uz ma farby temy
        IconImages.Fill(_treeImages, tvNav, TreeIcons);
        tvNav.ImageList = _treeImages;

        foreach (var ed in Editors)
        {
            ed.Dock = DockStyle.Fill;
            ed.Changed += Editor_Changed;
            ed.ReferencesRenamed += (_, _) => FillStateGrids();
        }

        // stlpce su v navrhu; AutoGenerateColumns navrhar neserializuje
        dgvEvents.AutoGenerateColumns = dgvStarters.AutoGenerateColumns = dgvProblems.AutoGenerateColumns = false;
        dgvEvents.DataSource = _eventRows;
        dgvStarters.DataSource = _starterRows;
        dgvProblems.DataSource = _problems;
        _validateTimer.Tick += (_, _) =>
        {
            _validateTimer.Stop();
            ValidateDiagram();
        };

        _d = LoadDiagram();
        SetupGraph();
        this.WhenThemeChanged(ApplySchemeColors);
    }

    /// <summary>
    /// Farby, ktore tema okna neprefarbi (text suboru, ikony stromu, graf) - po zmene schemy za behu.
    /// </summary>
    private void ApplySchemeColors()
    {
        ApplyTextViewTheme();
        IconImages.Fill(_treeImages, tvNav, TreeIcons);
        _graph.Scheme = _ctx.UsingStyle.ControlsColorScheme;
        _graph.DarkScrollBar = _ctx.UsingStyle.DarkScrollBar;
        _graph.Invalidate();
    }

    /// <summary>
    /// Zalozka Text suboru: Scintilla len na citanie, bez lexera, s cislami riadkov a farbami temy.
    /// </summary>
    private void SetupTextView()
    {
        const int sciSetilexer = 4033;
        _sc.DirectMessage(sciSetilexer, IntPtr.Zero, IntPtr.Zero);
        ApplyTextViewTheme();
        _sc.Margins[0].Width = _sc.TextWidth(Style.LineNumber, "99999");
        _sc.Margins[1].Width = 0;
        _sc.WrapMode = WrapMode.None;
        _sc.ReadOnly = true;

        // rezim upravy textu: podfarbenie riadka s chybou a lista s tlacidlom Nacitat text
        _sc.Markers[ERROR_MARKER].Symbol = MarkerSymbol.Background;
        _sc.TextChanged += (_, _) =>
        {
            if (!_rawMode || _settingText) return;
            _dirty = true;
            UpdateTitle();
        };
        _tsbRawApply.Text = Resources.FStateDgm_Text_Nacitat;
        _tsbRawApply.ToolTipText = Resources.FStateDgm_Text_NacitatTip;
        _commands.Add(GvdCommands.StateDgmApplyText, () => ApplyRawText(), () => _rawMode).Bind(_tsbRawApply);
        _commands.Add(GvdCommands.StateDgmSave, () => Save()).Bind(tsbSave);
        _commands.ApplyShortcuts(_ctx.Config.Shortcuts);
        _rawInfo.Click += (_, _) => GoToRawError();
        _rawBar.Items.Add(_tsbRawApply);
        _rawBar.Items.Add(new ToolStripSeparator());
        _rawBar.Items.Add(_rawInfo);
        tpText.Controls.Add(_rawBar);
        FormUtils.ChangeStyleOfControls(_ctx.UsingStyle, new Control[] { _rawBar });
    }

    /// <summary>
    /// Farby zalozky Text podla schemy - pri otvoreni aj po zmene schemy za behu.
    /// </summary>
    private void ApplyTextViewTheme()
    {
        var style = _ctx.UsingStyle;
        _sc.StyleResetDefault();
        var editorFont = _ctx.Config.Fonts.EditorFont;
        _sc.Styles[Style.Default].Font = editorFont.Name;
        _sc.Styles[Style.Default].SizeF = editorFont.SizeInPoints;
        _sc.Styles[Style.Default].BackColor = style.ControlsColorScheme.Box.BackColor;
        _sc.Styles[Style.Default].ForeColor = style.ControlsColorScheme.Box.ForeColor;
        _sc.StyleClearAll();
        _sc.Styles[Style.LineNumber].BackColor = style.ControlsColorScheme.Button.BackColor;
        _sc.Styles[Style.LineNumber].ForeColor = style.ControlsColorScheme.Button.ForeColor;
        _sc.CaretForeColor = style.ControlsColorScheme.Box.ForeColor;
        var highlight = style.ControlsColorScheme.Highlight;
        _sc.SetSelectionBackColor(true, highlight.BackColor);
        _sc.SetSelectionForeColor(true, highlight.ForeColor);
        scText.ApplyBorder(style);
        // aj spat na svetle - schema sa moze zmenit za behu (rezim Windows)
        var scrollTheme = style.DarkScrollBar ? WindowsTheme.DarkExplorer : WindowsTheme.Default;
        scText.VScrollBarControl.SetTheme(scrollTheme);
        scText.HScrollBarControl.SetTheme(scrollTheme);

        // riadok s chybou v rezime upravy textu
        var dark = style.ControlsColorScheme.Box.BackColor.GetBrightness() < 0.5f;
        _sc.Markers[ERROR_MARKER].SetBackColor(dark ? Color.FromArgb(0x6A, 0x24, 0x24) : Color.FromArgb(0xFF, 0xD0, 0xD0));
    }

    /// <summary>
    /// Zalozka Graf: panel grafu kategorie s listou (prepinac vsetkych prechodov, legenda).
    /// </summary>
    private void SetupGraph()
    {
        _tsbAllEdges.Text = Resources.FStateDgm_Graf_VsetkyPrechody;
        _tsbAllEdges.ToolTipText = Resources.FStateDgm_Graf_VsetkyPrechodyTip;
        _tsbAllEdges.CheckedChanged += (_, _) =>
        {
            _graph.ShowAllEdges = _tsbAllEdges.Checked;
            _graph.Invalidate();
        };
        _graphLegend.Text = Resources.FStateDgm_Graf_Legenda;
        _graphLegend.ForeColor = SystemColors.GrayText;
        _graphBar.Items.Add(_tsbAllEdges);
        _graphBar.Items.Add(new ToolStripSeparator());
        _graphBar.Items.Add(_graphLegend);
        _graph.Scheme = _ctx.UsingStyle.ControlsColorScheme;
        _graph.DarkScrollBar = _ctx.UsingStyle.DarkScrollBar;
        _graph.Font = Font;
        pnlGraph.Controls.Add(_graph);
        pnlGraph.Controls.Add(_graphBar);
        FormUtils.ChangeStyleOfControls(_ctx.UsingStyle, new Control[] { _graphBar });

        _graph.StateSelected += (_, st) =>
        {
            if (FindNode(st) is { } n && tvNav.SelectedNode != n) tvNav.SelectedNode = n;
        };
        _graph.TransitionRequested += (_, t) =>
        {
            if (FindNode(t.From) is { } n) tvNav.SelectedNode = n;
            EditEvent(null, t.To.Key);
        };
        _graph.EventActivated += (_, ev) =>
        {
            tcBottom.SelectedTab = tpEvents;
            SelectEventRow(ev);
            EditEvent(SelectedEventRow);
        };
    }

    private void RefreshGraph()
    {
        _graph.ShowCategory(_d, _selCategory, _selState);
    }

    private IEnumerable<SdEditorBase> Editors => [_headerEditor, _categoryEditor, _stateEditor, _designEditor, _timePointEditor];

    private StateDgmDiagram LoadDiagram()
    {
        try
        {
            var d = StateDgmFile.Read(_dir);
            if (d != null) return d;
            _dirty = true; // subor chyba - po ulozeni vznikne z predlohy
            return StateDgmDiagram.Parse(StateDgmFile.TemplateText(StateDgmTemplate.Slovak));
        }
        catch (StateDgmParseException e)
        {
            // text sa otvori na opravu (FStateDgm_Load); model je dovtedy prazdny
            var path = StateDgmFile.PathOf(_dir);
            ExMessageBox.Show(string.Format(CultureInfo.CurrentCulture, Resources.FStateDgm_SuborChyba, path, e.Line + 1, e.Message), Resources.FStateDgm_SuborChyba_Nadpis,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _rawText = File.ReadAllText(path, Encodings.Win1250);
            _rawError = e;
            return new StateDgmDiagram();
        }
    }

    #region Rezim upravy textu

    /// <summary>Otvori text, ktory sa nedal rozlozit, na upravu; ostatne casti editora vypne.</summary>
    private void EnterRawMode(string text)
    {
        tvNav.SelectedNode = null;
        ShowSelection(null);
        SetRawMode(true);
        _settingText = true;
        _sc.ReadOnly = false;
        _sc.Text = text;
        _sc.EmptyUndoBuffer();
        _settingText = false;
        _textStale = false;
        tcCenter.SelectedTab = tpText;
        ShowRawError();
    }

    private void SetRawMode(bool raw)
    {
        _rawMode = raw;
        _rawBar.Visible = raw;
        _sc.ReadOnly = !raw;
        if (!raw)
        {
            _rawError = null;
            _sc.MarkerDeleteAll(ERROR_MARKER);
        }

        // zoznam problemov ostava (chyba syntaxe), zvysok pracuje nad modelom
        tvNav.Enabled = pnlProps.Enabled = tpGraph.Enabled = tpEvents.Enabled = tpStarters.Enabled = !raw;
        tsddNew.Enabled = tsbCalendar.Enabled = !raw;
        if (raw) tcBottom.SelectedTab = tpProblems;
    }

    /// <summary>Oznaci riadok s chybou, vypise ju v liste, stavovom riadku a zozname problemov.</summary>
    private void ShowRawError()
    {
        _sc.MarkerDeleteAll(ERROR_MARKER);
        _problems.RaiseListChangedEvents = false;
        _problems.Clear();
        if (_rawError != null)
        {
            var line = Math.Clamp(_rawError.Line, 0, Math.Max(0, _sc.Lines.Count - 1));
            _sc.Lines[line].MarkerAdd(ERROR_MARKER);
            _rawInfo.Text = string.Format(CultureInfo.CurrentCulture, Resources.FStateDgm_Text_Chyba, line + 1, _rawError.Message);
            _problems.Add(new ProblemRow(new StateDgmDiagnostic(ExprSeverity.Error, StateDgmDiagnosticCode.Syntax, _rawError.Message, StateDgmLocation.Root)
            {
                Path = string.Format(CultureInfo.CurrentCulture, Resources.FStateDgm_Text_Riadok, line + 1)
            }));
            GoToRawError();
        }

        _problems.RaiseListChangedEvents = true;
        _problems.ResetBindings();
        tpProblems.Text = $"{Resources.FStateDgm_Problemy} ({_problems.Count})";
        tsslStatus.Text = Resources.FStateDgm_Text_Rezim;
    }

    private void GoToRawError()
    {
        if (_rawError == null) return;
        tcCenter.SelectedTab = tpText;
        var line = Math.Clamp(_rawError.Line, 0, Math.Max(0, _sc.Lines.Count - 1));
        _sc.Lines[line].Goto();
        _sc.Lines[line].EnsureVisible();
        _sc.Focus();
    }

    /// <summary>
    /// Rozlozi upraveny text; ak je bez chyby syntaxe, prepne editor do bezneho rezimu nad modelom.
    /// </summary>
    /// <returns>true, ked sa text rozlozil.</returns>
    private bool ApplyRawText()
    {
        StateDgmDiagram d;
        try
        {
            d = StateDgmDiagram.Parse(_sc.Text);
        }
        catch (StateDgmParseException e)
        {
            _rawError = e;
            ShowRawError();
            return false;
        }

        _d = d;
        SetRawMode(false);
        _textStale = true;
        BuildTree();
        tvNav.SelectedNode = FirstStateNode() ?? tvNav.Nodes[0];
        ValidateDiagram();
        return true;
    }

    #endregion

    private void FStateDgm_Load(object sender, EventArgs e)
    {
        // rozlozenie: navigator vlavo (pevny), vlastnosti vpravo (pevne), dolne mriezky ~ tretina vysky
        scMain.FixedPanel = FixedPanel.Panel1;
        scRight.FixedPanel = FixedPanel.Panel2;
        scMain.SplitterDistance = LogicalToDeviceUnits(280);
        scRight.SplitterDistance = Math.Max(200, scRight.Width - LogicalToDeviceUnits(430));
        scOuter.SplitterDistance = Math.Max(200, scOuter.Height * 62 / 100);

        UpdateTitle();
        BuildTree();
        if (tvNav.Nodes.Count > 0) tvNav.SelectedNode = FirstStateNode() ?? tvNav.Nodes[0];
        if (_rawText != null)
        {
            EnterRawMode(_rawText);
            _rawText = null;
        }
        else
        {
            ValidateDiagram();
        }
    }

    #region Strom

    private void BuildTree(object? select = null)
    {
        _suppressTree = true;
        tvNav.BeginUpdate();
        tvNav.Nodes.Clear();

        tvNav.Nodes.Add(new TreeNode(Resources.FStateDgm_Diagram) { ImageKey = IconFile, SelectedImageKey = IconFile, Tag = TAG_HEADER });

        var designs = new TreeNode(Resources.FStateDgm_Vzhlady) { ImageKey = IconDesigns, SelectedImageKey = IconDesigns, Tag = TAG_DESIGNS };
        foreach (var d in _d.Designs)
            designs.Nodes.Add(new TreeNode(d.Key) { ImageKey = IconDesign, SelectedImageKey = IconDesign, Tag = d });
        tvNav.Nodes.Add(designs);

        var tps = new TreeNode(Resources.FStateDgm_CasoveBody) { ImageKey = IconTimePoint, SelectedImageKey = IconTimePoint, Tag = TAG_TIMEPOINTS };
        foreach (var k in StateDgmKeys.BuiltInTimePoints)
            tps.Nodes.Add(new TreeNode($"{k} {Resources.FStateDgm_Zabudovany}") { ImageKey = IconTimePoint, SelectedImageKey = IconTimePoint, Tag = k, ForeColor = SystemColors.GrayText });
        foreach (var t in _d.TimePoints)
            tps.Nodes.Add(new TreeNode(TimePointText(t)) { ImageKey = IconTimePoint, SelectedImageKey = IconTimePoint, Tag = t });
        tvNav.Nodes.Add(tps);

        var cats = new TreeNode(Resources.FStateDgm_Kategorie) { ImageKey = IconCategories, SelectedImageKey = IconCategories, Tag = TAG_CATEGORIES };
        foreach (var c in _d.Categories)
        {
            var cn = new TreeNode(CategoryText(c)) { ImageKey = CategoryImage(c), SelectedImageKey = CategoryImage(c), Tag = c };
            foreach (var s in c.States)
            {
                var sn = new TreeNode(StateText(s)) { ImageKey = IconState, SelectedImageKey = IconState, Tag = s };
                foreach (var t in s.TimePoints)
                    sn.Nodes.Add(new TreeNode(TimePointText(t)) { ImageKey = IconTimePoint, SelectedImageKey = IconTimePoint, Tag = t });
                cn.Nodes.Add(sn);
            }

            cats.Nodes.Add(cn);
        }

        tvNav.Nodes.Add(cats);
        tvNav.ExpandAll();
        tvNav.EndUpdate();
        _suppressTree = false;

        if (select != null && FindNode(select) is { } n)
        {
            tvNav.SelectedNode = n;
            n.EnsureVisible();
        }
        else if (tvNav.SelectedNode == null && tvNav.Nodes.Count > 0)
        {
            tvNav.SelectedNode = tvNav.Nodes[0];
        }
    }

    private TreeNode? FirstStateNode()
    {
        foreach (TreeNode root in tvNav.Nodes)
            if (Equals(root.Tag, TAG_CATEGORIES))
                foreach (TreeNode cat in root.Nodes)
                    if (cat.Nodes.Count > 0)
                        return cat.Nodes[0];
        return null;
    }

    // zakladna kolekcia stromu - ExTreeView.Nodes je obal s viditelnymi uzlami (vsetky su viditelne)
    private TreeNode? FindNode(object tag) => FindNode(((TreeView)tvNav).Nodes, tag);

    private static TreeNode? FindNode(TreeNodeCollection nodes, object tag)
    {
        foreach (TreeNode n in nodes)
        {
            if (ReferenceEquals(n.Tag, tag) || (tag is string s && Equals(n.Tag, s))) return n;
            if (FindNode(n.Nodes, tag) is { } f) return f;
        }

        return null;
    }

    private static string CategoryText(StateDgmCategory c) => c.Name.Length > 0 ? c.Name : c.Key;
    private static string CategoryImage(StateDgmCategory c) => c.Icon % 3 is 1 ? IconPassThrough : c.Icon % 3 is 2 ? IconArrival : IconDeparture;
    private static string StateText(StateDgmState s) => s.Name.Length > 0 && s.Name != s.Key ? $"{s.Key} ({s.Name})" : s.Key;
    private static string TimePointText(StateDgmTimePoint t) => t.Key.Length > 0 ? t.Key : "?";

    private void RefreshSelectedNodeText()
    {
        var n = tvNav.SelectedNode;
        if (n == null) return;
        var text = n.Tag switch
        {
            StateDgmCategory c => CategoryText(c),
            StateDgmState s => StateText(s),
            StateDgmDesign d => d.Key,
            StateDgmTimePoint t => TimePointText(t),
            _ => n.Text
        };
        if (n.Text != text) n.Text = text;
        if (n.Tag is StateDgmCategory cat)
            n.ImageKey = n.SelectedImageKey = CategoryImage(cat);
    }

    private void tvNav_AfterSelect(object sender, TreeViewEventArgs e)
    {
        if (_suppressTree) return;
        ShowSelection(e.Node?.Tag);
    }

    private void ShowSelection(object? tag)
    {
        _selCategory = null;
        _selState = null;
        Control editor;
        switch (tag)
        {
            case StateDgmCategory c:
                _selCategory = c;
                _categoryEditor.Bind(c);
                editor = _categoryEditor;
                break;
            case StateDgmState s:
                _selState = s;
                _selCategory = _d.Categories.FirstOrDefault(c => c.States.Contains(s));
                _stateEditor.Bind(_d, s);
                editor = _stateEditor;
                break;
            case StateDgmDesign d:
                _designEditor.Bind(_d, d);
                editor = _designEditor;
                break;
            case StateDgmTimePoint t:
                var owner = _d.Categories.SelectMany(c => c.States).FirstOrDefault(s => s.TimePoints.Contains(t));
                _selState = owner;
                _timePointEditor.Bind(_d, t,_d.AllTimePointKeys.Concat(owner?.TimePoints.Select(x => x.Key) ?? []));
                editor = _timePointEditor;
                break;
            case string str when str == TAG_HEADER:
                _headerEditor.Bind(_d);
                editor = _headerEditor;
                break;
            case string str when str != TAG_HEADER && !str.StartsWith('#'):
                _emptyEditor.Text = "";
                editor = _emptyEditor;
                break;
            default:
                _emptyEditor.Text = tag as string ?? "";
                editor = _emptyEditor;
                break;
        }

        if (!pnlProps.Controls.Contains(editor))
        {
            pnlProps.SuspendLayout();
            pnlProps.Controls.Clear();
            FormUtils.ChangeStyleOfControls(_ctx.UsingStyle, new[] { editor });
            editor.Font = Font;
            pnlProps.Controls.Add(editor);
            pnlProps.ResumeLayout();
        }

        FillStateGrids();
        UpdateToolbar();
    }

    private void UpdateToolbar()
    {
        var tag = tvNav.SelectedNode?.Tag;
        tsmiNewState.Enabled = _selCategory != null;
        tsbDelete.Enabled = tag is StateDgmCategory or StateDgmState or StateDgmDesign or StateDgmTimePoint;
        tsbUp.Enabled = tsbDown.Enabled = tsbDelete.Enabled;
        tsbEvAdd.Enabled = tsbStAdd.Enabled = _selState != null;
        dgvEvents_SelectionChanged(this, EventArgs.Empty);
        dgvStarters_SelectionChanged(this, EventArgs.Empty);
        RefreshGraph();
    }

    #endregion

    #region Zmeny a kontrola

    private void Editor_Changed(object? sender, EventArgs e)
    {
        MarkDirty();
        RefreshSelectedNodeText();
        _graph.Rebuild(_selState);
    }

    private void MarkDirty()
    {
        _dirty = true;
        _textStale = true;
        UpdateTitle();
        _validateTimer.Stop();
        _validateTimer.Start();
    }

    private void UpdateTitle()
    {
        Text = string.Format(CultureInfo.CurrentCulture, Resources.FStateDgm_Title, _stationName) + (_dirty ? " *" : "");
    }

    private void ValidateDiagram()
    {
        if (_rawMode)
        {
            ShowRawError();
            return;
        }

        var diags = StateDgmValidator.Validate(_d, new StateDgmValidationOptions
        {
            ReportKeys = _sd.ReportKeys.Count > 0 ? _sd.ReportKeys : null,
            Symbols = _sd.Symbols
        });
        _problems.RaiseListChangedEvents = false;
        _problems.Clear();
        foreach (var d in diags) _problems.Add(new ProblemRow(d));
        _problems.RaiseListChangedEvents = true;
        _problems.ResetBindings();

        var errors = diags.Count(x => x.IsError);
        var warnings = diags.Count(x => x.Severity == ExprSeverity.Warning);
        var infos = diags.Count - errors - warnings;
        tsslStatus.Text = diags.Count == 0 ? Resources.FStateDgm_BezProblemov : string.Format(CultureInfo.CurrentCulture, Resources.FStateDgm_PocetProblemov, errors, warnings, infos);
        tpProblems.Text = diags.Count == 0 ? Resources.FStateDgm_Problemy : $"{Resources.FStateDgm_Problemy} ({diags.Count})";

        if (tcCenter.SelectedTab == tpText) RefreshText();
        _calendar?.RefreshPreview();
    }

    private void RefreshText()
    {
        if (!_textStale || _rawMode) return;
        _sc.ReadOnly = false;
        _sc.Text = _d.ToText();
        _sc.ReadOnly = true;
        _textStale = false;
    }

    private void tcCenter_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (tcCenter.SelectedTab == tpText) RefreshText();
    }

    private void tsbCheck_Click(object sender, EventArgs e)
    {
        if (_rawMode) ApplyRawText();
        else ValidateDiagram();
        tcBottom.SelectedTab = tpProblems;
    }

    #endregion

    #region Ulozenie

    private bool Save()
    {
        // text s chybou syntaxe sa po potvrdeni ulozi tak, ako je; opraveny text sa ulozi cez model
        if (_rawMode && !ApplyRawText())
        {
            if (Utils.ShowWarning(string.Format(CultureInfo.CurrentCulture, Resources.FStateDgm_UlozitText, _rawError!.Line + 1, _rawError.Message), MessageBoxButtons.YesNo) != DialogResult.Yes)
                return false;
            try
            {
                StateDgmFile.WriteText(_dir, _ctx.Workspace.DataDir, _sc.Text);
                Log.Information("Stavovy diagram grafikonu {Directory} ulozeny ako text s chybou syntaxe na riadku {Line}", _dir, _rawError.Line + 1);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                Log.Error(e, "Stavovy diagram grafikonu {Directory} sa nepodarilo ulozit", _dir);
                Utils.ShowError(e.Message);
                return false;
            }

            _dirty = false;
            UpdateTitle();
            tsslStatus.Text = string.Format(CultureInfo.CurrentCulture, Resources.FStateDgm_Ulozene, DateTime.Now.ToShortTimeString()) + "  –  " + Resources.FStateDgm_Text_Rezim;
            return true;
        }

        ValidateDiagram();
        var errors = _problems.Count(p => p.Diagnostic.IsError);
        if (errors > 0 && Utils.ShowWarning(string.Format(CultureInfo.CurrentCulture, Resources.FStateDgm_UlozitSChybami, errors), MessageBoxButtons.YesNo) != DialogResult.Yes)
        {
            tcBottom.SelectedTab = tpProblems;
            return false;
        }

        try
        {
            StateDgmFile.Write(_dir, _ctx.Workspace.DataDir, _d);
            Log.Information("Stavovy diagram grafikonu {Directory} ulozeny", _dir);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Error(e, "Stavovy diagram grafikonu {Directory} sa nepodarilo ulozit", _dir);
            Utils.ShowError(e.Message);
            return false;
        }

        _dirty = false;
        UpdateTitle();
        tsslStatus.Text = string.Format(CultureInfo.CurrentCulture, Resources.FStateDgm_Ulozene, DateTime.Now.ToShortTimeString()) + "  –  " + tsslStatus.Text;
        return true;
    }

    /// <inheritdoc />
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData) =>
        _commands.ProcessShortcut(keyData) || base.ProcessCmdKey(ref msg, keyData);

    private void FStateDgm_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (!_dirty) return;
        switch (Utils.ShowQuestion(Resources.FStateDgm_NeulozeneZmeny, MessageBoxButtons.YesNoCancel))
        {
            case DialogResult.Yes:
                if (!Save()) e.Cancel = true;
                break;
            case DialogResult.Cancel:
                e.Cancel = true;
                break;
        }
    }

    #endregion

    #region Pridanie, odstranenie, poradie

    private void tsmiNewCategory_Click(object sender, EventArgs e) => Added(StateDgmEditing.AddCategory(_d, Resources.FStateDgm_NovaKategoria));

    private void tsmiNewState_Click(object sender, EventArgs e)
    {
        if (_selCategory != null)
            Added(StateDgmEditing.AddState(_selCategory, _selState));
    }

    private void tsmiNewDesign_Click(object sender, EventArgs e) => Added(StateDgmEditing.AddDesign(_d));

    private void tsmiNewTimePoint_Click(object sender, EventArgs e) => Added(StateDgmEditing.AddTimePoint(_d, _selState));

    private void Added(object item)
    {
        MarkDirty();
        BuildTree(item);
    }

    private void tsbDelete_Click(object sender, EventArgs e)
    {
        var tag = tvNav.SelectedNode?.Tag;
        var name = tag switch
        {
            StateDgmCategory c => CategoryText(c),
            StateDgmState s => StateText(s),
            StateDgmDesign d => d.Key,
            StateDgmTimePoint t => t.Key,
            _ => null
        };
        if (name == null) return;
        if (Utils.ShowQuestion(string.Format(CultureInfo.CurrentCulture, Resources.FStateDgm_OdstranitOtazka, name)) != DialogResult.Yes) return;

        // po odstraneni sa vyberie vlastnik polozky, inak jej skupina v strome
        var select = StateDgmEditing.Remove(_d, tag!) ?? tag switch
        {
            StateDgmCategory => TAG_CATEGORIES,
            StateDgmDesign => TAG_DESIGNS,
            _ => (object)TAG_TIMEPOINTS
        };

        MarkDirty();
        BuildTree(select);
    }

    private void tsbUp_Click(object sender, EventArgs e) => Move(-1);

    private void tsbDown_Click(object sender, EventArgs e) => Move(1);

    private new void Move(int delta)
    {
        var tag = tvNav.SelectedNode?.Tag;
        if (tag == null || !StateDgmEditing.Move(_d, tag, delta, _selState)) return;
        MarkDirty();
        BuildTree(tag);
    }

    private void tsmiTpl_Click(object sender, EventArgs e)
    {
        var (template, name) = sender == tsmiTplCZ ? (StateDgmTemplate.Czech, Resources.FStateDgm_PredlohaCZ)
            : sender == tsmiTplGtn ? (StateDgmTemplate.SlovakGtn, Resources.FStateDgm_PredlohaGtn)
            : sender == tsmiTplGtnCZ ? (StateDgmTemplate.CzechGtn, Resources.FStateDgm_PredlohaGtnCZ)
            : (StateDgmTemplate.Slovak, Resources.FStateDgm_PredlohaSK);
        if (Utils.ShowQuestion(string.Format(CultureInfo.CurrentCulture, Resources.FStateDgm_PredlohaOtazka, name)) != DialogResult.Yes) return;
        _d = StateDgmDiagram.Parse(StateDgmFile.TemplateText(template));
        if (_rawMode) SetRawMode(false);
        MarkDirty();
        BuildTree();
        tvNav.SelectedNode = FirstStateNode() ?? tvNav.Nodes[0];
        ValidateDiagram();
    }

    #endregion

    #region Akcie a startery vybraneho stavu

    private void FillStateGrids()
    {
        _eventRows.RaiseListChangedEvents = false;
        _starterRows.RaiseListChangedEvents = false;
        _eventRows.Clear();
        _starterRows.Clear();
        if (_selState != null)
        {
            var used = new HashSet<StateDgmEvent>();
            foreach (var c in _selState.Controls.OrderBy(c => c.CtrlId))
            {
                var ev = _selState.Events.FirstOrDefault(x => x.Key == c.EventKey && !used.Contains(x));
                if (ev != null) used.Add(ev);
                _eventRows.Add(new EventRow(ev, c));
            }

            foreach (var ev in _selState.Events.Where(x => !used.Contains(x)))
                _eventRows.Add(new EventRow(ev, null));
            foreach (var st in _selState.Starters)
                _starterRows.Add(new StarterRow(st));
        }

        _eventRows.RaiseListChangedEvents = true;
        _starterRows.RaiseListChangedEvents = true;
        _eventRows.ResetBindings();
        _starterRows.ResetBindings();
        tpEvents.Text = _selState == null ? Resources.FStateDgm_AkcieTlacidla : $"{Resources.FStateDgm_AkcieTlacidla} ({_eventRows.Count})";
        tpStarters.Text = _selState == null || _starterRows.Count == 0 ? Resources.FStateDgm_Startery : $"{Resources.FStateDgm_Startery} ({_starterRows.Count})";
    }

    private EventRow? SelectedEventRow => dgvEvents.CurrentRow?.DataBoundItem as EventRow;
    private StarterRow? SelectedStarterRow => dgvStarters.CurrentRow?.DataBoundItem as StarterRow;

    private void dgvEvents_SelectionChanged(object sender, EventArgs e)
    {
        var has = SelectedEventRow != null && _selState != null;
        tsbEvEdit.Enabled = tsbEvDelete.Enabled = has;
        tsbEvUp.Enabled = has && dgvEvents.CurrentRow!.Index > 0;
        tsbEvDown.Enabled = has && dgvEvents.CurrentRow!.Index < _eventRows.Count - 1;
    }

    private void dgvStarters_SelectionChanged(object sender, EventArgs e)
    {
        tsbStEdit.Enabled = tsbStDelete.Enabled = SelectedStarterRow != null && _selState != null;
    }

    private void dgvEvents_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) EditEvent(SelectedEventRow);
    }

    private void dgvStarters_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) EditStarter(SelectedStarterRow?.Starter);
    }

    private void tsbEvAdd_Click(object sender, EventArgs e) => EditEvent(null);

    private void tsbEvEdit_Click(object sender, EventArgs e) => EditEvent(SelectedEventRow);

    private void EditEvent(EventRow? row, string? nextState = null)
    {
        if (_selState == null || _selCategory == null) return;
        var ev = row?.Event ?? StateDgmEditing.NewEvent(_selState, nextState);
        var control = row?.Control;
        var isNew = row?.Event == null;

        var editor = new SdEventEditor(_sd);
        var nextId = _selState.Controls.Count == 0 ? 0 : _selState.Controls.Max(c => c.CtrlId) + 1;
        editor.Bind(ev, control, _selCategory.States.Select(s => s.Key), _d.Designs.Select(d => d.Key), nextId);
        using var dlg = new FStateDgmItem(Resources.FStateDgm_Akcia_Titul, editor, 520, 640);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        var oldKey = ev.Key;
        var newControl = editor.Apply(ev, control);
        if (isNew) _selState.Events.Add(ev);
        if (control != null && newControl == null) _selState.Controls.Remove(control);
        if (control == null && newControl != null) _selState.Controls.Add(newControl);
        if (!isNew && oldKey != ev.Key)
        {
            // dalsie tlacidla a startery stavu so starym klucom; tlacidlo riadka uz ma novy kluc z Apply - pocas
            // prenosu patri medzi odkazy stareho kluca (inak by ho prenos bral ako cudzi odkaz na novy kluc)
            if (newControl != null) newControl.EventKey = oldKey;
            StateDgmRename.TryRenameEvent(_d, ev, oldKey, out _);
            if (newControl != null) newControl.EventKey = ev.Key;
        }

        MarkDirty();
        FillStateGrids();
        _stateEditor.RefreshControls();
        SelectEventRow(ev);
    }

    private void SelectEventRow(StateDgmEvent ev)
    {
        foreach (DataGridViewRow r in dgvEvents.Rows)
            if (r.DataBoundItem is EventRow er && er.Event == ev)
            {
                dgvEvents.CurrentCell = r.Cells[0];
                break;
            }
    }

    private void tsbEvDelete_Click(object sender, EventArgs e)
    {
        var row = SelectedEventRow;
        if (row == null || _selState == null) return;
        if (Utils.ShowQuestion(string.Format(CultureInfo.CurrentCulture, Resources.FStateDgm_OdstranitOtazka, row.Key)) != DialogResult.Yes) return;
        if (row.Event != null) _selState.Events.Remove(row.Event);
        if (row.Control != null) _selState.Controls.Remove(row.Control);
        MarkDirty();
        FillStateGrids();
        _stateEditor.RefreshControls();
    }

    private void tsbEvUp_Click(object sender, EventArgs e) => MoveEvent(-1);

    private void tsbEvDown_Click(object sender, EventArgs e) => MoveEvent(1);

    private void MoveEvent(int delta)
    {
        var row = SelectedEventRow;
        if (row == null || _selState == null || dgvEvents.CurrentRow == null) return;
        var idx = dgvEvents.CurrentRow.Index;
        var other = idx + delta;
        if (other < 0 || other >= _eventRows.Count) return;
        var target = _eventRows[other];

        StateDgmEditing.SwapEvents(_selState, (row.Event, row.Control), (target.Event, target.Control));

        MarkDirty();
        FillStateGrids();
        _stateEditor.RefreshControls();
        if (row.Event != null) SelectEventRow(row.Event);
    }

    private void tsbStAdd_Click(object sender, EventArgs e) => EditStarter(null);

    private void tsbStEdit_Click(object sender, EventArgs e) => EditStarter(SelectedStarterRow?.Starter);

    private void EditStarter(StateDgmStarter? starter)
    {
        if (_selState == null) return;
        var isNew = starter == null;
        starter ??= StateDgmEditing.NewStarter(_selState);
        var editor = new SdStarterEditor(_sd);
        editor.Bind(starter, _selState.Events.Select(x => x.Key), _d.AllTimePointKeys.Concat(_selState.TimePoints.Select(t => t.Key)));
        using var dlg = new FStateDgmItem(Resources.FStateDgm_Starter_Titul, editor, 520, 520);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        editor.Apply(starter);
        if (isNew) _selState.Starters.Add(starter);
        MarkDirty();
        FillStateGrids();
    }

    private void tsbStDelete_Click(object sender, EventArgs e)
    {
        var row = SelectedStarterRow;
        if (row == null || _selState == null) return;
        if (Utils.ShowQuestion(string.Format(CultureInfo.CurrentCulture, Resources.FStateDgm_OdstranitOtazka, row.Key)) != DialogResult.Yes) return;
        _selState.Starters.Remove(row.Starter);
        MarkDirty();
        FillStateGrids();
    }

    #endregion

    #region Problemy

    private void dgvProblems_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex != cProbType.Index || e.RowIndex < 0) return;
        if (dgvProblems.Rows[e.RowIndex].DataBoundItem is not ProblemRow pr) return;
        e.Value = pr.Diagnostic.Severity switch
        {
            ExprSeverity.Error => IconImages.For(dgvProblems, "status-error"),
            ExprSeverity.Warning => IconImages.For(dgvProblems, "status-warning"),
            _ => IconImages.For(dgvProblems, "status-info")
        };
        e.FormattingApplied = true;
    }

    private void dgvProblems_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvProblems.Rows[e.RowIndex].DataBoundItem is not ProblemRow pr) return;
        if (pr.Diagnostic.Code == StateDgmDiagnosticCode.Syntax) GoToRawError();
        else GoTo(pr.Diagnostic.Location);
    }

    private void GoTo(StateDgmLocation loc)
    {
        object? target = loc.Kind switch
        {
            StateDgmElementKind.Diagram => TAG_HEADER,
            StateDgmElementKind.Design => _d.Designs.ElementAtOrDefault(loc.Index),
            StateDgmElementKind.TimePoint when loc.Category < 0 => _d.TimePoints.ElementAtOrDefault(loc.Index),
            StateDgmElementKind.TimePoint => StateAt(loc)?.TimePoints.ElementAtOrDefault(loc.Index),
            StateDgmElementKind.Category => _d.Categories.ElementAtOrDefault(loc.Category),
            _ => StateAt(loc)
        };
        if (target == null) return;
        if (FindNode(target) is { } n)
        {
            tvNav.SelectedNode = n;
            n.EnsureVisible();
        }

        switch (loc.Kind)
        {
            case StateDgmElementKind.Event when _selState != null:
                tcBottom.SelectedTab = tpEvents;
                if (_selState.Events.ElementAtOrDefault(loc.Index) is { } ev) SelectEventRow(ev);
                break;
            case StateDgmElementKind.Control when _selState != null:
                tcBottom.SelectedTab = tpEvents;
                if (_selState.Controls.ElementAtOrDefault(loc.Index) is { } c)
                    foreach (DataGridViewRow r in dgvEvents.Rows)
                        if (r.DataBoundItem is EventRow er && er.Control == c)
                        {
                            dgvEvents.CurrentCell = r.Cells[0];
                            break;
                        }

                break;
            case StateDgmElementKind.Starter when _selState != null:
                tcBottom.SelectedTab = tpStarters;
                if (loc.Index >= 0 && loc.Index < dgvStarters.Rows.Count) dgvStarters.CurrentCell = dgvStarters.Rows[loc.Index].Cells[0];
                break;
        }
    }

    private StateDgmState? StateAt(StateDgmLocation loc) => _d.Categories.ElementAtOrDefault(loc.Category)?.States.ElementAtOrDefault(loc.State);

    private void tsbCalendar_Click(object sender, EventArgs e)
    {
        if (_calendar is { IsDisposed: false })
        {
            _calendar.Activate();
            return;
        }

        _calendar = new FStateDgmCalendar(_ctx, () => _d, HomeStationId());
        _calendar.StateSelected += (_, st) =>
        {
            if (FindNode(st) is { } n && tvNav.SelectedNode != n) tvNav.SelectedNode = n;
        };
        _calendar.FormClosed += (_, _) => _calendar = null;
        _calendar.Show(this);
    }

    private int HomeStationId() => int.TryParse(_homeStationId, out var id) ? id : 0;

    #endregion

    #region Riadky mriezok

    /// <summary>Riadok zoznamu problemov (vlastnosti su DataPropertyName stlpcov).</summary>
    [UsedImplicitly(ImplicitUseTargetFlags.Members)]
    internal sealed class ProblemRow(StateDgmDiagnostic diagnostic)
    {
        public StateDgmDiagnostic Diagnostic { get; } = diagnostic;

        public int Severity => Diagnostic.Severity switch
        {
            ExprSeverity.Error => 0,
            ExprSeverity.Warning => 1,
            _ => 2
        };

        public string Code => Diagnostic.Code.ToString();
        public string Path => Diagnostic.Path;
        public string Message => Diagnostic.Message;
    }

    /// <summary>Riadok akcie s jej tlacidlom.</summary>
    [UsedImplicitly(ImplicitUseTargetFlags.Members)]
    internal sealed class EventRow(StateDgmEvent? ev, StateDgmControl? control)
    {
        public StateDgmEvent? Event { get; } = ev;
        public StateDgmControl? Control { get; } = control;

        public string CtrlId => Control?.CtrlId.ToString(CultureInfo.CurrentCulture) ?? Resources.FStateDgm_BezTlacidla;
        public string Design => Control?.DesignKey ?? "";
        public string Key => Event?.Key ?? Control?.EventKey ?? "";
        public string Class => Event?.Class ?? "";
        public string NextState => Event?.NextState ?? "";
        public string ReportKey => Event?.ReportKey ?? "";
        public string Dialog => Event?.Dialog ?? "";
    }

    /// <summary>Riadok startera.</summary>
    [UsedImplicitly(ImplicitUseTargetFlags.Members)]
    internal sealed class StarterRow(StateDgmStarter starter)
    {
        public StateDgmStarter Starter { get; } = starter;
        public string Key => Starter.Key;
        public string EventKey => Starter.EventKey;
        public string Text => SdStarterEditor.Sentence(Starter);
    }

    #endregion
}