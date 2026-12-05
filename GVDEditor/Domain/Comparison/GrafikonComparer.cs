using System.Globalization;
using GVDEditor.Properties;
using ToolsCore.Iniss.Comparison;

namespace GVDEditor.Domain.Comparison;

/// <summary>
/// Porovnanie dvoch opisanych grafikonov 3.39. Polozka vysledku je vlak (cislo a druh); jeho varianty sa sparuju podla
/// dni jazdy (pri grafikonoch roznych obdobi podla dni v tyzdni) a pridana alebo zrusena varianta je zmena vlaku.
/// Nastavenia stanice sa paruju podla kluca, kod (TabTab, stavovy diagram) sa porovna bez podrobnosti po riadkoch.
/// </summary>
internal static class GrafikonComparer
{
    /// <summary>
    /// Zmeny z povodneho na novy grafikon.
    /// </summary>
    public static CompareResult Compare(GrafikonDescription oldGrafikon, GrafikonDescription newGrafikon)
    {
        ArgumentNullException.ThrowIfNull(oldGrafikon);
        ArgumentNullException.ThrowIfNull(newGrafikon);

        var items = new List<CompareItem>();
        items.AddRange(CompareTrains(oldGrafikon, newGrafikon));
        foreach (var area in newGrafikon.Settings.Select(entry => entry.Area).Concat(oldGrafikon.Settings.Select(entry => entry.Area)).Distinct())
            items.AddRange(EntityComparison.ByKey(area,
                    oldGrafikon.Settings.Where(entry => entry.Area == area),
                    newGrafikon.Settings.Where(entry => entry.Area == area),
                    entry => entry.Key, entry => entry.Title, entry => entry.Fields, entry => entry.Target)
                .Select(SummarizeCode));
        return new CompareResult(oldGrafikon.Name, newGrafikon.Name, items);
    }

    private static IEnumerable<CompareItem> CompareTrains(GrafikonDescription oldGrafikon, GrafikonDescription newGrafikon)
    {
        var oldGroups = Groups(oldGrafikon.Trains);
        var newGroups = Groups(newGrafikon.Trains);
        var area = Resources.Compare_AreaTrain;

        foreach (var (key, news) in newGroups)
        {
            if (!oldGroups.TryGetValue(key, out var olds))
            {
                var multi = news.Count > 1;
                var changes = news.SelectMany(entry => EntityComparison.Whole(entry.Fields, added: true, Prefix(entry, multi))).ToList();
                yield return new CompareItem(ChangeKind.Added, area, news[0].Title, changes) { Target = news[0].Target };
                continue;
            }

            if (CompareVariants(olds, news, oldGrafikon, newGrafikon) is { Count: > 0 } variantChanges)
                yield return new CompareItem(ChangeKind.Changed, area, news[0].Title, variantChanges) { Target = news[0].Target };
        }

        foreach (var (key, olds) in oldGroups.Where(group => !newGroups.ContainsKey(group.Key)))
        {
            var multi = olds.Count > 1;
            var changes = olds.SelectMany(entry => EntityComparison.Whole(entry.Fields, added: false, Prefix(entry, multi))).ToList();
            yield return new CompareItem(ChangeKind.Removed, area, olds[0].Title, changes);
        }
    }

    // varianty vlaku: dvojice od najpodobnejsich dni, nesparovana varianta je pridana alebo zrusena
    private static List<FieldChange> CompareVariants(List<TrainEntry> olds, List<TrainEntry> news, GrafikonDescription oldGrafikon,
        GrafikonDescription newGrafikon)
    {
        var oldPeriod = (oldGrafikon.From, oldGrafikon.To);
        var newPeriod = (newGrafikon.From, newGrafikon.To);
        var pairs = Pairing.Match(olds, news, (a, b) => DaySimilarity.Score(a.Days, oldPeriod, b.Days, newPeriod)
                                                         + (a.Arrival == b.Arrival ? 0.01 : 0) + (a.Departure == b.Departure ? 0.01 : 0));
        var multi = olds.Count > 1 || news.Count > 1;
        var changes = new List<FieldChange>();
        var pairedOld = pairs.Select(pair => pair.Old).ToHashSet();
        var pairedNew = pairs.ToDictionary(pair => pair.New, pair => pair.Old);

        for (var n = 0; n < news.Count; n++)
            changes.AddRange(pairedNew.TryGetValue(n, out var o)
                ? EntityComparison.Fields(olds[o].Fields, news[n].Fields, Prefix(news[n], multi))
                : EntityComparison.Whole(news[n].Fields, added: true, Prefix(news[n], multi)));
        for (var o = 0; o < olds.Count; o++)
            if (!pairedOld.Contains(o))
                changes.AddRange(EntityComparison.Whole(olds[o].Fields, added: false, Prefix(olds[o], multi)));
        return changes;
    }

    private static string Prefix(TrainEntry entry, bool multi) =>
        multi ? string.Format(CultureInfo.CurrentCulture, Resources.Compare_VariantPrefix, entry.Variant) : "";

    // vlaky podla kluca v poradi prveho vyskytu
    private static Dictionary<string, List<TrainEntry>> Groups(IReadOnlyList<TrainEntry> trains)
    {
        var groups = new Dictionary<string, List<TrainEntry>>(StringComparer.Ordinal);
        foreach (var train in trains)
        {
            if (!groups.TryGetValue(train.Key, out var list))
                groups[train.Key] = list = [];
            list.Add(train);
        }

        return groups;
    }

    // kod sa vo vysledku ukaze poctom riadkov - cely text by sa do bunky nezmestil
    private static CompareItem SummarizeCode(CompareItem item)
    {
        var code = Resources.Compare_Code;
        if (!item.Changes.Any(change => change.Field == code))
            return item;

        var changes = item.Changes.Select(change =>
        {
            if (change.Field != code)
                return change;
            var oldLines = Lines(change.Old);
            var newLines = Lines(change.New);
            var oldText = change.Old.Length == 0 ? "" : string.Format(CultureInfo.CurrentCulture, Resources.Compare_CodeLines, oldLines);
            var newText = change.New.Length == 0
                ? ""
                : string.Format(CultureInfo.CurrentCulture, oldLines == newLines && change.Old.Length > 0 ? Resources.Compare_CodeChanged : Resources.Compare_CodeLines,
                    newLines);
            return change with { Old = oldText, New = newText };
        }).ToList();
        return item with { Changes = changes };
    }

    private static int Lines(string text) => text.Length == 0 ? 0 : text.TrimEnd('\r', '\n').Split('\n').Length;
}
