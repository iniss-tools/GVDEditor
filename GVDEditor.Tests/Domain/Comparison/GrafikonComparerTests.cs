using System.Globalization;
using GVDEditor.Domain.Comparison;
using GVDEditor.Domain.Documents;
using GVDEditor.Domain.Entities;
using GVDEditor.Properties;
using ToolsCore.Iniss.Comparison;

namespace GVDEditor.Tests.Domain.Comparison;

/// <summary>
/// Porovnanie grafikonov: vlaky podla cisla a druhu, varianty podla dni (aj pri roznych obdobiach), nastavenia stanice
/// a kod v sumari.
/// </summary>
[TestClass]
public class GrafikonComparerTests
{
    private static readonly TrainType Os = new("Os");
    private static readonly TrainType R = new("R");

    [TestMethod]
    public void Vlaky_PridanyZrusenyAZmenenyCas()
    {
        var gvd = Gvd(new DateOnly(2026, 3, 2));
        var old = Describe(gvd, Document(gvd, Make(Os, "3611", 1, "", "1", new TimeOnly(6, 20)), Make(Os, "3612", 1, "", "1", new TimeOnly(7, 20))));
        var current = Describe(gvd, Document(gvd, Make(Os, "3611", 1, "", "1", new TimeOnly(6, 25)), Make(R, "600", 1, "", "1", new TimeOnly(8, 0))));

        var items = GrafikonComparer.Compare(old, current).Items;

        Assert.HasCount(3, items);
        Assert.AreEqual((ChangeKind.Changed, "Os 3611"), (items[0].Kind, items[0].Title));
        Assert.AreEqual(new FieldChange(Resources.TrainTable_Departure, "06:20", "06:25"), items[0].Changes.Single());
        Assert.AreEqual((ChangeKind.Added, "R 600"), (items[1].Kind, items[1].Title));
        Assert.AreEqual((ChangeKind.Removed, "Os 3612"), (items[2].Kind, items[2].Title));
        Assert.IsNotNull(items[0].Target);
        Assert.IsNull(items[2].Target);
    }

    [TestMethod]
    public void Varianty_ParujePodlaDniNiePodlaPoradia()
    {
        var gvd = Gvd(new DateOnly(2026, 3, 2));
        var old = Describe(gvd, Document(gvd,
            Make(Os, "3611", 1, "ide v 1-5", "1", new TimeOnly(6, 20)),
            Make(Os, "3611", 2, "ide v 6,7", "2", new TimeOnly(7, 20))));
        var current = Describe(gvd, Document(gvd,
            Make(Os, "3611", 1, "ide v 6,7", "3", new TimeOnly(7, 20)),
            Make(Os, "3611", 2, "ide v 1-5", "1", new TimeOnly(6, 20))));

        var item = GrafikonComparer.Compare(old, current).Items.Single();

        var change = item.Changes.Single();
        Assert.AreEqual(string.Format(CultureInfo.CurrentCulture, Resources.Compare_VariantPrefix, "1") + Resources.TrainTable_Track, change.Field);
        Assert.AreEqual(("2", "3"), (change.Old, change.New));
    }

    [TestMethod]
    public void RozneObdobia_VariantyPodlaDniVTyzdni()
    {
        var oldGvd = Gvd(new DateOnly(2025, 3, 3));
        var old = Describe(oldGvd, Document(oldGvd,
            Make(Os, "3611", 1, "ide v 1-5", "1", new TimeOnly(6, 20)),
            Make(Os, "3611", 2, "ide v 6,7", "1", new TimeOnly(7, 20))));
        var newGvd = Gvd(new DateOnly(2026, 3, 2));
        var current = Describe(newGvd, Document(newGvd,
            Make(Os, "3611", 1, "ide v 6,7", "1", new TimeOnly(7, 20)),
            Make(Os, "3611", 2, "ide v 1-5", "1", new TimeOnly(6, 30))));

        var item = GrafikonComparer.Compare(old, current).Items.Single();

        var change = item.Changes.Single();
        Assert.EndsWith(Resources.TrainTable_Departure, change.Field);
        Assert.AreEqual(("06:20", "06:30"), (change.Old, change.New));
    }

    [TestMethod]
    public void Nastavenia_ZmenenaKolajAKodPoctomRiadkov()
    {
        var gvd = Gvd(new DateOnly(2026, 3, 2));
        var oldDocument = Document(gvd);
        oldDocument.Tracks.Add(new Track("1", "1", "Koľaj 1", Platform.None, "", "1"));
        oldDocument.TabTabs.Add(new TableTabTab { Key = "T1", Text = "a\r\nb\r\n" });
        var newDocument = Document(gvd);
        newDocument.Tracks.Add(new Track("1", "1a", "Koľaj 1", Platform.None, "", "1"));
        newDocument.TabTabs.Add(new TableTabTab { Key = "T1", Text = "a\r\nc\r\n" });

        var items = GrafikonComparer.Compare(Describe(gvd, oldDocument), Describe(gvd, newDocument)).Items;

        var track = items.Single(item => item.Area == Resources.Compare_AreaTrack);
        Assert.AreEqual(new FieldChange(Resources.TrainTable_Name, "1", "1a"), track.Changes.Single());
        Assert.AreEqual(new SettingsTarget(SettingsArea.Tracks, newDocument.Tracks[0]), track.Target);
        var code = items.Single(item => item.Area == Resources.Compare_AreaTabTab).Changes.Single();
        Assert.AreEqual(string.Format(CultureInfo.CurrentCulture, Resources.Compare_CodeLines, 2), code.Old);
        Assert.AreEqual(string.Format(CultureInfo.CurrentCulture, Resources.Compare_CodeChanged, 2), code.New);
    }

    [TestMethod]
    public void BezNastaveni_LenVlaky()
    {
        var gvd = Gvd(new DateOnly(2026, 3, 2));
        var oldDocument = Document(gvd);
        oldDocument.Tracks.Add(new Track("1", "1", "Koľaj 1", Platform.None, "", "1"));

        var result = GrafikonComparer.Compare(
            GrafikonDescriber.Describe("A", gvd, oldDocument, [], null, settings: false, targets: false),
            GrafikonDescriber.Describe("B", gvd, Document(gvd), [], null, settings: false, targets: true));

        Assert.IsEmpty(result.Items);
        Assert.AreEqual(("A", "B"), (result.OldName, result.NewName));
    }

    private static GrafikonDescription Describe(GVDInfo gvd, GrafikonDocument document) =>
        GrafikonDescriber.Describe("grafikon", gvd, document, [], null, settings: true, targets: true);

    // tyzden od pondelka
    private static GVDInfo Gvd(DateOnly monday) => new()
    {
        ThisStation = new Station("1", "Stanica"), StartValidTimeTable = monday, EndValidTimeTable = monday.AddDays(6)
    };

    private static GrafikonDocument Document(GVDInfo gvd, params Train[] trains)
    {
        foreach (var train in trains)
        {
            train.ZaciatokPlatnosti = gvd.StartValidTimeTable;
            train.KoniecPlatnosti = gvd.EndValidTimeTable;
        }

        return new GrafikonDocument { Trains = new TrainBindingList(trains) };
    }

    private static Train Make(TrainType type, string number, int variant, string limit, string track, TimeOnly departure) => new()
    {
        Number = number, Type = type, Variant = variant, Name = "", Routing = Routing.Vychadzajuci, Departure = departure,
        Track = new Track { Key = track, Name = track }, Operator = Operator.None, DateLimitText = limit
    };
}
