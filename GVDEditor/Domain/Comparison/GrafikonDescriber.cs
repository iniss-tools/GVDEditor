using System.Globalization;
using GVDEditor.Domain.Documents;
using GVDEditor.Domain.Editing;
using GVDEditor.Domain.Entities;
using GVDEditor.Domain.Exchange;
using GVDEditor.Formats;
using GVDEditor.Properties;
using ToolsCore.Iniss.Comparison;

namespace GVDEditor.Domain.Comparison;

/// <summary>
/// Opis grafikonu na porovnanie: kazdy vlak a polozka nastavenia stanice ako zoznam udajov s textami. Opis otvoreneho
/// grafikonu sa robi na vlakne okna, potom uz porovnanie nepotrebuje menitelne data.
/// </summary>
internal static class GrafikonDescriber
{
    /// <summary>
    /// Opis grafikonu.
    /// </summary>
    /// <param name="name">Popis grafikonu vo vysledku.</param>
    /// <param name="gvd">Hlavicka grafikonu (obdobie).</param>
    /// <param name="document">Grafikon.</param>
    /// <param name="trainNames">Nazvy vlakov zo zvukovej banky.</param>
    /// <param name="folder">Priecinok grafikonu (stavovy diagram); <see langword="null" /> = bez stavoveho diagramu.</param>
    /// <param name="settings">Opisat aj nastavenia stanice.</param>
    /// <param name="targets">Vlaky su ciele dvojkliku (otvoreny grafikon).</param>
    public static GrafikonDescription Describe(string name, GVDInfo gvd, GrafikonDocument document, IReadOnlyList<TrainName> trainNames, string? folder,
        bool settings, bool targets)
    {
        var names = trainNames.GroupBy(trainName => trainName.Key).ToDictionary(group => group.Key, group => group.First().Name);
        var boardTexts = BoardTexts(document);
        var trains = document.Trains.Select(train => new TrainEntry(
            train.Number + "|" + (train.Type?.Key ?? ""),
            (train.Type?.Key + " " + train.Number).Trim(),
            train.Variant < 0 ? "" : train.Variant.ToString(CultureInfo.CurrentCulture),
            TrainMerging.RunningDays(train),
            train.Routing == Routing.Vychadzajuci ? null : train.Arrival,
            train.Routing == Routing.Konciaci ? null : train.Departure,
            TrainFields(train, gvd, names, boardTexts.GetValueOrDefault(train) ?? []),
            targets ? train : null)).ToList();

        return new GrafikonDescription(name, gvd.StartValidTimeTable, gvd.EndValidTimeTable, trains,
            settings ? Settings(document, folder, targets) : []);
    }

    private static List<FieldValue> TrainFields(Train train, GVDInfo gvd, Dictionary<string, string> names,
        List<(string Table, string Text)> boardTexts)
    {
        var route = train.StaniceZoSmeru.Concat(train.StaniceDoSmeru).ToList();
        List<FieldValue> fields =
        [
            new(Resources.TrainTable_Name, train.Name is { Length: > 0 } key && names.TryGetValue(key, out var text) ? text : train.Name ?? ""),
            new(Resources.TrainTable_Routing, train.Routing?.Name ?? ""),
            new(Resources.TrainTable_Arrival, Time(train.Routing != Routing.Vychadzajuci ? train.Arrival : null)),
            new(Resources.TrainTable_Departure, Time(train.Routing != Routing.Konciaci ? train.Departure : null)),
            new(Resources.TrainTable_Track, train.Track?.Key ?? ""),
            new(Resources.TrainTable_TrackDeparture, train.TrackDeparture?.Key ?? ""),
            new(Resources.TrainList_Route, string.Join(" – ", route.Select(station => station.Name))),
            new(Resources.Compare_ShortReport, string.Join(", ", route.Where(station => station.IsInShortReport).Select(station => station.Name))),
            new(Resources.Compare_LongReport, string.Join(", ", route.Where(station => station.IsInLongReport).Select(station => station.Name))),
            new(Resources.TrainTable_DateLimit, train.DateLimitText ?? ""),
            new(Resources.Compare_Validity, Validity(train, gvd)),
            new(Resources.TrainTable_Operator, train.Operator is null || train.Operator.Id == Operator.None.Id ? "" : train.Operator.Name),
            new(Resources.TrainTable_Languages, string.Join(", ", train.Languages.Select(language => language.Key).Order(StringComparer.Ordinal))),
            new(Resources.TrainTable_LineArrival, train.LineArrival ?? ""),
            new(Resources.TrainTable_LineDeparture, train.LineDeparture ?? ""),
            new(Resources.Compare_Attributes, Attributes(train)),
            new(Resources.TrainTable_Lockout, train.LockoutNumber == 0 ? "" : train.LockoutNumber.ToString(CultureInfo.CurrentCulture)),
            new(Resources.TrainTable_Motor, train.IsMotorovy ? Resources.Compare_Yes : ""),
            new(Resources.Compare_Additions, string.Join("; ", train.Doplnky.Select(Addition).Order(StringComparer.CurrentCulture))),
            new(Resources.Compare_Radenie, string.Join("; ", train.Radenia.Select(Radenie)))
        ];
        foreach (var group in boardTexts.GroupBy(entry => entry.Table))
            fields.Add(new FieldValue(string.Format(CultureInfo.CurrentCulture, Resources.Compare_BoardText, group.Key),
                string.Join(" | ", group.Select(entry => entry.Text))));
        return fields;
    }

    // texty vlakov na tabuliach podla vlaku (texty odkazuju na instanciu vlaku)
    private static Dictionary<Train, List<(string Table, string Text)>> BoardTexts(GrafikonDocument document)
    {
        var result = new Dictionary<Train, List<(string, string)>>(ReferenceEqualityComparer.Instance);
        foreach (var tableText in document.TableTexts)
            foreach (var entry in tableText.Trains.Where(entry => entry.Train is not null))
            {
                if (!result.TryGetValue(entry.Train, out var texts))
                    result[entry.Train] = texts = [];
                texts.Add((tableText.Name is { Length: > 0 } name ? name : tableText.Key, entry.Text ?? ""));
            }

        return result;
    }

    // obdobie grafikonu = prazdne (pri grafikonoch roznych obdobi by sa inak lisil kazdy vlak)
    private static string Validity(Train train, GVDInfo gvd) =>
        train.ZaciatokPlatnosti == gvd.StartValidTimeTable && train.KoniecPlatnosti == gvd.EndValidTimeTable
            ? ""
            : train.ZaciatokPlatnosti.ToString("d", CultureInfo.CurrentCulture) + " – " + train.KoniecPlatnosti.ToString("d", CultureInfo.CurrentCulture);

    private static string Attributes(Train train)
    {
        List<string> flags = [];
        if (train.IsMedzistatny) flags.Add(Resources.Compare_FlagInternational);
        if (train.IsMiestenkovy) flags.Add(Resources.Compare_FlagReservation);
        if (train.IsMimoriadny) flags.Add(Resources.Compare_FlagExtra);
        if (train.IsDialkovy) flags.Add(Resources.Compare_FlagLongDistance);
        if (train.IsIbaLozkovy) flags.Add(Resources.Compare_FlagSleeper);
        if (train.IsNizkopodlazny) flags.Add(Resources.Compare_FlagLowFloor);
        if (train.IsPrestupovy) flags.Add(Resources.Compare_FlagTransfer);
        if (train.IsPriznakO) flags.Add(Resources.Compare_FlagO);
        return string.Join(", ", flags);
    }

    private static string Addition(Dodatok addition)
    {
        var types = string.Join(", ", addition.ChosenReports.Select(report => report.Type.Name));
        return types.Length == 0 ? addition.Name : addition.Name + " (" + types + ")";
    }

    private static string Radenie(Radenie radenie) =>
        string.IsNullOrEmpty(radenie.DatObm) ? radenie.Text : radenie.Text + " [" + radenie.DatObm + "]";

    private static string Time(TimeOnly? time) => time?.ToString("HH:mm", CultureInfo.InvariantCulture) ?? "";

    private static string Number(int value) => value.ToString(CultureInfo.CurrentCulture);

    private static List<SettingEntry> Settings(GrafikonDocument document, string? folder, bool targets)
    {
        var entries = new List<SettingEntry>();
        SettingsTarget? Target(SettingsArea area, object? item) => targets ? new SettingsTarget(area, item) : null;

        entries.AddRange(document.Tracks.Select(track => new SettingEntry(Resources.Compare_AreaTrack, track.Key, track.Key,
        [
            new(Resources.TrainTable_Name, track.Name ?? ""),
            new(Resources.Compare_FullName, track.FullName ?? ""),
            new(Resources.Compare_Platform, track.Platform?.Key ?? ""),
            new(Resources.Compare_Sound, track.SoundName ?? ""),
            new(Resources.Compare_Tables, string.Join(", ", track.Tables.Select(table => table.Key))),
            new(Resources.Compare_TrackTexts, string.Join(" / ", new[] { track.PlatformTrackText, track.AltTrackText }.Where(text => !string.IsNullOrEmpty(text))))
        ], Target(SettingsArea.Tracks, track))));

        entries.AddRange(document.Platforms.Select(platform => new SettingEntry(Resources.Compare_AreaPlatform, platform.Key, platform.Key,
            [new(Resources.Compare_FullName, platform.FullName ?? ""), new(Resources.Compare_Sound, platform.SoundName ?? "")], Target(SettingsArea.Platforms, platform))));

        entries.AddRange(document.Operators.Select(op => new SettingEntry(Resources.Compare_AreaOperator, Number(op.Id), op.Name,
            [new(Resources.TrainTable_Name, op.Name)], Target(SettingsArea.Operators, op))));

        entries.AddRange(document.CustomStations.Select(station => new SettingEntry(Resources.Compare_AreaStation, station.ID,
            station.Name + " (" + station.ID + ")", [new(Resources.TrainTable_Name, station.Name)], Target(SettingsArea.Stations, station))));

        entries.AddRange(document.LocalLanguages.Select(language => new SettingEntry(Resources.Compare_AreaLanguage, language.Key, language.Key,
            [new(Resources.TrainTable_Name, language.Name)], Target(SettingsArea.Languages, language))));

        entries.AddRange(document.ReportTypes.Select(type => new SettingEntry(Resources.Compare_AreaReportType, type.Key, type.Name,
            [new(Resources.TrainTable_Name, type.Name), new(Resources.Compare_Char, type.Char)], null)));

        entries.AddRange(document.TablePhysicals.Select(table => new SettingEntry(Resources.Compare_AreaPhysical, table.Key, table.Key,
        [
            new(Resources.TrainTable_Name, table.Name ?? ""),
            new(Resources.Compare_Catalog, table.TableCatalog?.Key ?? ""),
            new(Resources.Compare_Port, Number(table.CommunicationPort)),
            new(Resources.Compare_RecordCount, Number(table.RecCount)),
            new(Resources.Compare_Comment, table.Comment ?? "")
        ], Target(SettingsArea.PhysicalTables, table))));

        entries.AddRange(document.TableLogicals.Select(table => new SettingEntry(Resources.Compare_AreaLogical, table.Key, table.Key,
        [
            new(Resources.TrainTable_Name, table.Name ?? ""),
            new(Resources.Compare_View, table.ViewType?.Name ?? ""),
            new(Resources.Compare_Flags, table.TypeViewFlags ?? ""),
            new(Resources.Compare_Records, Number(table.Records.Count)),
            new(Resources.Compare_Comment, table.Comment ?? "")
        ], Target(SettingsArea.LogicalTables, table))));

        entries.AddRange(document.TableCatalogs.Select(table => new SettingEntry(Resources.Compare_AreaCatalog, table.Key, table.Key,
        [
            new(Resources.TrainTable_Name, table.Name ?? ""),
            new(Resources.Compare_Manufacturer, table.Manufacturer?.Name ?? ""),
            new(Resources.Compare_RecordCount, Number(table.MaxRecCount)),
            new(Resources.Compare_Items, string.Join(", ", table.Items.Select(item => item.Key))),
            new(Resources.Compare_Comment, table.Comment ?? "")
        ], Target(SettingsArea.CatalogTables, table))));

        entries.AddRange(document.TableTexts.Select(text => new SettingEntry(Resources.Compare_AreaTableText, text.Key, text.Key,
        [
            new(Resources.TrainTable_Name, text.Name ?? ""),
            new(Resources.Compare_Comment, text.Comment ?? ""),
            new(Resources.Compare_Realizations, string.Join(", ", text.Realizations.Select(r => r.Table?.Key + ":" + r.Item?.Key)))
        ], Target(SettingsArea.TableTexts, text))));

        entries.AddRange(document.TabTabs.Select(tabTab => new SettingEntry(Resources.Compare_AreaTabTab, tabTab.Key, tabTab.Key,
            [new(Resources.Compare_Code, tabTab.Text ?? "")], Target(SettingsArea.TabTab, tabTab))));

        if (folder is not null && File.Exists(StateDgmFile.PathOf(folder)))
            entries.Add(new SettingEntry(Resources.Compare_AreaStateDgm, "statedgm", Resources.Compare_AreaStateDgm,
                [new(Resources.Compare_Code, File.ReadAllText(StateDgmFile.PathOf(folder), ToolsCore.Iniss.Tools.Encodings.Win1250))], Target(SettingsArea.StateDgm, null)));

        return entries;
    }
}
