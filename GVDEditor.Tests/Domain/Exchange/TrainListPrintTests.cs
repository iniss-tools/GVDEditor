using GVDEditor.Domain.Entities;
using GVDEditor.Domain.Exchange;

namespace GVDEditor.Tests.Domain.Exchange;

/// <summary>
/// Zoznam vlakov na tlac: rozlozenia, poradie podla casu a vlaky v zvoleny den.
/// </summary>
[TestClass]
public class TrainListPrintTests
{
    private static readonly DateOnly From = new(2026, 3, 2);
    private static readonly DateOnly To = new(2026, 3, 8);

    private static readonly Train[] Trains =
    [
        Make("3611", Routing.Vychadzajuci, null, new TimeOnly(6, 20), "ide v 1-5"),
        Make("1921", Routing.Prechadzajuci, new TimeOnly(8, 48), new TimeOnly(8, 50), ""),
        Make("3612", Routing.Konciaci, new TimeOnly(5, 40), null, "ide v 6,7"),
        Make("3613", Routing.Prechadzajuci, new TimeOnly(5, 40), new TimeOnly(5, 41), "")
    ];

    [TestMethod]
    public void VsetkyVlaky_PoradieGrafikonu()
    {
        var sections = TrainListPrint.Build(Trains, [new TrainName("TAT", "Tatran")], 0, null);

        Assert.HasCount(1, sections);
        CollectionAssert.AreEqual(new[] { "3611", "1921", "3612", "3613" }, sections[0].Rows.Select(row => row[0]).ToArray());
        Assert.AreEqual("Tatran", sections[0].Rows[1][3]);
    }

    [TestMethod]
    public void PrichodyAOdchody_PodlaCasuRovnakyCasPodlaGrafikonu()
    {
        var sections = TrainListPrint.Build(Trains, [], TrainListPrint.LayoutArrivalsDepartures, null);

        CollectionAssert.AreEqual(new[] { "3612", "3613", "1921" }, sections[0].Rows.Select(row => row[0]).ToArray());
        CollectionAssert.AreEqual(new[] { "3613", "3611", "1921" }, sections[1].Rows.Select(row => row[0]).ToArray());
    }

    [TestMethod]
    public void Den_LenVlakyKtoreIdu()
    {
        var saturday = new DateOnly(2026, 3, 7);

        var sections = TrainListPrint.Build(Trains, [], 0, saturday);

        CollectionAssert.AreEqual(new[] { "1921", "3612", "3613" }, sections[0].Rows.Select(row => row[0]).ToArray());
    }

    [TestMethod]
    public void PredvolenyDen_DnesAleboZaciatok()
    {
        Assert.AreEqual(new DateOnly(2026, 3, 4), TrainListPrint.DefaultDay(From, To, new DateOnly(2026, 3, 4)));
        Assert.AreEqual(From, TrainListPrint.DefaultDay(From, To, new DateOnly(2027, 1, 1)));
    }

    private static Train Make(string number, Routing routing, TimeOnly? arrival, TimeOnly? departure, string limit) => new()
    {
        Number = number, Type = new TrainType("Os"), Variant = -1, Name = number == "1921" ? "TAT" : "", Routing = routing,
        Arrival = arrival, Departure = departure, Track = new Track { Key = "1", Name = "1" }, Operator = Operator.None,
        DateLimitText = limit, ZaciatokPlatnosti = From, KoniecPlatnosti = To
    };
}
