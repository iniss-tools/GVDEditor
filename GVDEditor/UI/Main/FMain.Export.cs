using System.Globalization;
using GVDEditor.Domain.Entities;
using GVDEditor.Domain.Exchange;
using GVDEditor.Properties;
using GVDEditor.UI.Settings;
using ToolsCore.Forms.Print;

namespace GVDEditor.UI.Main;

// export vlakov do tabulky v tvare importu dat a tlac zoznamu vlakov
internal partial class FMain
{
    private GVDInfo SelectedGvd => ((GVDDirectory)tscbObdobie.ComboBox.SelectedItem!).GVD;

    /// <summary>
    /// Ulozi vlaky otvoreneho grafikonu do Excelu alebo CSV tak, aby ich Import dat precital spat.
    /// </summary>
    private async void ShowExportTrains()
    {
        var gvd = SelectedGvd;
        var sheet = TrainTableWriter.Write(Resources.TrainTable_SheetName, _ctx.Document.Trains, gvd.ThisStation.ID);
        var name = string.Format(CultureInfo.CurrentCulture, Resources.TrainTable_FileName, gvd.ThisStation.Name,
            gvd.StartValidTimeTable.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        await SheetExport.SaveAsync(this, [sheet], name);
    }

    /// <summary>
    /// Okno tlace zoznamu vlakov otvoreneho grafikonu (vsetky vlaky alebo prichody a odchody, volitelne v jeden den).
    /// </summary>
    private void ShowPrintTrains()
    {
        var gvd = SelectedGvd;
        List<Train> trains = [.. _ctx.Document.Trains];
        var names = _ctx.Workspace.TrainNames ?? [];
        var request = new SheetPrintRequest
        {
            Id = TrainListPrint.Id,
            Title = string.Format(CultureInfo.CurrentCulture, Resources.TrainList_Title, gvd.ThisStation.Name),
            Subtitle = string.Format(CultureInfo.CurrentCulture, Resources.TrainList_Subtitle,
                gvd.StartValidTimeTable.ToString("d", CultureInfo.CurrentCulture), gvd.EndValidTimeTable.ToString("d", CultureInfo.CurrentCulture)),
            Columns = TrainListPrint.Columns,
            HiddenByDefault = TrainListPrint.HiddenByDefault,
            Layouts = TrainListPrint.Layouts,
            Day = new SheetPrintDay(Resources.TrainList_Day,
                TrainListPrint.DefaultDay(gvd.StartValidTimeTable, gvd.EndValidTimeTable, DateOnly.FromDateTime(DateTime.Today))),
            Build = (layout, day) => TrainListPrint.Build(trains, names, layout, day)
        };
        using var form = new FPrintSheet(request, () => _ctx.Config, () => SettingsWindow.SaveConfig(_ctx.Config));
        form.ShowDialog(this);
    }
}
