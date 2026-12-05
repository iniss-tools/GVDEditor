using System.Globalization;
using GVDEditor.Domain.Entities;
using GVDEditor.Properties;
using Serilog;
using ToolsCore.Tools;

namespace GVDEditor.UI.Compare;

/// <summary>
/// Vyber, s cim porovnat otvoreny grafikon - ulozeny stav, iny grafikon instalacie alebo grafikon z priecinka.
/// </summary>
internal partial class FCompareSource : Form
{
    private readonly IReadOnlyList<GVDDirectory> _grafikons;

    /// <summary>
    /// Zvoleny zdroj porovnania (po potvrdeni).
    /// </summary>
    public CompareSource Source { get; private set; }

    /// <summary>
    /// Vytvori okno.
    /// </summary>
    /// <param name="grafikons">Ostatne grafikony otvorenej instalacie (bez otvoreneho).</param>
    /// <param name="last">Posledna volba (ponukne sa znova).</param>
    public FCompareSource(IReadOnlyList<GVDDirectory> grafikons, CompareSource? last)
    {
        _grafikons = grafikons;
        InitializeComponent();
        this.ApplyThemeAndFonts();

        cboGrafikon.Items.AddRange([.. grafikons.Select(grafikon => grafikon.PeriodFormatted)]);
        rbGrafikon.Enabled = grafikons.Count > 0;

        Source = last ?? new CompareSource(null, null, true);
        cboxSettings.Checked = Source.Settings;
        tbFolder.Text = Source.Folder ?? "";
        var index = Source.Grafikon is { } grafikon ? IndexOf(grafikon) : -1;
        if (grafikons.Count > 0)
            cboGrafikon.SelectedIndex = Math.Max(index, 0);
        if (index >= 0)
            rbGrafikon.Checked = true;
        else if (Source.Folder is not null)
            rbFolder.Checked = true;
        UpdateState();
    }

    // grafikon sa hlada podla priecinka - zoznam sa medzi dvoma otvoreniami okna mohol nacitat znova
    private int IndexOf(GVDDirectory grafikon)
    {
        for (var i = 0; i < _grafikons.Count; i++)
            if (string.Equals(_grafikons[i].Dir.FullPath, grafikon.Dir.FullPath, StringComparison.OrdinalIgnoreCase))
                return i;
        return -1;
    }

    private void UpdateState()
    {
        cboGrafikon.Enabled = rbGrafikon.Checked;
        tbFolder.Enabled = bBrowse.Enabled = rbFolder.Checked;
    }

    private void Source_CheckedChanged(object? sender, EventArgs e) => UpdateState();

    private async void bBrowse_Click(object? sender, EventArgs e)
    {
        using var dialog = new FolderBrowserDialog { Description = Resources.Compare_SelectFolder, UseDescriptionForTitle = true };
        if (Directory.Exists(tbFolder.Text.Trim()))
            dialog.InitialDirectory = tbFolder.Text.Trim();
        if (await dialog.ShowDialogAsync(this) == DialogResult.OK && !IsDisposed)
            tbFolder.Text = dialog.SelectedPath;
    }

    private void bOK_Click(object? sender, EventArgs e)
    {
        var settings = cboxSettings.Checked;
        if (rbGrafikon.Checked && cboGrafikon.SelectedIndex >= 0)
        {
            Source = new CompareSource(_grafikons[cboGrafikon.SelectedIndex], null, settings);
        }
        else if (rbFolder.Checked)
        {
            var folder = tbFolder.Text.Trim();
            if (!IsGrafikon(folder))
            {
                Utils.ShowError(string.Format(CultureInfo.CurrentCulture, Resources.Compare_NotGrafikon, folder));
                tbFolder.Focus();
                return;
            }

            Source = new CompareSource(null, Path.GetFullPath(folder), settings);
        }
        else
        {
            Source = new CompareSource(null, null, settings);
        }

        DialogResult = DialogResult.OK;
    }

    // priecinok grafikonu = da sa precitat jeho hlavicka
    private static bool IsGrafikon(string folder)
    {
        if (folder.Length == 0 || !Directory.Exists(folder))
            return false;
        try
        {
            ToolsCore.Iniss.Grafikon.InfoGvdFile.Read(folder);
            return true;
        }
        // chybajuci udaj hlavicky hlasi TxtProps ako ArgumentException
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or FormatException or OverflowException or ArgumentException)
        {
            Log.Information(e, "Priecinok {Folder} nie je grafikon", folder);
            return false;
        }
    }
}
