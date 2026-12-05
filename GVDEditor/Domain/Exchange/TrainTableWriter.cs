using System.Globalization;
using System.Text;
using GVDEditor.Domain.Entities;
using ToolsCore.Iniss.Sheets;

namespace GVDEditor.Domain.Exchange;

/// <summary>
/// Vlaky grafikonu ako tabulka v tvare importu dat (<see cref="TrainTableColumns" />): riadok = vlak, trasa podla cisel
/// stanic vratane stanice grafikonu, hlasene stanice, priznaky pismenami. Dodatky a radenie import nepozna, preto ich
/// tabulka nema.
/// </summary>
internal static class TrainTableWriter
{
    /// <summary>
    /// Tabulka vlakov.
    /// </summary>
    /// <param name="title">Nazov tabulky (harok Excelu).</param>
    /// <param name="trains">Vlaky v poradi grafikonu.</param>
    /// <param name="homeId">Cislo stanice grafikonu - v trase je medzi stanicami zo smeru a do smeru.</param>
    public static Sheet Write(string title, IEnumerable<Train> trains, string homeId)
    {
        var columns = TrainTableColumns.All;
        var rows = trains.Select(train => (IReadOnlyList<string>)columns.Select(entry => Value(entry.Type, train, homeId)).ToList()).ToList();
        return new Sheet(title, columns.Select(entry => entry.Column).ToList(), rows);
    }

    private static string Value(ImportTrainColumnType type, Train train, string homeId)
    {
        if (type == ImportTrainColumnType.Number) return train.Number;
        if (type == ImportTrainColumnType.Type) return train.Type?.Key ?? "";
        if (type == ImportTrainColumnType.Variant) return train.Variant < 0 ? "" : train.Variant.ToString(CultureInfo.InvariantCulture);
        if (type == ImportTrainColumnType.Nazov) return train.Name ?? "";
        if (type == ImportTrainColumnType.Prichod) return Time(train.Routing != Routing.Vychadzajuci ? train.Arrival : null);
        if (type == ImportTrainColumnType.Odchod) return Time(train.Routing != Routing.Konciaci ? train.Departure : null);
        if (type == ImportTrainColumnType.Track) return train.Track?.Key ?? "";
        if (type == ImportTrainColumnType.TrackDeparture) return train.TrackDeparture?.Key ?? "";
        if (type == ImportTrainColumnType.DateRemText) return train.DateLimitText ?? "";
        if (type == ImportTrainColumnType.PlatnostOd) return Date(train.ZaciatokPlatnosti);
        if (type == ImportTrainColumnType.PlatnostDo) return Date(train.KoniecPlatnosti);
        if (type == ImportTrainColumnType.DopravcaName) return OperatorName(train.Operator);
        if (type == ImportTrainColumnType.Languages) return string.Join(",", train.Languages.Select(language => language.Key));
        if (type == ImportTrainColumnType.LinkaPrichod) return train.LineArrival ?? "";
        if (type == ImportTrainColumnType.LinkaOdchod) return train.LineDeparture ?? "";
        if (type == ImportTrainColumnType.Routing) return train.Routing?.CharSymbol ?? "";
        if (type == ImportTrainColumnType.AllStationsID)
            return Ids(train.StaniceZoSmeru.Append(new Station(homeId, "")).Concat(train.StaniceDoSmeru));
        if (type == ImportTrainColumnType.StationsShortID) return Ids(Route(train).Where(station => station.IsInShortReport));
        if (type == ImportTrainColumnType.StationsLongID) return Ids(Route(train).Where(station => station.IsInLongReport));
        if (type == ImportTrainColumnType.Attributes) return Attributes(train);
        if (type == ImportTrainColumnType.Lockout) return train.LockoutNumber == 0 ? "" : train.LockoutNumber.ToString(CultureInfo.InvariantCulture);
        if (type == ImportTrainColumnType.Motor) return train.IsMotorovy ? "1" : "";
        throw new ArgumentOutOfRangeException(nameof(type), type, null);
    }

    private static IEnumerable<Station> Route(Train train) => train.StaniceZoSmeru.Concat(train.StaniceDoSmeru);

    private static string Ids(IEnumerable<Station> stations) => string.Join(",", stations.Select(station => station.ID));

    private static string Time(TimeOnly? time) => time?.ToString("HH:mm", CultureInfo.InvariantCulture) ?? "";

    private static string Date(DateOnly date) => date == default ? "" : date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);

    // bez dopravcu = prazdna bunka (import ju precita ako ziadny)
    private static string OperatorName(Operator? op) => op is null || op.Id == Operator.None.Id ? "" : op.Name;

    /// <summary>
    /// Pismena priznakov ako v stlpci Vlastnosti vlaku importu.
    /// </summary>
    internal static string Attributes(Train train)
    {
        var text = new StringBuilder();
        if (train.IsMedzistatny) text.Append('M');
        if (train.IsMiestenkovy) text.Append('R');
        if (train.IsMimoriadny) text.Append('X');
        if (train.IsDialkovy) text.Append('D');
        if (train.IsIbaLozkovy) text.Append('L');
        if (train.IsNizkopodlazny) text.Append('N');
        if (train.IsPrestupovy) text.Append('P');
        if (train.IsPriznakO) text.Append('O');
        return text.ToString();
    }
}
