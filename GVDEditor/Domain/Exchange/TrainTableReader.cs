using System.Globalization;
using GVDEditor.Domain.Entities;
using GVDEditor.Properties;
using ToolsCore.Iniss.Calendar;
using ToolsCore.Iniss.Entities;
using ToolsCore.Iniss.Tools;

namespace GVDEditor.Domain.Exchange;

/// <summary>
/// Vlaky z tabulky importu dat (Subor -> Importovat -> Data): riadok = vlak, typ kazdeho stlpca vybral pouzivatel alebo
/// hlavicka. Chybna bunka je chyba celeho importu s riadkom a stlpcom v texte (<see cref="ArgumentException" />), riadok
/// bez trasy aj smerovania <see cref="InvalidDataException" />.
/// </summary>
internal static class TrainTableReader
{
    private static readonly string[] YesValues = ["1", "x", "áno", "ano", "a", "yes", "true", "y"];
    private static readonly string[] NoValues = ["", "0", "nie", "ne", "n", "no", "false"];

    /// <summary>
    /// Vlaky z riadkov tabulky.
    /// </summary>
    /// <param name="columns">Typ kazdeho stlpca (<see cref="ImportTrainColumnType.None" /> = neimportuje sa).</param>
    /// <param name="rows">Riadky bez hlavicky.</param>
    /// <param name="context">Udaje grafikonu, do ktoreho sa importuje.</param>
    public static List<Train> Read(IReadOnlyList<ImportTrainColumnType> columns, IReadOnlyList<IReadOnlyList<string>> rows, TrainTableContext context)
    {
        ArgumentNullException.ThrowIfNull(columns);
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(context);

        var trains = new List<Train>(rows.Count);
        for (var i = 0; i < rows.Count; i++)
            trains.Add(new RowReader(columns, rows[i], i, context).Read());
        return trains;
    }

    /// <summary>
    /// Ci text bunky znamena ano (1, x, ano, yes...) alebo nie (prazdna, 0, nie...).
    /// </summary>
    internal static bool TryParseFlag(string text, out bool value)
    {
        var normalized = text.Trim().ToLowerInvariant();
        value = YesValues.Contains(normalized);
        return value || NoValues.Contains(normalized);
    }

    /// <summary>
    /// Citanie jedneho riadku.
    /// </summary>
    private sealed class RowReader(IReadOnlyList<ImportTrainColumnType> columns, IReadOnlyList<string> row, int rowIndex, TrainTableContext context)
    {
        private readonly Train _train = new() { Variant = -1 };

        public Train Read()
        {
            for (var j = 0; j < columns.Count; j++)
                ReadSimple(j, Cell(j));

            ReadRoute();
            ReadTimes();
            ReadValidity();

            _train.Operator ??= Operator.None;
            _train.Languages ??= [];
            return _train;
        }

        private string Cell(int column) => column < row.Count ? row[column] ?? "" : "";

        private int IndexOf(ImportTrainColumnType type)
        {
            for (var j = 0; j < columns.Count; j++)
                if (columns[j] == type)
                    return j;
            return -1;
        }

        private ArgumentException Invalid(int column, string data, Type target, string? detail = null)
        {
            var text = string.Format(CultureInfo.CurrentCulture, Resources.Import_ConvertFailed, data, rowIndex + 1, column + 1, columns[column], target);
            return new ArgumentException(detail is null ? text : text + " " + detail);
        }

        // stlpce, ktore nezavisia od inych
        private void ReadSimple(int j, string data)
        {
            var type = columns[j];
            if (type == ImportTrainColumnType.Number)
                _train.Number = data;
            else if (type == ImportTrainColumnType.Type)
                _train.Type = context.TrainTypes.LastOrDefault(trainType => trainType.Key == data) ?? throw Invalid(j, data, typeof(TrainType));
            else if (type == ImportTrainColumnType.Variant)
                _train.Variant = ReadVariant(j, data);
            else if (type == ImportTrainColumnType.Nazov)
                _train.Name = data.Trim();
            else if (type == ImportTrainColumnType.DopravcaId)
                _train.Operator = string.IsNullOrEmpty(data)
                    ? Operator.None
                    : (int.TryParse(data, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id) ? Operator.GetFromID(context.Operators, id) : null)
                      ?? throw Invalid(j, data, typeof(Operator));
            else if (type == ImportTrainColumnType.DopravcaName)
                _train.Operator = string.IsNullOrEmpty(data) ? Operator.None : Operator.GetFromName(context.Operators, data) ?? throw Invalid(j, data, typeof(Operator));
            else if (type == ImportTrainColumnType.Track)
                _train.Track = Track.GetFromID(context.Tracks, data) ?? throw Invalid(j, data, typeof(Track));
            else if (type == ImportTrainColumnType.TrackDeparture)
                _train.TrackDeparture = string.IsNullOrWhiteSpace(data) ? null : Track.GetFromID(context.Tracks, data.Trim()) ?? throw Invalid(j, data, typeof(Track));
            else if (type == ImportTrainColumnType.LinkaOdchod)
                _train.LineDeparture = data.Trim();
            else if (type == ImportTrainColumnType.LinkaPrichod)
                _train.LineArrival = data.Trim();
            else if (type == ImportTrainColumnType.Languages)
                _train.Languages = data.Replace(" ", "", StringComparison.Ordinal)
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(key => FyzLanguage.GetLanguageFromKey(context.Languages, key) ?? throw Invalid(j, data, typeof(FyzLanguage)))
                    .ToList();
            else if (type == ImportTrainColumnType.Attributes)
                ReadAttributes(data);
            else if (type == ImportTrainColumnType.Lockout)
                _train.LockoutNumber = string.IsNullOrWhiteSpace(data)
                    ? 0
                    : int.TryParse(data.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var lockout) ? lockout : throw Invalid(j, data, typeof(int));
            else if (type == ImportTrainColumnType.Motor)
                _train.IsMotorovy = TryParseFlag(data, out var motor) ? motor : throw Invalid(j, data, typeof(bool));
        }

        // prazdna bunka = vlak bez varianty
        private int ReadVariant(int j, string data)
        {
            if (string.IsNullOrWhiteSpace(data))
                return -1;
            return int.TryParse(data.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var variant) ? variant : throw Invalid(j, data, typeof(int));
        }

        private void ReadAttributes(string data)
        {
            _train.IsMedzistatny = data.Contains('M', StringComparison.Ordinal);
            _train.IsMiestenkovy = data.Contains('R', StringComparison.Ordinal);
            _train.IsMimoriadny = data.Contains('X', StringComparison.Ordinal);
            _train.IsDialkovy = data.Contains('D', StringComparison.Ordinal);
            _train.IsIbaLozkovy = data.Contains('L', StringComparison.Ordinal);
            _train.IsNizkopodlazny = data.Contains('N', StringComparison.Ordinal);
            _train.IsPrestupovy = data.Contains('P', StringComparison.Ordinal);
            _train.IsPriznakO = data.Contains('O', StringComparison.Ordinal);
        }

        // smerovanie z trasy; trasa len so stanicou grafikonu alebo prazdna sa doplni zo stlpca Smerovanie
        private void ReadRoute()
        {
            var byId = IndexOf(ImportTrainColumnType.AllStationsID) >= 0;
            var hasStations = byId || IndexOf(ImportTrainColumnType.AllStationsName) >= 0;
            if (hasStations)
            {
                var allStations = ReadStations(byId ? ImportTrainColumnType.AllStationsID : ImportTrainColumnType.AllStationsName, byId)!;
                var shortStations = ReadStations(byId ? ImportTrainColumnType.StationsShortID : ImportTrainColumnType.StationsShortName, byId);
                var longStations = ReadStations(byId ? ImportTrainColumnType.StationsLongID : ImportTrainColumnType.StationsLongName, byId);

                var (from, to) = BuildRoute(allStations, context.Gvd.ThisStation.ID, shortStations, longStations);
                _train.StaniceZoSmeru.AddRange(from);
                _train.StaniceDoSmeru.AddRange(to);
                _train.StartingStation = from.FirstOrDefault();
                _train.EndingStation = to.LastOrDefault();
            }

            if (_train.StaniceZoSmeru.Count != 0 && _train.StaniceDoSmeru.Count != 0)
                _train.Routing = Routing.Prechadzajuci;
            else if (_train.StaniceZoSmeru.Count != 0)
                _train.Routing = Routing.Konciaci;
            else if (_train.StaniceDoSmeru.Count != 0)
                _train.Routing = Routing.Vychadzajuci;
            else if (IndexOf(ImportTrainColumnType.Routing) is var index and >= 0 && !(hasStations && string.IsNullOrWhiteSpace(Cell(index))))
            {
                var data = Cell(index);
                _train.Routing = Routing.TryParse(data.Trim(), out var routing) ? routing : throw Invalid(index, data, typeof(Routing));
            }
            else if (hasStations)
                throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.Import_OnlyHomeStation, rowIndex + 1));
            else
                throw new InvalidDataException(Resources.Import_NoRoute);
        }

        // stanice zo stlpca daneho typu; null, ak stlpec nie je vybrany
        private List<Station>? ReadStations(ImportTrainColumnType type, bool byId)
        {
            var index = IndexOf(type);
            if (index == -1)
                return null;

            var data = Cell(index);
            try
            {
                return byId ? context.Stations.FromIDList(data) : context.Stations.FromNameList(data);
            }
            catch (ArgumentException exception)
            {
                throw Invalid(index, data, typeof(Station), exception.Message);
            }
        }

        private void ReadTimes()
        {
            var iArrival = IndexOf(ImportTrainColumnType.Prichod);
            var iDeparture = IndexOf(ImportTrainColumnType.Odchod);
            if (_train.Routing != Routing.Vychadzajuci)
                _train.Arrival = ReadTime(iArrival);
            if (_train.Routing != Routing.Konciaci)
                _train.Departure = ReadTime(iDeparture);
        }

        private TimeOnly ReadTime(int index)
        {
            var data = Cell(index);
            if (index < 0 || !ParseUtils.TryParseTime(data, out var time))
                throw Invalid(Math.Max(index, 0), data, typeof(DateTime));
            return TimeOnly.FromDateTime(time);
        }

        private void ReadValidity()
        {
            _train.ZaciatokPlatnosti = ReadDate(ImportTrainColumnType.PlatnostOd) ?? context.Gvd.StartValidTimeTable;
            _train.KoniecPlatnosti = ReadDate(ImportTrainColumnType.PlatnostDo) ?? context.Gvd.EndValidTimeTable;

            var iText = IndexOf(ImportTrainColumnType.DateRemText);
            if (iText >= 0)
            {
                var data = Cell(iText);
                try
                {
                    new DateLimit(_train.ZaciatokPlatnosti, _train.KoniecPlatnosti).TextToBitArray(data);
                }
                catch (Exception exception)
                {
                    throw Invalid(iText, data, typeof(DateTime), exception.Message);
                }

                _train.DateLimitText = data;
            }

            var iBits = IndexOf(ImportTrainColumnType.DateRemBitArray);
            if (iBits >= 0)
            {
                var data = Cell(iBits);
                try
                {
                    var limit = new DateLimit(_train.ZaciatokPlatnosti, _train.KoniecPlatnosti, insertMarks: false);
                    _train.DateLimitText = limit.BitArrayToText(ParseUtils.StringToBitArray(data));
                }
                catch (Exception exception)
                {
                    throw Invalid(iBits, data, typeof(DateTime), exception.Message);
                }
            }
        }

        // prazdna bunka = obdobie grafikonu
        private DateOnly? ReadDate(ImportTrainColumnType type)
        {
            var index = IndexOf(type);
            if (index < 0)
                return null;
            var data = Cell(index);
            if (!ParseUtils.TryParseDateAlts(data, out var date))
                throw Invalid(index, data, typeof(DateTime));
            return date == default ? null : DateOnly.FromDateTime(date);
        }
    }

    /// <summary>
    /// Rozdeli trasu na stanice pred touto stanicou (zo smeru) a za nou (do smeru) a nastavi, v ktorom hlaseni
    /// sa stanice hlasia.
    /// </summary>
    /// <param name="allStations">vsetky stanice trasy vratane tejto stanice</param>
    /// <param name="homeId">cislo stanice grafikonu</param>
    /// <param name="shortStations">stanice kratkeho hlasenia, <see langword="null" /> = ziadne</param>
    /// <param name="longStations">stanice dlheho hlasenia, <see langword="null" /> = vsetky (ako pri pridani stanice do trasy)</param>
    internal static (List<Station> zo, List<Station> @do) BuildRoute(IReadOnlyList<Station> allStations, string homeId,
        IReadOnlyCollection<Station>? shortStations, IReadOnlyCollection<Station>? longStations)
    {
        var zo = new List<Station>();
        var @do = new List<Station>();
        var afterHome = false;

        foreach (var station in allStations)
        {
            if (!afterHome && station.ID == homeId)
            {
                afterHome = true;
                continue;
            }

            // porovnanie podla cisla - Station je record a porovnaval by aj priznaky hlaseni
            var copy = station with
            {
                IsInShortReport = shortStations?.Any(st => st.ID == station.ID) ?? false,
                IsInLongReport = longStations?.Any(st => st.ID == station.ID) ?? true
            };

            if (afterHome) @do.Add(copy);
            else zo.Add(copy);
        }

        return (zo, @do);
    }
}
