namespace GVDEditor.Domain.Analysis;

/// <summary>
/// Kody druhov problemov analyzy (stlpec Kod panela Problemy, MCP a dokumentacia) - nemenit, dokumentacia ich pouziva
/// ako nazvy.
/// </summary>
internal static class ProblemCodes
{
    /// <summary>Grafikonu uplynula platnost dat.</summary>
    public const string DataExpired = "DataExpired";

    /// <summary>Prazdny TabTab.</summary>
    public const string EmptyTabTab = "EmptyTabTab";

    /// <summary>Katalogova tabula bez riadkov (segmentov).</summary>
    public const string CatalogWithoutRows = "CatalogWithoutRows";

    /// <summary>Tabula, ktora sa nikde nepouziva.</summary>
    public const string UnusedTable = "UnusedTable";

    /// <summary>TabTab, ktory sa nikde nepouziva.</summary>
    public const string UnusedTabTab = "UnusedTabTab";

    /// <summary>Chyby alebo upozornenia kontroly TabTab.</summary>
    public const string TabTabErrors = "TabTabErrors";

    /// <summary>Text na tabuli bez realizacie.</summary>
    public const string TextWithoutRealization = "TextWithoutRealization";

    /// <summary>Text na tabuli bez vlakov.</summary>
    public const string TextWithoutTrains = "TextWithoutTrains";

    /// <summary>Vyrovnavacia pamat meskani je starsia ako zoznam meskani.</summary>
    public const string StaleDelayCache = "StaleDelayCache";

    /// <summary>Grafikon nema stavovy diagram.</summary>
    public const string StateDgmMissing = "StateDgmMissing";

    /// <summary>Stavovy diagram sa neda nacitat.</summary>
    public const string StateDgmUnreadable = "StateDgmUnreadable";

    /// <summary>Chyby alebo upozornenia kontroly stavoveho diagramu.</summary>
    public const string StateDgmErrors = "StateDgmErrors";

    /// <summary>Hlasena stanica bez nahravky v zvukovej banke.</summary>
    public const string StationWithoutRecording = "StationWithoutRecording";

    /// <summary>Chyby alebo upozornenia okna Upravit vlak.</summary>
    public const string InvalidTrain = "InvalidTrain";

    /// <summary>Polozka lokalnych nastaveni, ktoru by stranka neulozila alebo s nedostatkami.</summary>
    public const string InvalidSetting = "InvalidSetting";

    /// <summary>Cislo pisma, ktore tabula ELEN dostane ako riadiaci znak.</summary>
    public const string ElenControlFont = "ElenControlFont";

    /// <summary>Nastavenia INISSu konfiguracie spustania chybaju.</summary>
    public const string InissSettingsMissing = "InissSettingsMissing";

    /// <summary>INISS cita iny subor, nez do ktoreho GVDEditor zapisuje.</summary>
    public const string InissFileName = "InissFileName";

    /// <summary>INISS ma vypnute posielanie na tabule.</summary>
    public const string TableOutputOff = "TableOutputOff";

    /// <summary>Tabula, ktorej INISS nic neposle.</summary>
    public const string UnservedTable = "UnservedTable";

    /// <summary>Chyba alebo upozornenie nastavenia linky.</summary>
    public const string InvalidLine = "InvalidLine";

    /// <summary>Linky tabul presmerovane na simulator.</summary>
    public const string TablesRedirected = "TablesRedirected";

    /// <summary>Tabula vypnuta v INISSe.</summary>
    public const string DisabledTable = "DisabledTable";

    /// <summary>Hodnoty tabul s poradovym cislom bez tabule.</summary>
    public const string OrphanTableSettings = "OrphanTableSettings";
}
