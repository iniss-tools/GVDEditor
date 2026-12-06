using System.Globalization;
using System.Reflection;
using System.Text;
using ExControls;
using GVDEditor.Config;
using GVDEditor.Integration.Elis;
using GVDEditor.Integration.PlanRadenia;
using ToolsCore.Iniss.Calendar;
using GVDEditor.Domain.Editing;
using GVDEditor.Domain.Entities;
using GVDEditor.Formats;
using GVDEditor.Integration;
using GVDEditor.TabTabEditor;
using GVDEditor.Domain.Exchange;
using GVDEditor.UI.Analysis;
using GVDEditor.UI.Compare;
using ToolsCore.Forms.Compare;
using ToolsCore.Forms.Print;
using ToolsCore.Iniss.Comparison;
using GVDEditor.UI.Controls;
using GVDEditor.UI.Dialogs;
using GVDEditor.UI.EditTrain;
using GVDEditor.UI.Export;
using GVDEditor.UI.Import;
using GVDEditor.UI.InissSettings;
using GVDEditor.UI.Main;
using GVDEditor.UI.Settings;
using GVDEditor.UI.StateDgm;
using GVDEditor.UI.TabTab;
using ToolsCore.Iniss.Entities;
using ToolsCore.Iniss.StateDgm;
using ToolsCore.Iniss.Tools;
using ToolsCore.Forms.Calendar;

namespace GVDEditor.DocScreenshots;

/// <summary>
/// Zoznam snímok. Každá snímka je okno (a pri oknách so záložkami každá záložka zvlášť),
/// uložené ako <c>&lt;priečinok&gt;/&lt;názov&gt;-light.png</c> a <c>-dark.png</c>.
/// Názov záložky sa odvodí z jej textu (Fyzické tabule → fyzicke-tabule).
/// </summary>
internal sealed class Shots(Program.Options options, string theme, List<string> log)
{
    // polia dátumov od/do v okne Nový grafikon
    private static readonly string[] FromPickers = ["dtpDataOd", "dtpGVDOd"];
    private static readonly string[] ToPickers = ["dtpDataDo", "dtpGVDDo"];

    private int _count;

    public int Run(string gvdPath)
    {
        var installDir = Path.GetDirectoryName(Path.GetDirectoryName(gvdPath))!;
        log.Add($"krok: otvorenie hlavného okna ({theme})");
        var main = Program.OpenMain(installDir);
        try
        {
            var gvdDir = Periods(main).First();
            var trains = Program.Context.Document.Trains;
            var express = trains.First(t => t.Number == "521");

            // hlavné okno s vybraným rýchlikom
            Shot("hlavne-okno/hlavne-okno", main, form =>
            {
                // panel Problemy dole berie miesto tabulke vlakov
                Resize(form, 1420, 760);
                SelectTrain(form, trains.IndexOf(express));
            }, dispose: false);

            // nový grafikon pre ďalšiu stanicu na obdobie 2026/2027
            Shot("novy-grafikon/novy-grafikon", () => new FNewGrafikon(Program.Context, Periods(main)), form =>
            {
                foreach (var name in FromPickers)
                    ((ExDateTimePicker)Field(form, name)).Value = new DateTime(2026, 12, 13);
                foreach (var name in ToPickers)
                    ((ExDateTimePicker)Field(form, name)).Value = new DateTime(2027, 12, 11);
                var station = (ComboBox)Field(form, "cbStationName");
                station.SelectedIndex = station.Items.Cast<object>().ToList().FindIndex(o => o.ToString() == "Veľká Ves");
                ((TextBoxBase)Field(form, "tbDirIniss")).Select(0, 0);
            });
            // na záložke Radenie vybrané radenie v pracovné dni
            Shot("uprava-vlaku", () => new FEditTrain(Program.Context, express, trains.IndexOf(express), gvdDir.GVD, false, gvdDir.Dir.FullPath),
                form =>
                {
                    Resize(form, 960, 680);
                    SelectListItem(form, "listRadenia", 0);

                    // dodatok D1002 hlásený pri Přijíždí (obe podoby) a pri Zastavil (dlhé) - pridaný tlačidlom Pridať
                    var dodatky = (Control)Field(form, "dodatkyPage");
                    SelectCombo(form, "cbAdd", 1);
                    dodatky.GetType().GetMethod("bAdd_Click", BindingFlags.NonPublic | BindingFlags.Instance)!
                        .Invoke(dodatky, [dodatky, EventArgs.Empty]);
                    var table = dodatky.Controls.Find("matrix", true).Single().Controls.OfType<DataGridView>().Single();
                    foreach (DataGridViewRow row in table.Rows)
                    {
                        var type = row.Cells[0].Value as string;
                        if (type == "Přijíždí")
                            row.Cells[1].Value = row.Cells[2].Value = true;
                        else if (type == "Zastavil")
                            row.Cells[1].Value = true;
                    }
                }, tabs: true);

            // kópia rýchlika je jeho druhou variantou - skupina variant s prekrytím dní na stránke Platnosť
            Shot("uprava-vlaku/varianty", () => new FEditTrain(Program.Context, express, trains.Count, gvdDir.GVD, true, gvdDir.Dir.FullPath,
                EditTrainPage.Platnost), form => Resize(form, 960, 680));

            // skladanie radenia: vybraná druhá nahrávka „číslo“ a priečinok s vlastnosťami vozňov
            Shot("radenie/uprava-radenia", () => new FRadenie(Program.Context, [.. express.Radenia[0].Sounds]), form =>
            {
                SelectCombo(form, "cbSoundDir", ((ComboBox)Field(form, "cbSoundDir")).Items.IndexOf(FyzGroupType.Vozy1));
                SelectListItem(form, "listAllSounds", 0);
                SelectListItem(form, "listRadenie", 5);
            });
            // na stránke Nástupištia a koľaje vybrať koľaj (údaje koľaje sú zaujímavejšie ako nástupište)
            // okná nastavení väčšie ako predvolené, nech je na snímke viac údajov vybranej položky
            Shot("lokalne-nastavenia", () => new FLocalSettings(Program.Context, gvdDir), form =>
            {
                Resize(form, 980, 700);
                Descendants(form).OfType<PlatformsTracksPage>().Single().SelectFirstTrack();
            }, tabs: true);
            // vypnuta anglictina - pod zoznamom upozornenie na vlaky, ktore ju maju zapnutu (okno sa zavrie bez OK)
            Shot("lokalne-nastavenia/jazyky-hlaseni-upozornenie",
                () => new FLocalSettings(Program.Context, gvdDir, LocalSettingsPage.JazykyHlaseni), form =>
                {
                    Resize(form, 980, 700);
                    var page = Descendants(form).OfType<GrafikonLanguagesPage>().Single();
                    Descendants(page).OfType<CheckedListBox>().Single().SetItemChecked(1, false);
                    Pump.Events();
                });
            Shot("globalne-nastavenia",() => new FGlobalSettings(Program.Context, Periods(main)), form => Resize(form, 900, 620), tabs: true);
            // grafikon, ktory siri tratovu kolaj dalej, uplatni spravy pre vlak mimo stanice na dalsie stanice
            // a je aktivny len s prepinacom /3
            Shot("globalne-nastavenia/priznaky-grafikonu",
                () => new FDirListFlags(gvdDir, DirListFlags.Parse("ZK3")));

            // chyba na stránke: dopravca bez názvu - okno sa zavrie bez OK, takže Zrušiť zmenu vráti
            var errorForm = new FLocalSettings(Program.Context, gvdDir, LocalSettingsPage.Dopravcovia);
            Shot("okna-nastaveni/chyba", errorForm, form =>
            {
                Resize(form, 900, 560);
                // druha chyba na inej stranke - v strome je vidno cervenu stranku (vybrana by ju prekryla)
                var view = Descendants(form).OfType<ExOptionsView>().Single();
                var stations = Descendants(form).OfType<CustomStationsPage>().Single();
                var operatorsPanel = view.SelectedPanel;
                view.SelectedPanel = (ExOptionsPanel)stations.Parent!;
                Pump.Events();
                var stationGrid = Descendants(stations).OfType<DataGridView>().Single();
                if (stationGrid.Rows.Count > 0)
                    stationGrid.Rows[0].Cells[1].Value = "";
                view.SelectedPanel = operatorsPanel;
                Pump.Events();

                var grid = Descendants(Descendants(form).OfType<OperatorsPage>().Single())
                    .OfType<DataGridView>().Single();
                grid.Rows[1].Cells[1].Value = "";
                grid.CurrentCell = grid.Rows[1].Cells[0];
            }, dispose: false);
            errorForm.Close();
            errorForm.Dispose();
            Shot("nastavenia-programu/nastavenia-programu", () => new FAppSettings(Program.Context));
            Shot("nastavenia-programu/vzhlad", () =>
            {
                var form = new FAppSettings(Program.Context);
                form.PreselectMenuItem("pAppearance");
                return form;
            });
            Shot("nastavenia-programu/klavesove-skratky", () =>
            {
                var form = new FAppSettings(Program.Context, null, (IEnumerable<ToolsCore.Commands.AppCommand>)Field(main, "_commands"));
                form.PreselectMenuItem("pShortcuts");
                return form;
            });
            // vybrany sluzobny vlak - oranzova na bielom ukaze upozornenie na nizky kontrast
            Shot("nastavenia-programu/styly", () =>
            {
                var form = new FAppSettings(Program.Context);
                form.PreselectMenuItem("pStyles");
                return form;
            }, form =>
            {
                var tree = (TreeView)form.Controls.Find("tvKeys", true).Single();
                tree.SelectedNode = tree.Nodes.Cast<TreeNode>().SelectMany(n => n.Nodes.Cast<TreeNode>())
                    .First(n => (n.Tag as ToolsCore.XML.ColorKey)?.Id == "TrainType.Sl");
            });
            Shot("nastavenia-programu/pisma", () =>
            {
                var form = new FAppSettings(Program.Context);
                form.PreselectMenuItem("pFonts");
                return form;
            });
            Shot("nastavenia-programu/agenti", () =>
            {
                var form = new FAppSettings(Program.Context);
                form.PreselectMenuItem("pMcp");
                return form;
            });
            // okno Konfigurácie spúšťania: ostrá konfigurácia na tomto počítači a testovacia zdieľaná v dátach inštalácie
            Shot("spustanie-iniss/konfiguracie-spustania", () =>
            {
                var ctx = Program.Context;
                var live = new RunConfiguration { Name = "Dolné Mesto", Program = DemoInstallation.ExeName, NoRestore = true };
                var test = new RunConfiguration
                {
                    Name = "Dolné Mesto – test", Program = DemoInstallation.ExeName, Registry = "INISS Test", Multiuse = true, Minimize = true,
                    Shared = true, WhenRunning = WhenAlreadyRunning.NewInstance
                };
                ctx.RunConfigurations = new RunConfigurationSet(ctx.Workspace.INISSDir, [live, test], test.Id);
                return new FRunConfigurations(ctx, new InissProcessService(), new ToolsCore.Tools.DialogService());
            });
            // okno Nastavenia INISSu s ukážkovou konfiguráciou (len v pamäti, register sa nečíta)
            InissSettingsShots();

            // rozdelenie staršieho zápisu: jeden priečinok s dvoma obdobiami stanice (bloky /9900100)
            Shot("migracia-blokov/rozdelenie", () => new FBlockMigration(Program.Context, @"C:\INISS\DATA\DolneMesto",
            [
                new GvdBlock(1, 9900100, "Dolné Mesto", 118, new DateTime(2025, 12, 14), new DateTime(2026, 12, 12)) { DirName = "DolneMesto.2026" },
                new GvdBlock(2, 9900100, "Dolné Mesto", 124, new DateTime(2026, 12, 13), new DateTime(2027, 12, 11)) { DirName = "DolneMesto.2027_2" }
            ]), form => Resize(form, 760, 330));

            // import dát z CSV s hlavičkou: tri nové vlaky s trasou podľa čísel staníc
            const string importSample =
                "Číslo;Typ;Príchod;Odchod;Koľaj;Dátumové obmedzenie;Všetky stanice\n" +
                "3611;Os;;06:20;2;ide v 1-5;9900100,9900110,9900120\n" +
                "3612;Os;19:40;;2;ide v 6,7;9900120,9900110,9900100\n" +
                "1921;REX;08:48;08:50;1;ide denne;9900130,9900100,9900140\n";
            FImportData ImportForm()
            {
                var form = new FImportData(Program.Context, gvdDir.GVD);
                ((CheckBox)Field(form, "cboxFirstHeader")).Checked = true;
                form.GetType().GetMethod("LoadText", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(form, [importSample]);
                return form;
            }

            Shot("import-dat/import-dat", ImportForm, form => Resize(form, 900, 520));
            Shot("import-dat/typ-stlpca", () => new FColumnTypeSelect(), form => SelectListItem(form, "listColumnTypes", 5));

            // import z ELIS: voľby importu, priradenie staníc, ktoré ELIS pomenúva inak, a kontrola krátkeho hlásenia a poznámok
            Shot("import-z-elis/import-z-elis", () => new FelisImport(gvdDir, trains.Count, Periods(main)),
                form =>
                {
                    ((TextBoxBase)Field(form, "tbPlan")).Text = @"C:\Plány\Radenie_vlakov_2026.pdf";
                    ((TextBoxBase)Field(form, "tbAppPath")).Select(0, 0);
                });
            Shot("import-z-elis/priradenie-stanic",
                () => new FelisStations(Program.Context, ["Hraničná št.hr.", "Lipová zastávka", "Nová Obec", "Podhradie mesto"], Program.Context.Stations),
                form => Resize(form, 720, 420));
            Shot("import-z-elis/kontrola", () => new FelisReview(Program.Context, ElisReviewSample(trains)), form => Resize(form, 900, 500), tabs: true);
            ExportIniss2Shots(main);

            // analýza s nájdenými problémami: prázdny a nepoužitý TabTab a uplynutá platnosť dát (po snímke sa vráti)
            var emptyTab = new TableTabTab { Key = "Rezerva", Text = "" };
            var endValidData = gvdDir.GVD.EndValidData;
            Program.Context.Document.TabTabs.Add(emptyTab);
            gvdDir.GVD.EndValidData = new DateOnly(2026, 6, 30);
            // panel Problemy v hlavnom okne (analyza po zmene grafikonu), vybrany prvy problem
            Shot("analyza-grafikonu/analyza-grafikonu", main, form =>
            {
                ((ExDockManager)Field(form, "_dock")).ShowPanel((ExDockPanel)Field(form, "_analysisPanel"));
                var view = (AnalysisView)Field(form, "_analysisView");
                // grafikon zmeneny bez kroku historie - analyza hned (beziaca od otvorenia ho este nevidela)
                view.Changed();
                var analysis = view.AnalyzeAsync();
                Pump.Until(() => analysis.IsCompleted);
                Pump.Events();
                view.Grid.ClearSelection();
                if (view.Grid.Rows.Count > 0)
                    view.Grid.CurrentCell = view.Grid.Rows[0].Cells[1];
                ((DataGridView)Field(form, "dgvTrains")).ClearSelection();
            }, dispose: false);
            Program.Context.Document.TabTabs.Remove(emptyTab);
            gvdDir.GVD.EndValidData = endValidData;
            CompareShots(main, gvdDir, express);
            // generátor s obdobím grafikonu a vygenerovaným poľom bitov
            var gvdInfo = gvdDir.GVD;
            const string sampleLimit = "ide v 1-5, nejde 24.XII., 31.XII.";
            Shot("datumove-obmedzenia/generator", () => new FDatObm(gvdInfo.StartValidTimeTable.ToDateTime(), gvdInfo.EndValidTimeTable.ToDateTime()), form =>
            {
                ((TextBox)Field(form, "tbDatObm")).Text = sampleLimit;
                form.GetType().GetMethod("bGenerate_Click", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(form, [form, EventArgs.Empty]);
                var bits = (TextBox)Field(form, "tbBitArray");
                bits.SelectionStart = 0;
                bits.SelectionLength = 0;
            });

            // editor dátumového obmedzenia s kalendárom pre Ex 521 (normálne sa otvára modálne cez SetDateLimit)
            Shot("datumove-obmedzenia/editor", () =>
            {
                var form = (Form)Activator.CreateInstance(typeof(FDateLimitEdit), BindingFlags.NonPublic | BindingFlags.Instance, null,
                    [Program.Context.UsingStyle], null)!;
                var type = form.GetType();
                var flags = BindingFlags.NonPublic | BindingFlags.Instance;
                type.GetField("_title", flags)!.SetValue(form, $"{express.Type} {express.Number} {express.Name}");
                type.GetField("_dateLimit", flags)!.SetValue(form,
                    new DateLimit(gvdInfo.StartValidTimeTable, gvdInfo.EndValidTimeTable, insertMarks: false));
                type.GetField("_textChanging", flags)!.SetValue(form, true);
                ((TextBox)Field(form, "tbDateLimit")).Text = sampleLimit;
                ((TextBox)Field(form, "tbOldDateLimit")).Text = express.DateLimitText;
                type.GetMethod("InitCalendar", flags)!.Invoke(form, [gvdInfo.StartValidTimeTable.ToDateTime(), gvdInfo.EndValidTimeTable.ToDateTime()]);
                type.GetMethod("TextToGrid", flags)!.Invoke(form, null);
                type.GetField("_textChanging", flags)!.SetValue(form, false);
                return form;
            }, form =>
            {
                foreach (var box in Descendants(form).OfType<TextBox>())
                    box.SelectionLength = 0;
                form.ActiveControl = null;
            });
            // editory tabúľ nad ukážkovými tabuľami (DemoTables)
            var station = gvdDir.GVD.ThisStation;
            var catalog = Program.Context.Document.TableCatalogs[0];
            Shot("tabule/poradie-stlpcov", () => new FTableColumnOrder(catalog.Items, catalog.ViewTypeTabs),
                form => SelectCombo(form, "cbViewMode", 1));
            // prvá položka zoznamu je zabudovaná prázdna "Žiadny"
            var druh = Program.Context.Document.TabTabs.First(t => t.Key == "Druh");
            Shot("tabule/editor-tabtab", () => new FTabTab(Program.Context, druh, station), form =>
            {
                Resize(form, 1100, 620);
                LogTabTabProblems(form, druh);
            });

            // editor s chybou v pravidle (neuložená úprava) - ukážka podčiarknutia a zoznamu problémov s opravou
            var smer = Program.Context.Document.TabTabs.First(t => t.Key == "Smer");
            Shot("tabule/editor-tabtab-problemy", () => new FTabTab(Program.Context, smer, station), form =>
            {
                Resize(form, 1100, 620);
                var scintilla = ((ToolsCore.CodeEditor.CodeEditorBox)Field(form, "scText")).Scintilla;
                scintilla.Text = smer.Text + "\r\nTyp(Typ_RR), \"R\" = #SWITCH";
                form.GetType().GetMethod("ValidateDocument", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(form, null);
                Pump.Events();
                var problems = (DataGridView)Field(form, "dgvProblems");
                if (problems.Rows.Count > 0)
                {
                    problems.ClearSelection();
                    problems.Rows[0].Selected = true;
                }
            });

            // náhľad textu na tabuli pre Ex 521 s meškaním na odchode
            Shot("tabule/nahlad-na-tabuli",
                () => new FTabTabPreview(Program.Context, name => Program.Context.Document.TabTabs.FirstOrDefault(t => t.Key == name)?.Text, "Druh",
                    int.Parse(station.ID, CultureInfo.InvariantCulture)),
                form =>
                {
                    var trainBox = (ComboBox)Field(form, "cbTrain");
                    for (var i = 0; i < trainBox.Items.Count; i++)
                        if (trainBox.GetItemText(trainBox.Items[i])?.Contains("521", StringComparison.Ordinal) == true)
                            trainBox.SelectedIndex = i;
                    ((NumericUpDown)Field(form, "nudDelayDep")).Value = 5;
                    ((CheckBox)Field(form, "chkOnlySection")).Checked = false;
                    Resize(form, 1180, 600);
                    Pump.Events();

                    // riadok Smer - spodný panel ukáže postup vyhodnotenia vrátane textu z TTexts
                    var grid = (DataGridView)Field(form, "dgvResult");
                    var row = grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => Equals(r.Cells["cColumn"].Value, "Smer"));
                    if (row != null)
                    {
                        grid.ClearSelection();
                        row.Selected = true;
                        grid.CurrentCell = row.Cells["cColumn"];
                    }
                    grid.FirstDisplayedScrollingColumnIndex = 0;
                });

            // editor s vybraným stavom „Zastavil“ prechádzajúceho vlaku; graf len s prechodmi vybraného stavu
            var diagram = StateDgmFile.Read(gvdDir.Dir.FullPath)!;
            var passing = diagram.Categories[1];
            var arrived = passing.States.First(s => s.Key == "Zastavil");
            Shot("stavovy-diagram/stavovy-diagram", () => new FStateDgm(Program.Context, gvdDir), form =>
            {
                Resize(form, 1360, 820);
                LogStateDgmProblems(form);
                ((ToolStripButton)Field(form, "_tsbAllEdges")).Checked = false;
                var own = (StateDgmDiagram)Field(form, "_d");
                SelectStateDgmNode(form, own.Categories[1], own.Categories[1].States.First(s => s.Key == arrived.Key));
            });

            // dialóg akcie - prechod do stavu Odjede s hlásením a tlačidlom
            var departs = arrived.Events.First(e => e.NextState == "Odjede");
            Shot("stavovy-diagram/akcia", () =>
            {
                var editor = new SdEventEditor(new SdEditorContext(new GvdExprSymbols(Program.Context.Workspace, Program.Context.Document),
                    Program.Context.Document.ReportTypes, Program.Context.Config.Fonts.EditorFont));
                editor.Bind(departs, arrived.Controls.FirstOrDefault(c => c.EventKey == departs.Key),
                    passing.States.Select(s => s.Key), diagram.Designs.Select(d => d.Key), 0);
                return new FStateDgmItem(Properties.Resources.FStateDgm_Akcia_Titul, editor, 520, 380);
            }, form =>
            {
                // bez zvýrazneného textu v rozbaľovacích poliach a v kľúči
                foreach (var box in Descendants(form).OfType<ComboBox>().Where(c => c.DropDownStyle == ComboBoxStyle.DropDown))
                    box.SelectionLength = 0;
                foreach (var box in Descendants(form).OfType<TextBox>())
                    box.SelectionLength = 0;
                form.ActiveControl = form.AcceptButton as Control ?? Descendants(form).OfType<Button>().First();
            });

            // kalendár akcií pre rýchlik s meškaním
            Shot("stavovy-diagram/kalendar-akcii",
                () => new FStateDgmCalendar(Program.Context, () => diagram, int.Parse(station.ID, CultureInfo.InvariantCulture), express),
                form =>
                {
                    ((NumericUpDown)Field(form, "nudDelayArr")).Value = 5;
                    ((NumericUpDown)Field(form, "nudDelayDep")).Value = 5;
                    Resize(form, 1200, 400);
                });
        }
        finally
        {
            // Dispose namiesto Close - Close by sa pri neuloženom grafikone pýtal na uloženie
            main.Dispose();
        }

        return _count;
    }

    /// <summary>
    /// Kroky sprievodcu exportu do INISS2 nad ukážkovou inštaláciou <see cref="DemoIniss2" /> (C:\INISS2 vedľa C:\INISS) s linkami
    /// z <see cref="DemoIniss" />.
    /// </summary>
    private void ExportIniss2Shots(FMain main)
    {
        const BindingFlags any = BindingFlags.NonPublic | BindingFlags.Instance;
        var ctx = Program.Context;
        var root = DemoIniss2.Build(Path.Combine(Path.GetDirectoryName(Path.GetFullPath(options.WorkDir))!, "INISS2"));
        var config = new RunConfiguration { Name = "Dolné Mesto", Program = DemoInstallation.ExeName };
        ctx.RunConfigurations = new RunConfigurationSet(ctx.Workspace.INISSDir, [config], config.Id);
        var form = new FIniss2Export(ctx, Periods(main), DemoIniss.Load);
        object? Call(string name, params object[] args) => form.GetType().GetMethod(name, any)!.Invoke(form, args);

        void Next(string? task = null)
        {
            if (task is not null)
            {
                var running = (Task<bool>)Call(task)!;
                if (!Pump.Until(() => running.IsCompleted) || !running.Result)
                    throw new InvalidOperationException($"Krok {task} sprievodcu exportu zlyhal.");
            }

            Call("ShowPage", (int)form.GetType().GetField("_page", any)!.GetValue(form)! + 1);
            Pump.Events();
        }

        Shot("export-do-iniss2/grafikony", form, dispose: false);
        Next("LeaveGrafikonsAsync");
        Shot("export-do-iniss2/ciel", form, f =>
        {
            var installation = (TextBoxBase)Field(f, "tbInstallation");
            installation.Text = root;
            installation.Select(0, 0);
        }, dispose: false);
        if (!(bool)Call("LeaveTarget")!)
            throw new InvalidOperationException("Cieľ exportu neprešiel kontrolou.");
        Next();
        Shot("export-do-iniss2/hlasenia", form, dispose: false);
        Next();
        // banka písem s rovnakou šírkou ako tabuľa (ELEN16)
        Shot("export-do-iniss2/tabule", form, f =>
        {
            var grid = (DataGridView)Field(f, "dgvFonts");
            foreach (DataGridViewRow row in grid.Rows)
                row.Cells[1].Value = Path.Combine(root, "Server", "Data", "TableFonts", "16_demo.bin");
            grid.ClearSelection();
        }, dispose: false);
        Next("BuildAsync");
        Shot("export-do-iniss2/suhrn", form, f => ((DataGridView)Field(f, "dgvWarnings")).ClearSelection());
    }

    /// <summary>
    /// Snímky okna Nastavenia INISSu a jeho nástrojov s ukážkovou konfiguráciou <see cref="DemoIniss" />.
    /// </summary>
    private void InissSettingsShots()
    {
        const BindingFlags any = BindingFlags.NonPublic | BindingFlags.Instance;
        var ctx = Program.Context;
        var config = new RunConfiguration { Name = "Dolné Mesto", Program = DemoInstallation.ExeName };
        ctx.RunConfigurations = new RunConfigurationSet(ctx.Workspace.INISSDir, [config], config.Id);
        FInissSettings Create() => new(ctx, new InissProcessService(), new ToolsCore.Tools.DialogService(), config, DemoIniss.Load);
        T Field<T>(object o, string name) => (T)o.GetType().GetField(name, any)!.GetValue(o)!;

        void SelectRow(Form form, string key)
        {
            var grid = Field<DataGridView>(form, "dgvValues");
            var row = grid.Rows.Cast<DataGridViewRow>().First(r => Equals(r.Cells[1].Value, key));
            grid.CurrentCell = row.Cells[2];
        }

        // hodnota s upozornením - kópia vo VirtualStore prebíja HKLM
        Shot("nastavenia-iniss/okno", Create, form =>
        {
            Resize(form, 1180, 720);
            ((FInissSettings)form).SelectSection("PathNames");
            Pump.Events();
            SelectRow(form, "LogPath");
            Field<TreeView>(form, "tvSections").SelectedNode?.EnsureVisible();
            form.Refresh();
        });
        // linka k tabuliam - priradené tabule a tabuľa, ktorej INISS nič nepošle
        Shot("nastavenia-iniss/linka", Create, form =>
        {
            Resize(form, 1180, 720);
            ((FInissSettings)form).SelectSection("Driver");
            Pump.Events();
            SelectRow(form, "TablePort");
            form.Refresh();
        });
        // sprievodca novou linkou
        Shot("nastavenia-iniss/nova-linka", () =>
        {
            using var settings = Create();
            var model = Field<InissSettingsModel>(settings, "_model");
            return new FDriverWizard(model.Config, Field<DriverLineMap>(settings, "_lines"), Field<IReadOnlyList<InissTable>>(settings, "_tables"),
                ["COM1", "COM2", "COM3", "COM4"], Properties.Resources.InissSettings_Target_MachineUac, true);
        });
        // porovnanie so súborom .reg inej stanice
        Shot("nastavenia-iniss/porovnanie", () =>
        {
            using var settings = Create();
            var model = Field<InissSettingsModel>(settings, "_model");
            var form = new FCompareSettings(model.Config, true, new ToolsCore.Tools.DialogService());
            form.LoadFile(DemoIniss.WriteOtherRegFile(ctx.Workspace.INISSDir, "INISS - Horné Mesto"), false);
            return form;
        }, form =>
        {
            Resize(form, 980, 560);
            var grid = Field<DataGridView>(form, "dgvDiff");
            foreach (DataGridViewRow row in grid.Rows)
                if (row.Index < 2) row.Cells[0].Value = true;
        });
        // vyčistenie - pozostatok, starý názov, zlý typ, kópia vo VirtualStore
        Shot("nastavenia-iniss/vycistenie", () =>
        {
            using var settings = Create();
            var model = Field<InissSettingsModel>(settings, "_model");
            return new FCleanupSettings(RunConfigurations.AppName(config), ToolsCore.Iniss.Registry.RegTools.FindCleanup(model.Config),
                @"C:\Users\Dispečer\AppData\Local\GVDEditor\zalohy-registra");
        }, form => Resize(form, 980, 420));
        // presmerovanie liniek na StationSimulator - simulátor beží (stav sa nastaví ručne, harness ho nespúšťa)
        Shot("nastavenia-iniss/presmerovanie", () =>
        {
            using var settings = Create();
            return new FSimulatorRedirect(Field<DriverLineMap>(settings, "_lines"), [], new StationSimulatorSettings(), Path.ChangeExtension(DemoInstallation.ExeName, ".INI"));
        }, form =>
        {
            Resize(form, 900, 420);
            // zistovanie stavu pri otvoreni (simulator nebezi) musi dobehnut, inak by prepisalo stav nastaveny nizsie
            var probe = Field<Button>(form, "bProbe");
            for (var end = Environment.TickCount64 + 5000; !probe.Enabled && Environment.TickCount64 < end;)
                Pump.Events();
            form.GetType().GetField("_supported", any)!.SetValue(form, (IReadOnlyList<int>)[1, 4, 5, 130]);
            form.GetType().GetMethod("UpdateRows", any)!.Invoke(form, null);
            var status = Field<Label>(form, "lStatus");
            status.ResetForeColor();
            status.Text = string.Format(CultureInfo.CurrentCulture, Properties.Resources.InissRedirect_StatusRunning, "1, 4, 5, 130");
            foreach (var box in Descendants(form).OfType<TextBox>())
                box.SelectionLength = 0;
            var grid = Field<DataGridView>(form, "dgvLines");
            grid.CurrentCell = null;
            grid.ClearSelection();
            form.ActiveControl = Field<Button>(form, "bApply");
        });
    }

    private void Shot(string name, Func<Form> create, Action<Form>? setup = null, bool tabs = false) =>
        Shot(name, create(), setup, tabs: tabs);

    private void Shot(string name, Form form, Action<Form>? setup = null, bool dispose = true, bool tabs = false)
    {
        log.Add($"krok: {name} ({theme})");
        try
        {
            if (!form.Visible)
            {
                form.StartPosition = FormStartPosition.Manual;
                form.Location = new Point(60, 60);
                form.ShowInTaskbar = false;
                form.Show();
            }

            Pump.Events();
            setup?.Invoke(form);
            Pump.Events();

            // okná nastavení majú stránky v strome (ExOptionsView), ostatné záložky
            if (tabs && Descendants(form).OfType<ExOptionsView>().FirstOrDefault() is { } optionsView)
            {
                foreach (var panel in optionsView.Panels.OfType<ExOptionsPanel>())
                {
                    // skupina (Stanica, Tabule) obsahuje len odkazy na svoje stránky
                    if (panel.GenerateLinksToChildren)
                        continue;

                    optionsView.SelectedPanel = panel;
                    Pump.Events();
                    form.Refresh();
                    Pump.Events();
                    Save($"{name}/{Slug(panel.NodeText)}", form);
                    WriteBounds($"{name}/{Slug(panel.NodeText)}", form, panel);
                }

                return;
            }

            var tabControl = tabs ? MainTabControl(form) : null;
            if (tabControl is null)
            {
                Save(name, form);
                WriteBounds(name, form, form);
                return;
            }

            foreach (TabPage page in tabControl.TabPages)
            {
                tabControl.SelectedTab = page;
                Pump.Events();
                // prepnutie záložky občas nestihne prekresliť hlavičky - vynútiť pred zachytením
                form.Refresh();
                Pump.Events();
                Save($"{name}/{Slug(page.Text)}", form);
                WriteBounds($"{name}/{Slug(page.Text)}", form, form);
            }
        }
        catch (Exception e)
        {
            log.Add($"{name} ({theme}): {e.GetType().Name}: {e.Message}");
        }
        finally
        {
            if (dispose)
                form.Dispose();
        }
    }

    private void Save(string name, Form form)
    {
        if (options.Only is not null && !name.Contains(options.Only, StringComparison.OrdinalIgnoreCase))
            return;

        var file = Path.Combine(options.OutDir, $"{name}-{theme}.png".Replace('/', Path.DirectorySeparatorChar));
        WindowCapture.Save(form, file);
        _count++;
    }

    /// <summary>
    /// Pre značky v článkoch: polohy prvkov stránky v percentách snímky (ľavý okraj, stred, horný okraj). Zapíše sa,
    /// len ak premenná prostredia <c>DOCSHOTS_BOUNDS</c> určuje súbor.
    /// </summary>
    private void WriteBounds(string shot, Form form, Control panel)
    {
        if (Environment.GetEnvironmentVariable("DOCSHOTS_BOUNDS") is not { Length: > 0 } file || theme != "light")
            return;
        if (options.Only is not null && !shot.Contains(options.Only, StringComparison.OrdinalIgnoreCase))
            return;

        var frame = WindowCapture.FrameBounds(form);
        var lines = new List<string>();
        foreach (var control in Descendants(panel).Where(c => c.Visible && c.Name.Length > 0 && c.Width > 0))
        {
            if (control is not (ButtonBase or DataGridView or TextBoxBase or ComboBox or UpDownBase or TreeView or ListBox or Label
                or CatalogRuler or LedPreview or Panel))
                continue;

            var r = control.RectangleToScreen(control.ClientRectangle);
            if (!control.IsHandleCreated || r.Bottom < frame.Top || r.Top > frame.Bottom)
                continue;

            string P(int v, int from, int size) => (100.0 * (v - from) / size).ToString("0.0", CultureInfo.InvariantCulture);
            lines.Add($"{shot} {control.Name} {control.GetType().Name} left={P(r.Left, frame.Left, frame.Width)} " +
                      $"cx={P(r.Left + r.Width / 2, frame.Left, frame.Width)} top={P(r.Top, frame.Top, frame.Height)} " +
                      $"cy={P(r.Top + r.Height / 2, frame.Top, frame.Height)} \"{FirstLine(control)}\"");
        }

        File.AppendAllLines(file, lines);
    }

    private static string FirstLine(Control control) =>
        control is Label or ButtonBase ? control.Text.Split(Environment.NewLine[^1])[0].TrimEnd() : "";

    /// <summary>
    /// Okná, ktoré sa otvárajú maximalizované, by mali na snímke šírku celej obrazovky.
    /// </summary>
    private static void Resize(Form form, int width, int height)
    {
        form.WindowState = FormWindowState.Normal;
        form.Location = new Point(40, 40);
        form.Size = new Size(width, height);
    }

    /// <summary>
    /// Problémy, ktoré editor stavového diagramu hlási v ukážkovom grafikone (majú byť na snímke nula).
    /// </summary>
    private void LogStateDgmProblems(Form form)
    {
        if (theme != "light" || form.GetType().GetField("_problems", BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(form)
                is not System.Collections.IList problems)
            return;

        foreach (var problem in problems)
            log.Add("  stavový diagram: " + problem.GetType().GetProperty("Diagnostic")?.GetValue(problem));
    }

    /// <summary>
    /// Prejde všetky sekcie v editore TabTab a zapíše problémy, ktoré v nich editor hlási; potom vráti výber.
    /// </summary>
    private void LogTabTabProblems(Form form, TableTabTab selected)
    {
        if (theme != "light")
            return;

        var list = (ListBox)form.GetType().GetField("lbTabTabs", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(form)!;
        var problems = (System.Collections.IList)form.GetType().GetField("_problemRows", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(form)!;
        var validate = form.GetType().GetMethod("ValidateDocument", BindingFlags.NonPublic | BindingFlags.Instance)!;
        var keep = list.SelectedIndex;

        for (var i = 0; i < list.Items.Count; i++)
        {
            list.SelectedIndex = i;
            validate.Invoke(form, null);
            Pump.Events();
            foreach (var problem in problems)
                log.Add($"  TabTab {list.GetItemText(list.Items[i])}: {problem.GetType().GetProperty("Diagnostic")?.GetValue(problem)}");
        }

        list.SelectedIndex = keep;
        validate.Invoke(form, null);
        log.Add($"  TabTab: skontrolovaných {list.Items.Count} sekcií, vybraná {selected.Key}");
    }

    /// <summary>
    /// V navigátore editora stavového diagramu zbalí vzhľady, časové body a ostatné kategórie a vyberie stav.
    /// </summary>
    private static void SelectStateDgmNode(Form form, StateDgmCategory category, StateDgmState state)
    {
        var tree = (TreeView)Field(form, "tvNav");
        foreach (TreeNode root in tree.Nodes)
        {
            if (root.Nodes.Count == 0) continue;
            var hasCategory = root.Nodes.Cast<TreeNode>().Any(n => n.Tag == category);
            if (!hasCategory)
            {
                root.Collapse();
                continue;
            }

            foreach (TreeNode cat in root.Nodes)
                if (cat.Tag == category)
                    cat.Expand();
                else
                    cat.Collapse();
        }

        var node = Descend(tree.Nodes).First(n => n.Tag == state);
        tree.SelectedNode = node;
        tree.Nodes[0].EnsureVisible();
        node.EnsureVisible();

        static IEnumerable<TreeNode> Descend(TreeNodeCollection nodes)
        {
            foreach (TreeNode n in nodes)
            {
                yield return n;
                foreach (var c in Descend(n.Nodes))
                    yield return c;
            }
        }
    }

    private static void SelectListItem(Form form, string name, int index) =>
        ((ListBox)form.Controls.Find(name, true).Single()).SelectedIndex = index;

    /// <summary>
    /// Obdobia vybranej stanice v hlavnom okne (zoznam obdobi na paneli nastrojov).
    /// </summary>
    /// <summary>
    /// Ukážková kontrola importu z ELIS: stanice s návrhmi z rôznych zdrojov a poznámky vlakov.
    /// </summary>
    private static ElisReview ElisReviewSample(IList<Train> trains)
    {
        static ElisStationChoice Choice(string id, int count, ElisShortSource source, bool isShort, int type = 0, ShortReportVote vote = default) =>
            new() { Station = Program.Context.Stations.FromID(id), Trains = count, Source = source, Short = isShort, ElisType = type, Vote = vote };

        var same = new Dictionary<Train, Train>(ReferenceEqualityComparer.Instance);
        foreach (var train in trains.Take(12))
            same[new Train()] = train;

        return new ElisReview
        {
            Same = same,
            Stations =
            [
                Choice("9900120", 14, ElisShortSource.Grafikon, true, vote: new ShortReportVote(12, 10)),
                Choice("9900110", 14, ElisShortSource.Grafikon, false, vote: new ShortReportVote(12, 1)),
                Choice("9900130", 9, ElisShortSource.Saved, true),
                Choice("9900115", 8, ElisShortSource.None, false),
                Choice("9900140", 6, ElisShortSource.ElisType, true, Iniss.Elis.Data.ElisStop.TypeJunction | Iniss.Elis.Data.ElisStop.TypeRegionalSeat),
                Choice("9900020", 5, ElisShortSource.None, false, Iniss.Elis.Data.ElisStop.TypeDistrictSeat)
            ],
            Radenia = RadenieSample(trains),
            Remarks =
            [
                new ElisRemarkChoice { Text = "vo vlaku je radený bezbariérový vozeň so zníženou podlahou a nástupnou rampou", Trains = 11,
                    Action = new ElisRemarkAction(ElisTrainFlag.LowFloor, "", 0) },
                new ElisRemarkChoice { Text = "samoobslužný výpravný systém", Trains = 9 },
                new ElisRemarkChoice { Text = "náhradná autobusová doprava", Trains = 3, Saved = true, Action = new ElisRemarkAction(ElisTrainFlag.None, "1001", 1) },
                new ElisRemarkChoice { Text = "povinne miestenkový vlak", Trains = 2, Action = new ElisRemarkAction(ElisTrainFlag.Reservation, "", 0) },
                new ElisRemarkChoice { Text = "dámske kupé (kupé pre samostatne cestujúce ženy)", Trains = 2 }
            ]
        };
    }

    /// <summary>
    /// Ukážkové návrhy radenia z plánu radenia: radenie s variantom bez vozňa, ktorý nejde každý deň, a radenie
    /// s chýbajúcou nahrávkou čísla vozňa.
    /// </summary>
    private static List<RadenieProposal> RadenieSample(IList<Train> trains)
    {
        var from = new DateOnly(2026, 9, 1);
        var to = new DateOnly(2026, 12, 12);

        RadenieProposal Proposal(Train train, string text, string days, bool take, params PlanRadeniaIssue[] issues)
        {
            var proposal = new RadenieProposal
            {
                TrainNumber = train.Number,
                Plan = new Iniss.PlanRadenia.Data.PlanTrain { Type = train.Type.Key, Number = train.Number },
                Radenie = new Radenie { CisloVlaku = train.Number, Text = text, DatObm = days, Validity = new ValidityPeriod(from, to), DestStation = null! },
                Take = take
            };
            proposal.Issues.AddRange(issues);
            return proposal;
        }

        var r1 = trains[0];
        var r2 = trains[1];
        return
        [
            Proposal(r1, "za rušňom sú radené vozne druhej triedy číslo 369 až 367 a ležadlový vozeň číslo 363.", "ide do 15.IX.", true),
            Proposal(r1, "za rušňom sú radené vozne druhej triedy číslo 369 až 367.", "ide od 16.IX.", true,
                new PlanRadeniaIssue(PlanRadeniaIssueKind.UncertainNote, "• č. 363 - ide do 15.IX.")),
            Proposal(r2, "za rušňom sú radené vozeň prvej triedy číslo 1, vozne druhej triedy číslo 2 až 4 do stanice Veľká Ves a reštauračný vozeň číslo 5.", "", true,
                new PlanRadeniaIssue(PlanRadeniaIssueKind.CarFixed, "8 5")),
            Proposal(r2, "za rušňom je radený vozeň druhej triedy číslo", "ide v 6,7", false, new PlanRadeniaIssue(PlanRadeniaIssueKind.MissingSound, "CISLO3/381"))
        ];
    }

    /// <summary>
    /// Porovnanie grafikonov (okno vyberu a panel s vysledkom: neskorsi odchod rychlika a novy vlak oproti ulozenemu
    /// stavu, po snimke sa vrati) a okno tlace zoznamu vlakov.
    /// </summary>
    private void CompareShots(FMain main, GVDDirectory gvdDir, Train express)
    {
        Shot("porovnanie-grafikonov/zdroj", () => new FCompareSource([.. Periods(main).Where(dir => dir != gvdDir)], null));

        var trains = Program.Context.Document.Trains;
        var departure = express.Departure;
        express.Departure = departure?.AddMinutes(5);
        var extra = new Train
        {
            Number = "523", Type = express.Type, Variant = -1, Name = express.Name, Routing = Routing.Vychadzajuci, Departure = new TimeOnly(16, 12),
            Track = express.Track, Operator = express.Operator, DateLimitText = "", ZaciatokPlatnosti = express.ZaciatokPlatnosti,
            KoniecPlatnosti = express.KoniecPlatnosti
        };
        trains.Add(extra);
        var view = (CompareView)Field(main, "_compareView");
        var panel = (ExDockPanel)Field(main, "_comparePanel");
        var dock = (ExDockManager)Field(main, "_dock");
        Shot("porovnanie-grafikonov/porovnanie", main, form =>
        {
            var prepare = form.GetType().GetMethod("PrepareCompare", BindingFlags.NonPublic | BindingFlags.Instance)!;
            dock.ShowPanel(panel);
            _ = view.CompareAsync(() => (Func<CompareResult>?)prepare.Invoke(form, [new CompareSource(null, null, true)]));
            Pump.Until(() => view.Comparison.IsCompleted);
            Pump.Events();
            if (view.Grid.Rows.Count > 0)
                view.Grid.CurrentCell = view.Grid.Rows[0].Cells[2];
            ((DataGridView)Field(form, "dgvTrains")).ClearSelection();
        }, dispose: false);
        trains.Remove(extra);
        express.Departure = departure;
        view.Clear();
        dock.HidePanel(panel);

        var gvd = gvdDir.GVD;
        Shot("export-a-tlac-vlakov/tlac", () => new FPrintSheet(new SheetPrintRequest
        {
            Id = TrainListPrint.Id,
            Title = string.Format(CultureInfo.CurrentCulture, Properties.Resources.TrainList_Title, gvd.ThisStation.Name),
            Subtitle = string.Format(CultureInfo.CurrentCulture, Properties.Resources.TrainList_Subtitle,
                gvd.StartValidTimeTable.ToString("d", CultureInfo.CurrentCulture), gvd.EndValidTimeTable.ToString("d", CultureInfo.CurrentCulture)),
            Columns = TrainListPrint.Columns,
            HiddenByDefault = TrainListPrint.HiddenByDefault,
            Layouts = TrainListPrint.Layouts,
            Day = new SheetPrintDay(Properties.Resources.TrainList_Day, gvd.StartValidTimeTable.AddDays(10)),
            Build = (layout, day) => TrainListPrint.Build([.. trains], Program.Context.Workspace.TrainNames ?? [], layout, day)
        }, () => Program.Context.Config, () => { }), form =>
        {
            Resize(form, 1180, 760);
            // zoznam stlpcov sa kresli postupne - pockat, kym sa dokresli
            var start = Environment.TickCount64;
            Pump.Until(() => Environment.TickCount64 - start > 800);
            ((Control)Field(form, "clbColumns")).Refresh();
            Pump.Events();
        });
    }

    private static List<GVDDirectory> Periods(FMain main) => ((IEnumerable<GVDDirectory>)Field(main, "_periods")).ToList();

    private static object Field(Form form, string name) =>
        form.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(form)!;

    private static void SelectCombo(Form form, string name, int index) =>
        ((ComboBox)form.Controls.Find(name, true).Single()).SelectedIndex = index;

    private static void SelectTrain(Form main, int index)
    {
        var grid = Descendants(main).OfType<DataGridView>().First();
        grid.ClearSelection();
        grid.Rows[index].Selected = true;
        grid.CurrentCell = grid.Rows[index].Cells.Cast<DataGridViewCell>().First(c => c.Visible);

        // klik na riadok ukáže vybraný vlak a počet jeho variantov v stavovom riadku
        main.GetType().GetMethod("dgvTrains_CellClick", BindingFlags.NonPublic | BindingFlags.Instance)?
            .Invoke(main, [grid, new DataGridViewCellEventArgs(grid.CurrentCell.ColumnIndex, index)]);
    }

    /// <summary>
    /// Hlavný TabControl okna - najväčší, ktorý nie je vnorený v inom TabControle.
    /// </summary>
    private static TabControl? MainTabControl(Form form) =>
        Descendants(form).OfType<TabControl>()
            .Where(t => !Ancestors(t).OfType<TabControl>().Any())
            .MaxBy(t => t.Width * t.Height);

    private static IEnumerable<Control> Descendants(Control control)
    {
        foreach (Control child in control.Controls)
        {
            yield return child;
            foreach (var nested in Descendants(child))
                yield return nested;
        }
    }

    private static IEnumerable<Control> Ancestors(Control control)
    {
        for (var parent = control.Parent; parent is not null; parent = parent.Parent)
            yield return parent;
    }

    /// <summary>
    /// „Fyzické tabule“ → „fyzicke-tabule“.
    /// </summary>
    private static string Slug(string text)
    {
        var sb = new StringBuilder();
        foreach (var c in text.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
                continue;
            sb.Append(char.IsLetterOrDigit(c) ? char.ToLowerInvariant(c) : '-');
        }

        return string.Join('-', sb.ToString().Split('-', StringSplitOptions.RemoveEmptyEntries));
    }
}
