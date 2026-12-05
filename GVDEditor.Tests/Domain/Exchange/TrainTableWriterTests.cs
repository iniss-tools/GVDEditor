using System.Globalization;
using GVDEditor.Domain.Entities;
using GVDEditor.Domain.Exchange;
using GVDEditor.Properties;
using ToolsCore.Iniss.Entities;
using ToolsCore.Iniss.Sheets;
using ToolsCore.Iniss.Tools;

namespace GVDEditor.Tests.Domain.Exchange;

/// <summary>
/// Export vlakov do tabulky v tvare importu dat: hlavicky rozpozna import a vlaky sa importom vratia rovnake.
/// </summary>
[TestClass]
public class TrainTableWriterTests
{
    private const string Home = "9900100";
    private static readonly DateOnly From = new(2025, 12, 14);
    private static readonly DateOnly To = new(2026, 12, 12);

    private static readonly Station Velka = new("9900200", "Veľká Ves");
    private static readonly Station Hranicna = new("9900300", "Hraničná");
    private static readonly Station Sklene = new("9900400", "Sklené Pole");

    private readonly TrainType _os = new("Os");
    private readonly TrainType _rex = new("REX");
    private readonly Track _track1 = new() { Key = "1", Name = "1" };
    private readonly Track _track2 = new() { Key = "2a", Name = "2a" };
    private readonly Operator _zssk = new(1, "ZSSK");
    private readonly FyzLanguage _sk = new("SK", "Slovensky");
    private readonly FyzLanguage _gb = new("GB", "Anglicky");

    private TrainTableContext Context => new(
        new GVDInfo { ThisStation = new Station(Home, "Dolné Mesto"), StartValidTimeTable = From, EndValidTimeTable = To },
        [_os, _rex], [_zssk], [_track1, _track2], [_sk, _gb],
        new StationDirectory([Velka, Hranicna, Sklene], []));

    [TestMethod]
    [DataRow("sk")]
    [DataRow("cs")]
    public void Hlavicky_ImportIchRozpozna(string culture)
    {
        foreach (var entry in TrainTableColumns.All)
        {
            var header = Resources.ResourceManager.GetString("TrainTable_" + char.ToUpperInvariant(entry.Column.Key[0]) + entry.Column.Key[1..],
                CultureInfo.GetCultureInfo(culture));

            Assert.IsNotNull(header, entry.Column.Key);
            Assert.AreEqual(entry.Type, ImportTrainColumnType.ParseColumnName(header), header);
        }
    }

    [TestMethod]
    public void ExportAImport_VratiRovnakeVlaky()
    {
        Train[] trains = [Passing(), Starting(), Ending()];

        var sheet = TrainTableWriter.Write("Vlaky", trains, Home);
        var text = SheetCsv.ToText(sheet, SheetCsv.FileSeparator);
        var imported = Import(text);

        Assert.HasCount(trains.Length, imported);
        for (var i = 0; i < trains.Length; i++)
            AssertSame(trains[i], imported[i]);
    }

    [TestMethod]
    public void Import_PrazdnaTrasaVezmeSmerovanie()
    {
        var train = Passing();
        train.StaniceZoSmeru.Clear();
        train.StaniceDoSmeru.Clear();

        var imported = Import(SheetCsv.ToText(TrainTableWriter.Write("Vlaky", [train], Home), ';'));

        Assert.AreEqual(Routing.Prechadzajuci, imported[0].Routing);
        Assert.IsEmpty(imported[0].StaniceZoSmeru);
    }

    [TestMethod]
    [DataRow("", false)]
    [DataRow("1", true)]
    [DataRow("áno", true)]
    [DataRow("X", true)]
    [DataRow("nie", false)]
    public void Priznak_RozpoznaAnoANie(string text, bool expected)
    {
        Assert.IsTrue(TrainTableReader.TryParseFlag(text, out var value));
        Assert.AreEqual(expected, value);
    }

    [TestMethod]
    public void Priznak_NeznamyTextJeChyba()
    {
        Assert.IsFalse(TrainTableReader.TryParseFlag("mozno", out _));
    }

    private List<Train> Import(string text)
    {
        var reader = new CsvStringReader(text, rowsep: CsvStringReader.DetectSeparator(text));
        var columns = Enumerable.Range(0, reader.ColumnCount).Select(j => ImportTrainColumnType.ParseColumnName(reader[0, j])).ToList();
        var rows = Enumerable.Range(1, reader.RowCount - 1)
            .Select(i => (IReadOnlyList<string>)Enumerable.Range(0, reader.ColumnCount).Select(j => reader[i, j]).ToList())
            .ToList();
        return TrainTableReader.Read(columns, rows, Context);
    }

    private Train Passing()
    {
        var train = new Train
        {
            Number = "1921", Type = _rex, Variant = 2, Name = "Tatran", Routing = Routing.Prechadzajuci,
            Arrival = new TimeOnly(8, 48), Departure = new TimeOnly(8, 50), Track = _track1, TrackDeparture = _track2,
            Operator = _zssk, DateLimitText = "ide v 1-5, nejde 24.XII.", ZaciatokPlatnosti = From, KoniecPlatnosti = To,
            Languages = [_sk, _gb], LineArrival = "L1", LineDeparture = "L2", IsMedzistatny = true, IsPrestupovy = true,
            IsPriznakO = true, LockoutNumber = 3, IsMotorovy = true
        };
        train.StaniceZoSmeru.Add(Velka with { IsInShortReport = true, IsInLongReport = true });
        train.StaniceDoSmeru.Add(Hranicna with { IsInLongReport = true });
        train.StaniceDoSmeru.Add(Sklene with { IsInShortReport = true, IsInLongReport = true });
        train.StartingStation = train.StaniceZoSmeru[0];
        train.EndingStation = train.StaniceDoSmeru[^1];
        return train;
    }

    private Train Starting()
    {
        var train = new Train
        {
            Number = "3611", Type = _os, Variant = -1, Name = "", Routing = Routing.Vychadzajuci, Departure = new TimeOnly(6, 20),
            Track = _track2, Operator = Operator.None, DateLimitText = "", ZaciatokPlatnosti = From, KoniecPlatnosti = new DateOnly(2026, 6, 30),
            Languages = [], LineArrival = "", LineDeparture = ""
        };
        train.StaniceDoSmeru.Add(Sklene with { IsInLongReport = true });
        train.EndingStation = train.StaniceDoSmeru[^1];
        return train;
    }

    private Train Ending()
    {
        var train = new Train
        {
            Number = "3612", Type = _os, Variant = 1, Name = "", Routing = Routing.Konciaci, Arrival = new TimeOnly(23, 59),
            Track = _track1, Operator = _zssk, DateLimitText = "ide v 6,7", ZaciatokPlatnosti = new DateOnly(2026, 3, 1), KoniecPlatnosti = To,
            Languages = [_sk], LineArrival = "", LineDeparture = "", IsNizkopodlazny = true
        };
        train.StaniceZoSmeru.Add(Hranicna);
        train.StartingStation = train.StaniceZoSmeru[0];
        return train;
    }

    private static void AssertSame(Train expected, Train actual)
    {
        Assert.AreEqual(expected.Number, actual.Number);
        Assert.AreSame(expected.Type, actual.Type);
        Assert.AreEqual(expected.Variant, actual.Variant);
        Assert.AreEqual(expected.Name, actual.Name);
        Assert.AreEqual(expected.Routing, actual.Routing);
        Assert.AreEqual(expected.Arrival, actual.Arrival);
        Assert.AreEqual(expected.Departure, actual.Departure);
        Assert.AreSame(expected.Track, actual.Track);
        Assert.AreSame(expected.TrackDeparture, actual.TrackDeparture);
        Assert.AreSame(expected.Operator, actual.Operator);
        Assert.AreEqual(expected.DateLimitText, actual.DateLimitText);
        Assert.AreEqual(expected.ZaciatokPlatnosti, actual.ZaciatokPlatnosti);
        Assert.AreEqual(expected.KoniecPlatnosti, actual.KoniecPlatnosti);
        CollectionAssert.AreEqual(expected.Languages, actual.Languages);
        Assert.AreEqual(expected.LineArrival, actual.LineArrival);
        Assert.AreEqual(expected.LineDeparture, actual.LineDeparture);
        Assert.AreEqual(TrainTableWriter.Attributes(expected), TrainTableWriter.Attributes(actual));
        Assert.AreEqual(expected.LockoutNumber, actual.LockoutNumber);
        Assert.AreEqual(expected.IsMotorovy, actual.IsMotorovy);
        CollectionAssert.AreEqual(expected.StaniceZoSmeru, actual.StaniceZoSmeru);
        CollectionAssert.AreEqual(expected.StaniceDoSmeru, actual.StaniceDoSmeru);
        Assert.AreEqual(expected.StartingStation?.ID, actual.StartingStation?.ID);
        Assert.AreEqual(expected.EndingStation?.ID, actual.EndingStation?.ID);
    }
}
