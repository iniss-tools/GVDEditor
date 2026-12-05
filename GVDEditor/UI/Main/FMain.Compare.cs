using System.Globalization;
using ExControls;
using GVDEditor.Domain.Analysis;
using GVDEditor.Domain.Comparison;
using GVDEditor.Domain.Documents;
using GVDEditor.Domain.Entities;
using GVDEditor.Formats;
using GVDEditor.Properties;
using GVDEditor.UI.Compare;
using GVDEditor.UI.Settings;
using Serilog;
using ToolsCore.Forms.Compare;
using ToolsCore.Iniss.Comparison;
using ToolsCore.Tools;

namespace GVDEditor.UI.Main;

// porovnanie otvoreneho grafikonu s ulozenym stavom, inym grafikonom instalacie alebo grafikonom z priecinka (panel dole
// vedla analyzy)
internal partial class FMain
{
    // kluc panela v ulozenom rozlozeni (config.xml) - nemenit
    private const string ComparePanelKey = "Compare";

    private readonly ExDockPanel _comparePanel = new(ComparePanelKey, Resources.Panel_Compare);
    private readonly CompareView _compareView;
    private CompareSource? _compareSource;

    private CompareView CreateCompareView()
    {
        var view = new CompareView(() => _ctx.Config, () => SettingsWindow.SaveConfig(_ctx.Config));
        view.CompareRequested += (_, _) => ShowCompareGVD();
        view.ItemActivated += CompareItemActivated;
        return view;
    }

    // panel porovnania ide do jednej skupiny s analyzou (InitDocking)
    private void AddComparePanel()
    {
        _compareView.Dock = DockStyle.Fill;
        _comparePanel.Controls.Add(_compareView);
        _dock.AddPanel(_comparePanel, _analysisPanel);
        _dock.HidePanel(_comparePanel);
    }

    private void AttachCompareColumns()
    {
        GridColumns.Attach(_compareView.Grid, "Compare", () => _ctx.Config, () => SettingsWindow.SaveConfig(_ctx.Config));
        GridColumns.Attach(_compareView.ChangesGrid, "CompareChanges", () => _ctx.Config, () => SettingsWindow.SaveConfig(_ctx.Config));
    }

    /// <summary>
    /// Prikaz Porovnat grafikony: vyber, s cim porovnat, potom porovnanie na pozadi a panel s vysledkom.
    /// </summary>
    private void ShowCompareGVD()
    {
        if (!_grafikonLoaded || _ctx.Directory is not { } current)
            return;

        var others = _gvdDirs.Where(dir => !string.Equals(dir.Dir.FullPath, current.Dir.FullPath, StringComparison.OrdinalIgnoreCase)).ToList();
        using (var form = new FCompareSource(others, _compareSource))
        {
            if (form.ShowDialog(this) != DialogResult.OK)
                return;
            _compareSource = form.Source;
        }

        var source = _compareSource;
        _dock.ShowPanel(_comparePanel);
        _ = _compareView.CompareAsync(() => PrepareCompare(source));
    }

    /// <summary>
    /// Na vlakne okna opise otvoreny grafikon (aj s neulozenymi zmenami); druhy grafikon sa nacita a porovna na pozadi.
    /// </summary>
    private Func<CompareResult>? PrepareCompare(CompareSource source)
    {
        if (!_grafikonLoaded || _ctx.Directory is not { } current)
            return null;

        dgvTrains.EndEdit();
        var newGrafikon = GrafikonDescriber.Describe(string.Format(CultureInfo.CurrentCulture, Resources.Compare_Open, current.PeriodFormatted),
            current.GVD, _ctx.Document, _ctx.Workspace.TrainNames ?? [], current.Dir.FullPath, source.Settings, targets: true);
        var workspace = _ctx.Workspace;
        var currentPath = current.Dir.FullPath;
        Log.Information("Porovnanie grafikonu {Path} s {Source}", currentPath,
            source.Grafikon?.Dir.FullPath ?? source.Folder ?? "ulozenym stavom");

        return () =>
        {
            var path = source.Grafikon?.Dir.FullPath ?? source.Folder ?? currentPath;
            var gvd = ToolsCore.Iniss.Grafikon.InfoGvdFile.Read(path);
            var otherWorkspace = source.Folder is { } folder ? InstallationOf(folder, workspace) : workspace;
            var document = GrafikonRepository.Load(path, gvd, otherWorkspace, new LoadWarnings());
            var name = OldGrafikonName(source, gvd, path);
            var oldGrafikon = GrafikonDescriber.Describe(name, gvd, document, otherWorkspace.TrainNames ?? [], path, source.Settings, targets: false);
            return GrafikonComparer.Compare(oldGrafikon, newGrafikon);
        };
    }

    private static string OldGrafikonName(CompareSource source, GVDInfo gvd, string path)
    {
        var period = new GVDDirectory(new DirList { DirName = Path.GetFileName(path), FullPath = path }, gvd).PeriodFormatted;
        return source.IsSaved ? string.Format(CultureInfo.CurrentCulture, Resources.Compare_Saved, period)
            : source.Folder is not null ? string.Format(CultureInfo.CurrentCulture, Resources.Compare_Folder, period, path)
            : period;
    }

    /// <summary>
    /// Instalacia INISS, do ktorej patri grafikon z priecinka (zvukova banka, jazyky, nazvy vlakov); priecinok mimo
    /// instalacie (zaloha) sa cita s otvorenou instalaciou.
    /// </summary>
    private static InissWorkspace InstallationOf(string folder, InissWorkspace current)
    {
        // grafikon je priamo v DATA (instalacia je nad nim) alebo v jeho podpriecinku (instalacia je o dva vyssie)
        var parent = Directory.GetParent(folder);
        foreach (var dir in new[] { parent, parent?.Parent })
        {
            if (dir is null
                || !Directory.Exists(Path.Combine(dir.FullName, ToolsCore.Iniss.Grafikon.GvdFileConsts.DirRawbank))
                || !Directory.Exists(Path.Combine(dir.FullName, ToolsCore.Iniss.Grafikon.GvdFileConsts.DirData)))
                continue;

            if (string.Equals(Path.TrimEndingDirectorySeparator(dir.FullName), Path.TrimEndingDirectorySeparator(Path.GetFullPath(current.INISSDir)),
                    StringComparison.OrdinalIgnoreCase))
                return current;
            Log.Information("Grafikon {Folder} sa porovna s instalaciou {Installation}", folder, dir.FullName);
            return WorkspaceRepository.Load(dir.FullName, new LoadWarnings());
        }

        return current;
    }

    // dvojklik na polozku: vlak otvori okno vlaku, nastavenie stranku nastaveni stanice
    private void CompareItemActivated(object? sender, CompareItemEventArgs e)
    {
        if (!_grafikonLoaded)
            return;

        switch (e.Item.Target)
        {
            case Train train:
                var index = _ctx.Document.Trains.IndexOf(train);
                if (index < 0)
                    return;
                if (index < dgvTrains.RowCount && dgvTrains.Columns.GetFirstColumn(DataGridViewElementStates.Visible) is { } column)
                    dgvTrains.CurrentCell = dgvTrains.Rows[index].Cells[column.Index];
                ShowEditTrain(train, index);
                break;
            case SettingsTarget { Area: SettingsArea.StateDgm }:
                ShowStateDgm();
                break;
            case SettingsTarget target:
                ShowLocalSettings(SettingsPage(target.Area), select: target.Item);
                break;
        }
    }

    private static LocalSettingsPage SettingsPage(SettingsArea area) => area switch
    {
        SettingsArea.Tracks => LocalSettingsPage.Kolaje,
        SettingsArea.Platforms => LocalSettingsPage.Nastupistia,
        SettingsArea.Operators => LocalSettingsPage.Dopravcovia,
        SettingsArea.Stations => LocalSettingsPage.VlastneStanice,
        SettingsArea.Languages => LocalSettingsPage.JazykyHlaseni,
        SettingsArea.PhysicalTables => LocalSettingsPage.FyzickeTabule,
        SettingsArea.LogicalTables => LocalSettingsPage.LogickeTabule,
        SettingsArea.CatalogTables => LocalSettingsPage.KatalogoveTabule,
        SettingsArea.TabTab => LocalSettingsPage.TabTab,
        SettingsArea.TableTexts => LocalSettingsPage.Texty,
        SettingsArea.StateDgm => LocalSettingsPage.StavovyDiagram,
        _ => LocalSettingsPage.Grafikon
    };
}
