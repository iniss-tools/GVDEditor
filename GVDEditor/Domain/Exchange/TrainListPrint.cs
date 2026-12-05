using System.Globalization;
using GVDEditor.Domain.Editing;
using GVDEditor.Domain.Entities;
using GVDEditor.Properties;
using ToolsCore.Iniss.Sheets;

namespace GVDEditor.Domain.Exchange;

/// <summary>
/// Zoznam vlakov na tlac (Subor -> Tlacit zoznam vlakov): vsetky vlaky v poradi grafikonu alebo zvlast prichody
/// a odchody podla casu, volitelne len vlaky, ktore idu v zvoleny den.
/// </summary>
internal static class TrainListPrint
{
    /// <summary>Identifikator zoznamu v konfiguracii (zapamatane stlpce a zoradenie).</summary>
    public const string Id = "Trains";

    /// <summary>Rozlozenie so zvlast prichodmi a odchodmi.</summary>
    public const int LayoutArrivalsDepartures = 1;

    /// <summary>
    /// Vsetky stlpce v predvolenom poradi.
    /// </summary>
    public static IReadOnlyList<SheetColumn> Columns =>
    [
        new("number", Resources.TrainTable_Number, SheetValueKind.Number),
        new("type", Resources.TrainTable_Type),
        new("variant", Resources.TrainTable_Variant, SheetValueKind.Number),
        new("name", Resources.TrainTable_Name),
        new("arrival", Resources.TrainTable_Arrival, SheetValueKind.Time),
        new("departure", Resources.TrainTable_Departure, SheetValueKind.Time),
        new("track", Resources.TrainTable_Track),
        new("from", Resources.TrainList_From),
        new("to", Resources.TrainList_To),
        new("route", Resources.TrainList_Route),
        new("dateLimit", Resources.TrainTable_DateLimit),
        new("validFrom", Resources.TrainTable_ValidFrom, SheetValueKind.Date),
        new("validTo", Resources.TrainTable_ValidTo, SheetValueKind.Date),
        new("operator", Resources.TrainTable_Operator),
        new("languages", Resources.TrainTable_Languages),
        new("lineArrival", Resources.TrainTable_LineArrival),
        new("lineDeparture", Resources.TrainTable_LineDeparture),
        new("attributes", Resources.TrainTable_Attributes)
    ];

    /// <summary>
    /// Stlpce, ktore sa predvolene netlacia.
    /// </summary>
    public static IReadOnlyCollection<string> HiddenByDefault =>
        ["variant", "route", "validFrom", "validTo", "languages", "lineArrival", "lineDeparture", "attributes"];

    /// <summary>
    /// Nazvy rozlozeni v poradi cisel.
    /// </summary>
    public static IReadOnlyList<string> Layouts => [Resources.TrainList_LayoutAll, Resources.TrainList_LayoutArrivalsDepartures];

    /// <summary>
    /// Casti zoznamu.
    /// </summary>
    /// <param name="trains">Vlaky v poradi grafikonu.</param>
    /// <param name="names">Nazvy vlakov zo zvukovej banky (kluc -> text).</param>
    /// <param name="layout">Vsetky vlaky alebo <see cref="LayoutArrivalsDepartures" />.</param>
    /// <param name="day">Len vlaky, ktore v den idu; <see langword="null" /> = vsetky.</param>
    public static IReadOnlyList<Sheet> Build(IReadOnlyList<Train> trains, IReadOnlyList<TrainName> names, int layout, DateOnly? day)
    {
        var selected = day is { } date ? trains.Where(train => TrainMerging.RunningDays(train).Contains(date)).ToList() : trains.ToList();
        var nameTexts = names.GroupBy(name => name.Key).ToDictionary(group => group.Key, group => group.First().Name);
        var columns = Columns;

        Sheet Section(string title, IEnumerable<Train> rows) =>
            new(title, columns, rows.Select(train => (IReadOnlyList<string>)Row(train, nameTexts)).ToList());

        if (layout != LayoutArrivalsDepartures)
            return [Section("", selected)];

        // stabilne zoradenie - vlaky s rovnakym casom ostanu v poradi grafikonu
        var arrivals = selected.Where(train => train.Routing != Routing.Vychadzajuci && train.Arrival is not null).OrderBy(train => train.Arrival);
        var departures = selected.Where(train => train.Routing != Routing.Konciaci && train.Departure is not null).OrderBy(train => train.Departure);
        return [Section(Resources.TrainList_Arrivals, arrivals), Section(Resources.TrainList_Departures, departures)];
    }

    /// <summary>
    /// Predvoleny den: dnes, ak patri do obdobia grafikonu, inak jeho prvy den.
    /// </summary>
    public static DateOnly DefaultDay(DateOnly from, DateOnly to, DateOnly today) => today >= from && today <= to ? today : from;

    private static List<string> Row(Train train, Dictionary<string, string> names)
    {
        var from = train.Routing == Routing.Vychadzajuci ? null : train.StartingStation ?? train.StaniceZoSmeru.FirstOrDefault();
        var to = train.Routing == Routing.Konciaci ? null : train.EndingStation ?? train.StaniceDoSmeru.LastOrDefault();
        var track = train.Track?.Key ?? "";
        if (train.TrackDeparture is { } trackDeparture && trackDeparture.Key != track)
            track += " → " + trackDeparture.Key;

        return
        [
            train.Number,
            train.Type?.Key ?? "",
            train.Variant < 0 ? "" : train.Variant.ToString(CultureInfo.InvariantCulture),
            train.Name is { Length: > 0 } key && names.TryGetValue(key, out var text) ? text : train.Name ?? "",
            Time(train.Routing != Routing.Vychadzajuci ? train.Arrival : null),
            Time(train.Routing != Routing.Konciaci ? train.Departure : null),
            track,
            from?.Name ?? "",
            to?.Name ?? "",
            string.Join(" – ", train.StaniceZoSmeru.Concat(train.StaniceDoSmeru).Select(station => station.Name)),
            train.DateLimitText ?? "",
            Date(train.ZaciatokPlatnosti),
            Date(train.KoniecPlatnosti),
            train.Operator is null || train.Operator.Id == Operator.None.Id ? "" : train.Operator.Name,
            string.Join(", ", train.Languages.Select(language => language.Key)),
            train.LineArrival ?? "",
            train.LineDeparture ?? "",
            TrainTableWriter.Attributes(train)
        ];
    }

    private static string Time(TimeOnly? time) => time?.ToString("HH:mm", CultureInfo.InvariantCulture) ?? "";

    private static string Date(DateOnly date) => date == default ? "" : date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
}
