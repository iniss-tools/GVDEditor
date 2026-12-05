using GVDEditor.Domain.Entities;
using GVDEditor.Properties;
using ToolsCore.Iniss.Sheets;

namespace GVDEditor.Domain.Exchange;

/// <summary>
/// Stlpce exportu vlakov do tabulky v poradi suboru. Hlavicka kazdeho stlpca je text, ktory import rozpozna
/// (<see cref="ImportTrainColumnType.ParseColumnName" />) v slovencine aj cestine - subor sa tak da importovat spat.
/// </summary>
internal static class TrainTableColumns
{
    /// <summary>
    /// Stlpec exportu: typ stlpca importu a stlpec tabulky.
    /// </summary>
    /// <param name="Type">Typ stlpca, ako ho precita import.</param>
    /// <param name="Column">Kluc, hlavicka a druh hodnoty.</param>
    public sealed record Entry(ImportTrainColumnType Type, SheetColumn Column);

    /// <summary>
    /// Vsetky stlpce v poradi suboru; hlavicky v jazyku programu.
    /// </summary>
    public static IReadOnlyList<Entry> All =>
    [
        new(ImportTrainColumnType.Number, new SheetColumn("number", Resources.TrainTable_Number, SheetValueKind.Number)),
        new(ImportTrainColumnType.Type, new SheetColumn("type", Resources.TrainTable_Type)),
        new(ImportTrainColumnType.Variant, new SheetColumn("variant", Resources.TrainTable_Variant, SheetValueKind.Number)),
        new(ImportTrainColumnType.Nazov, new SheetColumn("name", Resources.TrainTable_Name)),
        new(ImportTrainColumnType.Prichod, new SheetColumn("arrival", Resources.TrainTable_Arrival, SheetValueKind.Time)),
        new(ImportTrainColumnType.Odchod, new SheetColumn("departure", Resources.TrainTable_Departure, SheetValueKind.Time)),
        new(ImportTrainColumnType.Track, new SheetColumn("track", Resources.TrainTable_Track)),
        new(ImportTrainColumnType.TrackDeparture, new SheetColumn("trackDeparture", Resources.TrainTable_TrackDeparture)),
        new(ImportTrainColumnType.DateRemText, new SheetColumn("dateLimit", Resources.TrainTable_DateLimit)),
        new(ImportTrainColumnType.PlatnostOd, new SheetColumn("validFrom", Resources.TrainTable_ValidFrom, SheetValueKind.Date)),
        new(ImportTrainColumnType.PlatnostDo, new SheetColumn("validTo", Resources.TrainTable_ValidTo, SheetValueKind.Date)),
        new(ImportTrainColumnType.DopravcaName, new SheetColumn("operator", Resources.TrainTable_Operator)),
        new(ImportTrainColumnType.Languages, new SheetColumn("languages", Resources.TrainTable_Languages)),
        new(ImportTrainColumnType.LinkaPrichod, new SheetColumn("lineArrival", Resources.TrainTable_LineArrival)),
        new(ImportTrainColumnType.LinkaOdchod, new SheetColumn("lineDeparture", Resources.TrainTable_LineDeparture)),
        new(ImportTrainColumnType.Routing, new SheetColumn("routing", Resources.TrainTable_Routing)),
        new(ImportTrainColumnType.AllStationsID, new SheetColumn("stations", Resources.TrainTable_Stations)),
        new(ImportTrainColumnType.StationsShortID, new SheetColumn("stationsShort", Resources.TrainTable_StationsShort)),
        new(ImportTrainColumnType.StationsLongID, new SheetColumn("stationsLong", Resources.TrainTable_StationsLong)),
        new(ImportTrainColumnType.Attributes, new SheetColumn("attributes", Resources.TrainTable_Attributes)),
        new(ImportTrainColumnType.Lockout, new SheetColumn("lockout", Resources.TrainTable_Lockout, SheetValueKind.Number)),
        new(ImportTrainColumnType.Motor, new SheetColumn("motor", Resources.TrainTable_Motor))
    ];
}
