using ExControls;
using System.ComponentModel;
using System.Windows.Forms;
using GVDEditor.Domain.Entities;
using ToolsCore.Icons;

namespace GVDEditor.UI.Main
{
    partial class FMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new Container();
            ComponentResourceManager resources = new ComponentResourceManager(typeof(FMain));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            ExComboBoxStyle exComboBoxStyle1 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle2 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle3 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle4 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle5 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle6 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle7 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle8 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle9 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle10 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle11 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle12 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle13 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle14 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle15 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle16 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle17 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle18 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle19 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle20 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle21 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle22 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle23 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle24 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle25 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle26 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle27 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle28 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle29 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle30 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle31 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle32 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle33 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle34 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle35 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle36 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle37 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle38 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle39 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle40 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle41 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle42 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle43 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle44 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle45 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle46 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle47 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle48 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle49 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle50 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle51 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle52 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle53 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle54 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle55 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle56 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle57 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle58 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle59 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle60 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle61 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle62 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle63 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle64 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle65 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle66 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle67 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle68 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle69 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle70 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle71 = new ExComboBoxStyle();
            ExComboBoxStyle exComboBoxStyle72 = new ExComboBoxStyle();
            titleBar = new ExTitleBar();
            mainMenu = new MenuStrip();
            tsmiSubor = new ToolStripMenuItem();
            tsmiNew = new IconToolStripMenuItem();
            toolStripSeparator6 = new ToolStripSeparator();
            tsmiOpen = new IconToolStripMenuItem();
            tsmiRecent = new IconToolStripMenuItem();
            toolStripSeparator4 = new ToolStripSeparator();
            tsmiImport = new IconToolStripMenuItem();
            tsmiImportData = new ToolStripMenuItem();
            tsmiImportGVD = new ToolStripMenuItem();
            tsmiExport = new IconToolStripMenuItem();
            tsmiExportIniss2 = new ToolStripMenuItem();
            tsmiExportTrains = new IconToolStripMenuItem();
            tsmiPrintTrains = new IconToolStripMenuItem();
            tsmiImportELIS = new ToolStripMenuItem();
            toolStripSeparator3 = new ToolStripSeparator();
            tsmiSave = new IconToolStripMenuItem();
            toolStripSeparator18 = new ToolStripSeparator();
            tsmiAnalyze = new IconToolStripMenuItem();
            tsmiCompare = new IconToolStripMenuItem();
            tsmiUpravit = new ToolStripMenuItem();
            tsmiView = new ToolStripMenuItem();
            tsmiViewAnalysis = new IconToolStripMenuItem();
            tsmiViewCompare = new IconToolStripMenuItem();
            tssView1 = new ToolStripSeparator();
            tsmiResetLayout = new ToolStripMenuItem();
            tsmiUndo = new IconToolStripMenuItem();
            tsmiRedo = new IconToolStripMenuItem();
            toolStripSeparator20 = new ToolStripSeparator();
            tsmimAddTrain = new IconToolStripMenuItem();
            tsmimEditTrain = new IconToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            tsmiDeleteTrain = new IconToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            tsmiDuplikovat = new IconToolStripMenuItem();
            tsmiStanica = new ToolStripMenuItem();
            tsmiVlastnostiStanice = new IconToolStripMenuItem();
            tsmiGrafikon = new ToolStripMenuItem();
            tsmiJazykyHlaseni = new ToolStripMenuItem();
            tsmiStanice = new ToolStripMenuItem();
            tsmiDopravcovia = new ToolStripMenuItem();
            toolStripSeparator16 = new ToolStripSeparator();
            tsmiPlatforms = new ToolStripMenuItem();
            tsmiKolaje = new ToolStripMenuItem();
            toolStripSeparator15 = new ToolStripSeparator();
            tsmiTPhysical = new ToolStripMenuItem();
            tsmiTLogical = new ToolStripMenuItem();
            tsmiTCatalog = new ToolStripMenuItem();
            tsmiTabTab = new ToolStripMenuItem();
            tsmiTTexts = new ToolStripMenuItem();
            tsmiTFonts = new ToolStripMenuItem();
            toolStripSeparator17 = new ToolStripSeparator();
            tsmiTabTabEditor = new IconToolStripMenuItem();
            tsmiGlobalSettings = new IconToolStripMenuItem();
            tsmiGrafikony = new ToolStripMenuItem();
            tsmiLanguages = new ToolStripMenuItem();
            tsmiMeskania = new ToolStripMenuItem();
            tsmiTypyVlakov = new ToolStripMenuItem();
            tsmiAudio = new ToolStripMenuItem();
            toolStripSeparator5 = new ToolStripSeparator();
            tsmiAppSettings = new IconToolStripMenuItem();
            tsmiTools = new ToolStripMenuItem();
            tsmiDatObm = new IconToolStripMenuItem();
            tsmiStateDgm = new IconToolStripMenuItem();
            tsmiRun = new ToolStripMenuItem();
            tsmimStartupSettings = new IconToolStripMenuItem();
            tsmimInissSettings = new ToolStripMenuItem();
            toolStripSeparator9 = new ToolStripSeparator();
            tsmimStartINISS = new IconToolStripMenuItem();
            tsmimShutdownINISS = new IconToolStripMenuItem();
            tsmimKillINISS = new IconToolStripMenuItem();
            tsmimRestartINISS = new IconToolStripMenuItem();
            toolStripSeparator14 = new ToolStripSeparator();
            tsmiNastavenia = new ToolStripMenuItem();
            tsmiInformation = new IconToolStripMenuItem();
            tsmiChangelog = new ToolStripMenuItem();
            tsmiCheckUpdates = new ToolStripMenuItem();
            tsmiShowLogs = new ToolStripMenuItem();
            tsmiReportBug = new ToolStripMenuItem();
            tsmiSuggestFeature = new ToolStripMenuItem();
            toolMenu = new ToolStrip();
            tsbSave = new IconToolStripButton();
            tsbOpen = new IconToolStripButton();
            tsbImport = new IconToolStripSplitButton();
            tsmimImportData = new ToolStripMenuItem();
            tsmimImportGVD = new ToolStripMenuItem();
            tsmimImportELIS = new ToolStripMenuItem();
            tssbRecentDirs = new IconToolStripSplitButton();
            tssbUndo = new IconToolStripSplitButton();
            tssbRedo = new IconToolStripSplitButton();
            toolStripSeparator21 = new ToolStripSeparator();
            tsbAddGVD = new IconToolStripButton();
            toolStripSeparator12 = new ToolStripSeparator();
            tsbAddTrain = new IconToolStripButton();
            tsbEditTrain = new IconToolStripButton();
            tsbDeleteTrain = new IconToolStripButton();
            tsbCopyTrain = new IconToolStripButton();
            toolStripSeparator10 = new ToolStripSeparator();
            tsbStanica = new IconToolStripButton();
            tsbGlobalSettings = new IconToolStripButton();
            toolStripSeparator11 = new ToolStripSeparator();
            tsbAppSettings = new IconToolStripButton();
            tsbInformation = new IconToolStripButton();
            toolStripSeparator13 = new ToolStripSeparator();
            toolStripLabel1 = new ToolStripLabel();
            tscbStanica = new ExToolStripComboBox();
            toolStripLabel2 = new ToolStripLabel();
            tscbObdobie = new ExToolStripComboBox();
            toolStripSeparator7 = new ToolStripSeparator();
            tssbStartINISS = new IconToolStripSplitButton();
            tsmiStartupSettings = new IconToolStripMenuItem();
            toolStripSeparator8 = new ToolStripSeparator();
            tsbKillINISS = new IconToolStripButton();
            tsbShutdownINISS = new IconToolStripButton();
            tsbRestartINISS = new IconToolStripButton();
            toolStripSeparator19 = new ToolStripSeparator();
            tsbDatObm = new IconToolStripButton();
            dgvTrains = new DataGridView();
            cisloDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            nameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            typDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            LinkaPrichod = new DataGridViewTextBoxColumn();
            smerovanieDataGridViewTextBoxColumn = new DataGridViewImageColumn();
            prichodDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            odchodDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            dgvcVychodziaStanica = new DataGridViewTextBoxColumn();
            dgvcKonecnaStanica = new DataGridViewTextBoxColumn();
            DatumoveObmedzenieText = new DataGridViewTextBoxColumn();
            Kolaj = new DataGridViewExComboBoxColumn();
            trackBindingSource = new BindingSource(components);
            Dopravca = new DataGridViewExComboBoxColumn();
            operatorBindingSource = new BindingSource(components);
            LinkaOdchod = new DataGridViewTextBoxColumn();
            Ostatne = new DataGridViewButtonColumn();
            vlakBindingSource = new BindingSource(components);
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn11 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn12 = new DataGridViewTextBoxColumn();
            dOpenELIS = new OpenFileDialog();
            statusStrip = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            tsslTrainCountWithVariants = new ToolStripStatusLabel();
            tsslTrainCount = new ToolStripStatusLabel();
            tsslSelTrainName = new ToolStripStatusLabel();
            tsslSelTrainVariants = new ToolStripStatusLabel();
            dataGridViewTextBoxColumn13 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn14 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn15 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn16 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn17 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn18 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn19 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn20 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn21 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn22 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn23 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn24 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn25 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn26 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn27 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn28 = new DataGridViewTextBoxColumn();
            panelMain = new Panel();
            dataGridViewExComboBoxColumn1 = new DataGridViewExComboBoxColumn();
            dataGridViewExComboBoxColumn2 = new DataGridViewExComboBoxColumn();
            dataGridViewExComboBoxColumn3 = new DataGridViewExComboBoxColumn();
            dataGridViewExComboBoxColumn4 = new DataGridViewExComboBoxColumn();
            dataGridViewExComboBoxColumn5 = new DataGridViewExComboBoxColumn();
            dataGridViewExComboBoxColumn6 = new DataGridViewExComboBoxColumn();
            dataGridViewExComboBoxColumn7 = new DataGridViewExComboBoxColumn();
            dataGridViewExComboBoxColumn8 = new DataGridViewExComboBoxColumn();
            dataGridViewComboBoxColumn1 = new DataGridViewComboBoxColumn();
            dataGridViewComboBoxColumn2 = new DataGridViewComboBoxColumn();
            dataGridViewComboBoxColumn3 = new DataGridViewComboBoxColumn();
            dataGridViewComboBoxColumn4 = new DataGridViewComboBoxColumn();
            dataGridViewComboBoxColumn5 = new DataGridViewComboBoxColumn();
            dataGridViewComboBoxColumn6 = new DataGridViewComboBoxColumn();
            dataGridViewComboBoxColumn7 = new DataGridViewComboBoxColumn();
            dataGridViewComboBoxColumn8 = new DataGridViewComboBoxColumn();
            dataGridViewComboBoxColumn9 = new DataGridViewComboBoxColumn();
            dataGridViewComboBoxColumn10 = new DataGridViewComboBoxColumn();
            dataGridViewExComboBoxColumn9 = new DataGridViewExComboBoxColumn();
            dataGridViewExComboBoxColumn10 = new DataGridViewExComboBoxColumn();
            dataGridViewExComboBoxColumn11 = new DataGridViewExComboBoxColumn();
            dataGridViewExComboBoxColumn12 = new DataGridViewExComboBoxColumn();
            dataGridViewExComboBoxColumn13 = new DataGridViewExComboBoxColumn();
            dataGridViewExComboBoxColumn14 = new DataGridViewExComboBoxColumn();
            dataGridViewExComboBoxColumn15 = new DataGridViewExComboBoxColumn();
            dataGridViewExComboBoxColumn16 = new DataGridViewExComboBoxColumn();
            titleBar.SuspendLayout();
            mainMenu.SuspendLayout();
            toolMenu.SuspendLayout();
            ((ISupportInitialize)dgvTrains).BeginInit();
            ((ISupportInitialize)trackBindingSource).BeginInit();
            ((ISupportInitialize)operatorBindingSource).BeginInit();
            ((ISupportInitialize)vlakBindingSource).BeginInit();
            statusStrip.SuspendLayout();
            panelMain.SuspendLayout();
            SuspendLayout();
            // 
            // titleBar
            // 
            titleBar.Controls.Add(mainMenu);
            resources.ApplyResources(titleBar, "titleBar");
            titleBar.Name = "titleBar";
            // 
            // mainMenu
            // 
            mainMenu.BackColor = SystemColors.Control;
            mainMenu.ImageScalingSize = new Size(20, 20);
            mainMenu.Items.AddRange(new ToolStripItem[] { tsmiSubor, tsmiUpravit, tsmiView, tsmiStanica, tsmiTools, tsmiRun, tsmiNastavenia });
            mainMenu.LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow;
            resources.ApplyResources(mainMenu, "mainMenu");
            mainMenu.Name = "mainMenu";
            mainMenu.RenderMode = ToolStripRenderMode.Professional;
            // 
            // tsmiSubor
            // 
            tsmiSubor.DropDownItems.AddRange(new ToolStripItem[] { tsmiNew, toolStripSeparator6, tsmiOpen, tsmiRecent, toolStripSeparator4, tsmiImport, tsmiExport, toolStripSeparator3, tsmiSave, tsmiPrintTrains, toolStripSeparator18, tsmiAnalyze, tsmiCompare });
            tsmiSubor.Name = "tsmiSubor";
            resources.ApplyResources(tsmiSubor, "tsmiSubor");
            // 
            // tsmiNew
            // 
            resources.ApplyResources(tsmiNew, "tsmiNew");
            tsmiNew.Name = "tsmiNew";
            tsmiNew.IconName = "table";
            tsmiNew.IconBadge = "add";
            // 
            // toolStripSeparator6
            // 
            toolStripSeparator6.Name = "toolStripSeparator6";
            resources.ApplyResources(toolStripSeparator6, "toolStripSeparator6");
            // 
            // tsmiOpen
            // 
            resources.ApplyResources(tsmiOpen, "tsmiOpen");
            tsmiOpen.Name = "tsmiOpen";
            tsmiOpen.IconName = "folder-open";
            // 
            // tsmiRecent
            // 
            tsmiRecent.Name = "tsmiRecent";
            tsmiRecent.IconName = "history";
            resources.ApplyResources(tsmiRecent, "tsmiRecent");
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            resources.ApplyResources(toolStripSeparator4, "toolStripSeparator4");
            // 
            // tsmiImport
            // 
            tsmiImport.DropDownItems.AddRange(new ToolStripItem[] { tsmiImportData, tsmiImportGVD, tsmiImportELIS });
            resources.ApplyResources(tsmiImport, "tsmiImport");
            tsmiImport.Name = "tsmiImport";
            tsmiImport.IconName = "import";
            // 
            // tsmiImportData
            // 
            tsmiImportData.Name = "tsmiImportData";
            resources.ApplyResources(tsmiImportData, "tsmiImportData");
            // 
            // tsmiImportGVD
            // 
            tsmiImportGVD.Name = "tsmiImportGVD";
            resources.ApplyResources(tsmiImportGVD, "tsmiImportGVD");
            // 
            // tsmiImportELIS
            // 
            tsmiImportELIS.Name = "tsmiImportELIS";
            resources.ApplyResources(tsmiImportELIS, "tsmiImportELIS");
            // 
            // tsmiExport
            // 
            tsmiExport.DropDownItems.AddRange(new ToolStripItem[] { tsmiExportTrains, tsmiExportIniss2 });
            resources.ApplyResources(tsmiExport, "tsmiExport");
            tsmiExport.Name = "tsmiExport";
            tsmiExport.IconName = "export";
            // 
            // tsmiExportTrains
            // 
            tsmiExportTrains.IconName = "document-table";
            tsmiExportTrains.Name = "tsmiExportTrains";
            resources.ApplyResources(tsmiExportTrains, "tsmiExportTrains");
            // 
            // tsmiExportIniss2
            // 
            tsmiExportIniss2.Name = "tsmiExportIniss2";
            resources.ApplyResources(tsmiExportIniss2, "tsmiExportIniss2");
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            resources.ApplyResources(toolStripSeparator3, "toolStripSeparator3");
            // 
            // tsmiSave
            // 
            resources.ApplyResources(tsmiSave, "tsmiSave");
            tsmiSave.Name = "tsmiSave";
            tsmiSave.IconName = "save";
            // 
            // tsmiPrintTrains
            // 
            tsmiPrintTrains.IconName = "print";
            tsmiPrintTrains.Name = "tsmiPrintTrains";
            resources.ApplyResources(tsmiPrintTrains, "tsmiPrintTrains");
            // 
            // toolStripSeparator18
            // 
            toolStripSeparator18.Name = "toolStripSeparator18";
            resources.ApplyResources(toolStripSeparator18, "toolStripSeparator18");
            // 
            // tsmiAnalyze
            // 
            resources.ApplyResources(tsmiAnalyze, "tsmiAnalyze");
            tsmiAnalyze.Name = "tsmiAnalyze";
            tsmiAnalyze.IconName = "document-search";
            // 
            // tsmiCompare
            // 
            tsmiCompare.IconName = "compare";
            tsmiCompare.Name = "tsmiCompare";
            resources.ApplyResources(tsmiCompare, "tsmiCompare");
            // 
            // tsmiUpravit
            // 
            tsmiUpravit.DropDownItems.AddRange(new ToolStripItem[] { tsmiUndo, tsmiRedo, toolStripSeparator20, tsmimAddTrain, tsmimEditTrain, toolStripSeparator2, tsmiDeleteTrain, toolStripSeparator1, tsmiDuplikovat });
            resources.ApplyResources(tsmiUpravit, "tsmiUpravit");
            tsmiUpravit.Name = "tsmiUpravit";
            // 
            // tsmiView
            // 
            tsmiView.DropDownItems.AddRange(new ToolStripItem[] { tsmiViewAnalysis, tsmiViewCompare, tssView1, tsmiResetLayout });
            tsmiView.Name = "tsmiView";
            resources.ApplyResources(tsmiView, "tsmiView");
            // 
            // tsmiViewAnalysis
            // 
            tsmiViewAnalysis.IconName = "document-search";
            tsmiViewAnalysis.Name = "tsmiViewAnalysis";
            resources.ApplyResources(tsmiViewAnalysis, "tsmiViewAnalysis");
            // 
            // tsmiViewCompare
            // 
            tsmiViewCompare.IconName = "compare";
            tsmiViewCompare.Name = "tsmiViewCompare";
            resources.ApplyResources(tsmiViewCompare, "tsmiViewCompare");
            // 
            // tssView1
            // 
            tssView1.Name = "tssView1";
            resources.ApplyResources(tssView1, "tssView1");
            // 
            // tsmiResetLayout
            // 
            tsmiResetLayout.Name = "tsmiResetLayout";
            resources.ApplyResources(tsmiResetLayout, "tsmiResetLayout");
            // 
            // tsmiUndo
            // 
            resources.ApplyResources(tsmiUndo, "tsmiUndo");
            tsmiUndo.Name = "tsmiUndo";
            tsmiUndo.IconName = "undo";
            // 
            // tsmiRedo
            // 
            resources.ApplyResources(tsmiRedo, "tsmiRedo");
            tsmiRedo.Name = "tsmiRedo";
            tsmiRedo.IconName = "redo";
            // 
            // toolStripSeparator20
            // 
            toolStripSeparator20.Name = "toolStripSeparator20";
            resources.ApplyResources(toolStripSeparator20, "toolStripSeparator20");
            // 
            // tsmimAddTrain
            // 
            resources.ApplyResources(tsmimAddTrain, "tsmimAddTrain");
            tsmimAddTrain.Name = "tsmimAddTrain";
            tsmimAddTrain.IconName = "train";
            tsmimAddTrain.IconBadge = "add";
            // 
            // tsmimEditTrain
            // 
            resources.ApplyResources(tsmimEditTrain, "tsmimEditTrain");
            tsmimEditTrain.Name = "tsmimEditTrain";
            tsmimEditTrain.IconName = "train";
            tsmimEditTrain.IconBadge = "edit";
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            resources.ApplyResources(toolStripSeparator2, "toolStripSeparator2");
            // 
            // tsmiDeleteTrain
            // 
            resources.ApplyResources(tsmiDeleteTrain, "tsmiDeleteTrain");
            tsmiDeleteTrain.Name = "tsmiDeleteTrain";
            tsmiDeleteTrain.IconName = "train";
            tsmiDeleteTrain.IconBadge = "delete";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            resources.ApplyResources(toolStripSeparator1, "toolStripSeparator1");
            // 
            // tsmiDuplikovat
            // 
            resources.ApplyResources(tsmiDuplikovat, "tsmiDuplikovat");
            tsmiDuplikovat.Name = "tsmiDuplikovat";
            tsmiDuplikovat.IconName = "train";
            tsmiDuplikovat.IconBadge = "copy";
            // 
            // tsmiStanica
            // 
            tsmiStanica.DropDownItems.AddRange(new ToolStripItem[] { tsmiVlastnostiStanice, tsmiGlobalSettings, toolStripSeparator5, tsmiAppSettings });
            tsmiStanica.Name = "tsmiStanica";
            resources.ApplyResources(tsmiStanica, "tsmiStanica");
            // 
            // tsmiVlastnostiStanice
            // 
            tsmiVlastnostiStanice.DropDownItems.AddRange(new ToolStripItem[] { tsmiGrafikon, tsmiJazykyHlaseni, tsmiStanice, tsmiDopravcovia, toolStripSeparator16, tsmiPlatforms, tsmiKolaje, toolStripSeparator15, tsmiTPhysical, tsmiTLogical, tsmiTCatalog, tsmiTabTab, tsmiTTexts, tsmiTFonts, toolStripSeparator17, tsmiTabTabEditor });
            resources.ApplyResources(tsmiVlastnostiStanice, "tsmiVlastnostiStanice");
            tsmiVlastnostiStanice.Name = "tsmiVlastnostiStanice";
            tsmiVlastnostiStanice.IconName = "building";
            tsmiVlastnostiStanice.IconBadge = "settings";
            // 
            // tsmiGrafikon
            // 
            resources.ApplyResources(tsmiGrafikon, "tsmiGrafikon");
            tsmiGrafikon.Name = "tsmiGrafikon";
            // 
            // tsmiJazykyHlaseni
            // 
            resources.ApplyResources(tsmiJazykyHlaseni, "tsmiJazykyHlaseni");
            tsmiJazykyHlaseni.Name = "tsmiJazykyHlaseni";
            // 
            // tsmiStanice
            // 
            resources.ApplyResources(tsmiStanice, "tsmiStanice");
            tsmiStanice.Name = "tsmiStanice";
            // 
            // tsmiDopravcovia
            // 
            resources.ApplyResources(tsmiDopravcovia, "tsmiDopravcovia");
            tsmiDopravcovia.Name = "tsmiDopravcovia";
            // 
            // toolStripSeparator16
            // 
            toolStripSeparator16.Name = "toolStripSeparator16";
            resources.ApplyResources(toolStripSeparator16, "toolStripSeparator16");
            // 
            // tsmiPlatforms
            // 
            resources.ApplyResources(tsmiPlatforms, "tsmiPlatforms");
            tsmiPlatforms.Name = "tsmiPlatforms";
            // 
            // tsmiKolaje
            // 
            resources.ApplyResources(tsmiKolaje, "tsmiKolaje");
            tsmiKolaje.Name = "tsmiKolaje";
            // 
            // toolStripSeparator15
            // 
            toolStripSeparator15.Name = "toolStripSeparator15";
            resources.ApplyResources(toolStripSeparator15, "toolStripSeparator15");
            // 
            // tsmiTPhysical
            // 
            resources.ApplyResources(tsmiTPhysical, "tsmiTPhysical");
            tsmiTPhysical.Name = "tsmiTPhysical";
            // 
            // tsmiTLogical
            // 
            resources.ApplyResources(tsmiTLogical, "tsmiTLogical");
            tsmiTLogical.Name = "tsmiTLogical";
            // 
            // tsmiTCatalog
            // 
            resources.ApplyResources(tsmiTCatalog, "tsmiTCatalog");
            tsmiTCatalog.Name = "tsmiTCatalog";
            // 
            // tsmiTabTab
            // 
            resources.ApplyResources(tsmiTabTab, "tsmiTabTab");
            tsmiTabTab.Name = "tsmiTabTab";
            // 
            // tsmiTTexts
            // 
            resources.ApplyResources(tsmiTTexts, "tsmiTTexts");
            tsmiTTexts.Name = "tsmiTTexts";
            // 
            // tsmiTFonts
            // 
            resources.ApplyResources(tsmiTFonts, "tsmiTFonts");
            tsmiTFonts.Name = "tsmiTFonts";
            // 
            // toolStripSeparator17
            // 
            toolStripSeparator17.Name = "toolStripSeparator17";
            resources.ApplyResources(toolStripSeparator17, "toolStripSeparator17");
            // 
            // tsmiTabTabEditor
            // 
            resources.ApplyResources(tsmiTabTabEditor, "tsmiTabTabEditor");
            tsmiTabTabEditor.Name = "tsmiTabTabEditor";
            tsmiTabTabEditor.IconName = "code";
            // 
            // tsmiGlobalSettings
            // 
            tsmiGlobalSettings.DropDownItems.AddRange(new ToolStripItem[] { tsmiGrafikony, tsmiLanguages, tsmiMeskania, tsmiTypyVlakov, tsmiAudio });
            resources.ApplyResources(tsmiGlobalSettings, "tsmiGlobalSettings");
            tsmiGlobalSettings.Name = "tsmiGlobalSettings";
            tsmiGlobalSettings.IconName = "globe";
            tsmiGlobalSettings.IconBadge = "settings";
            // 
            // tsmiGrafikony
            // 
            resources.ApplyResources(tsmiGrafikony, "tsmiGrafikony");
            tsmiGrafikony.Name = "tsmiGrafikony";
            // 
            // tsmiLanguages
            // 
            resources.ApplyResources(tsmiLanguages, "tsmiLanguages");
            tsmiLanguages.Name = "tsmiLanguages";
            // 
            // tsmiMeskania
            // 
            resources.ApplyResources(tsmiMeskania, "tsmiMeskania");
            tsmiMeskania.Name = "tsmiMeskania";
            // 
            // tsmiTypyVlakov
            // 
            resources.ApplyResources(tsmiTypyVlakov, "tsmiTypyVlakov");
            tsmiTypyVlakov.Name = "tsmiTypyVlakov";
            // 
            // tsmiAudio
            // 
            resources.ApplyResources(tsmiAudio, "tsmiAudio");
            tsmiAudio.Name = "tsmiAudio";
            // 
            // toolStripSeparator5
            // 
            toolStripSeparator5.Name = "toolStripSeparator5";
            resources.ApplyResources(toolStripSeparator5, "toolStripSeparator5");
            // 
            // tsmiAppSettings
            // 
            resources.ApplyResources(tsmiAppSettings, "tsmiAppSettings");
            tsmiAppSettings.Name = "tsmiAppSettings";
            tsmiAppSettings.IconName = "settings";
            // 
            // tsmiTools
            // 
            tsmiTools.DropDownItems.AddRange(new ToolStripItem[] { tsmiDatObm, tsmiStateDgm });
            tsmiTools.Name = "tsmiTools";
            resources.ApplyResources(tsmiTools, "tsmiTools");
            // 
            // tsmiDatObm
            // 
            resources.ApplyResources(tsmiDatObm, "tsmiDatObm");
            tsmiDatObm.Name = "tsmiDatObm";
            tsmiDatObm.IconName = "calendar-sparkle";
            // 
            // tsmiStateDgm
            // 
            resources.ApplyResources(tsmiStateDgm, "tsmiStateDgm");
            tsmiStateDgm.Name = "tsmiStateDgm";
            tsmiStateDgm.IconName = "flowchart";
            // 
            // tsmiRun
            // 
            tsmiRun.DropDownItems.AddRange(new ToolStripItem[] { tsmimStartupSettings, tsmimInissSettings, toolStripSeparator9, tsmimStartINISS, tsmimShutdownINISS, tsmimKillINISS, tsmimRestartINISS, toolStripSeparator14 });
            tsmiRun.Name = "tsmiRun";
            resources.ApplyResources(tsmiRun, "tsmiRun");
            // 
            // tsmimStartupSettings
            // 
            resources.ApplyResources(tsmimStartupSettings, "tsmimStartupSettings");
            tsmimStartupSettings.Name = "tsmimStartupSettings";
            tsmimStartupSettings.IconName = "edit";
            // 
            // tsmimInissSettings
            // 
            resources.ApplyResources(tsmimInissSettings, "tsmimInissSettings");
            tsmimInissSettings.Name = "tsmimInissSettings";
            // 
            // toolStripSeparator9
            // 
            toolStripSeparator9.Name = "toolStripSeparator9";
            resources.ApplyResources(toolStripSeparator9, "toolStripSeparator9");
            // 
            // tsmimStartINISS
            // 
            resources.ApplyResources(tsmimStartINISS, "tsmimStartINISS");
            tsmimStartINISS.Name = "tsmimStartINISS";
            tsmimStartINISS.IconName = "run";
            // 
            // tsmimShutdownINISS
            // 
            resources.ApplyResources(tsmimShutdownINISS, "tsmimShutdownINISS");
            tsmimShutdownINISS.Name = "tsmimShutdownINISS";
            tsmimShutdownINISS.IconName = "stop";
            // 
            // tsmimKillINISS
            // 
            resources.ApplyResources(tsmimKillINISS, "tsmimKillINISS");
            tsmimKillINISS.Name = "tsmimKillINISS";
            tsmimKillINISS.IconName = "kill";
            // 
            // tsmimRestartINISS
            // 
            resources.ApplyResources(tsmimRestartINISS, "tsmimRestartINISS");
            tsmimRestartINISS.Name = "tsmimRestartINISS";
            tsmimRestartINISS.IconName = "rerun";
            // 
            // toolStripSeparator14
            // 
            toolStripSeparator14.Name = "toolStripSeparator14";
            resources.ApplyResources(toolStripSeparator14, "toolStripSeparator14");
            // 
            // tsmiNastavenia
            // 
            tsmiNastavenia.DropDownItems.AddRange(new ToolStripItem[] { tsmiInformation, tsmiChangelog, tsmiCheckUpdates, tsmiShowLogs, tsmiReportBug, tsmiSuggestFeature });
            tsmiNastavenia.Name = "tsmiNastavenia";
            resources.ApplyResources(tsmiNastavenia, "tsmiNastavenia");
            // 
            // tsmiInformation
            // 
            resources.ApplyResources(tsmiInformation, "tsmiInformation");
            tsmiInformation.Name = "tsmiInformation";
            tsmiInformation.IconName = "info";
            // 
            // tsmiChangelog
            // 
            resources.ApplyResources(tsmiChangelog, "tsmiChangelog");
            tsmiChangelog.Name = "tsmiChangelog";
            //
            // tsmiCheckUpdates
            //
            resources.ApplyResources(tsmiCheckUpdates, "tsmiCheckUpdates");
            tsmiCheckUpdates.Name = "tsmiCheckUpdates";
            //
            // tsmiShowLogs
            //
            resources.ApplyResources(tsmiShowLogs, "tsmiShowLogs");
            tsmiShowLogs.Name = "tsmiShowLogs";
            //
            // tsmiReportBug
            //
            resources.ApplyResources(tsmiReportBug, "tsmiReportBug");
            tsmiReportBug.Name = "tsmiReportBug";
            //
            // tsmiSuggestFeature
            //
            resources.ApplyResources(tsmiSuggestFeature, "tsmiSuggestFeature");
            tsmiSuggestFeature.Name = "tsmiSuggestFeature";
            //
            // toolMenu
            // 
            toolMenu.BackColor = SystemColors.MenuBar;
            toolMenu.ImageScalingSize = new Size(20, 20);
            toolMenu.Items.AddRange(new ToolStripItem[] { tsbSave, tsbOpen, tsbImport, tssbRecentDirs, tsbAddGVD, toolStripSeparator12, tssbUndo, tssbRedo, toolStripSeparator21, tsbAddTrain, tsbEditTrain, tsbDeleteTrain, tsbCopyTrain, toolStripSeparator10, tsbStanica, tsbGlobalSettings, toolStripSeparator11, tsbAppSettings, tsbInformation, toolStripSeparator13, toolStripLabel1, tscbStanica, toolStripLabel2, tscbObdobie, toolStripSeparator7, tssbStartINISS, tsbKillINISS, tsbShutdownINISS, tsbRestartINISS, toolStripSeparator19, tsbDatObm });
            resources.ApplyResources(toolMenu, "toolMenu");
            toolMenu.Name = "toolMenu";
            // 
            // tsbSave
            // 
            tsbSave.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbSave.IconName = "save";
            resources.ApplyResources(tsbSave, "tsbSave");
            tsbSave.Name = "tsbSave";
            // 
            // tsbOpen
            // 
            tsbOpen.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbOpen.IconName = "folder-open";
            resources.ApplyResources(tsbOpen, "tsbOpen");
            tsbOpen.Name = "tsbOpen";
            // 
            // tsbImport
            // 
            tsbImport.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbImport.DropDownItems.AddRange(new ToolStripItem[] { tsmimImportData, tsmimImportGVD, tsmimImportELIS });
            tsbImport.IconName = "import";
            resources.ApplyResources(tsbImport, "tsbImport");
            tsbImport.Name = "tsbImport";
            // 
            // tsmimImportData
            // 
            tsmimImportData.Name = "tsmimImportData";
            resources.ApplyResources(tsmimImportData, "tsmimImportData");
            // 
            // tsmimImportGVD
            // 
            tsmimImportGVD.Name = "tsmimImportGVD";
            resources.ApplyResources(tsmimImportGVD, "tsmimImportGVD");
            // 
            // tsmimImportELIS
            // 
            tsmimImportELIS.Name = "tsmimImportELIS";
            resources.ApplyResources(tsmimImportELIS, "tsmimImportELIS");
            // 
            // tssbUndo
            // 
            tssbUndo.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tssbUndo.IconName = "undo";
            resources.ApplyResources(tssbUndo, "tssbUndo");
            tssbUndo.Name = "tssbUndo";
            tssbUndo.DropDownOpening += tssbUndo_DropDownOpening;
            // 
            // tssbRedo
            // 
            tssbRedo.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tssbRedo.IconName = "redo";
            resources.ApplyResources(tssbRedo, "tssbRedo");
            tssbRedo.Name = "tssbRedo";
            tssbRedo.DropDownOpening += tssbRedo_DropDownOpening;
            // 
            // toolStripSeparator21
            // 
            toolStripSeparator21.Name = "toolStripSeparator21";
            resources.ApplyResources(toolStripSeparator21, "toolStripSeparator21");
            // 
            // tssbRecentDirs
            // 
            tssbRecentDirs.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tssbRecentDirs.IconName = "history";
            resources.ApplyResources(tssbRecentDirs, "tssbRecentDirs");
            tssbRecentDirs.Name = "tssbRecentDirs";
            // 
            // tsbAddGVD
            // 
            tsbAddGVD.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbAddGVD.IconName = "table";
            tsbAddGVD.IconBadge = "add";
            resources.ApplyResources(tsbAddGVD, "tsbAddGVD");
            tsbAddGVD.Name = "tsbAddGVD";
            // 
            // toolStripSeparator12
            // 
            resources.ApplyResources(toolStripSeparator12, "toolStripSeparator12");
            toolStripSeparator12.Name = "toolStripSeparator12";
            // 
            // tsbAddTrain
            // 
            tsbAddTrain.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbAddTrain.IconName = "train";
            tsbAddTrain.IconBadge = "add";
            resources.ApplyResources(tsbAddTrain, "tsbAddTrain");
            tsbAddTrain.Name = "tsbAddTrain";
            // 
            // tsbEditTrain
            // 
            tsbEditTrain.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbEditTrain.IconName = "train";
            tsbEditTrain.IconBadge = "edit";
            resources.ApplyResources(tsbEditTrain, "tsbEditTrain");
            tsbEditTrain.Name = "tsbEditTrain";
            // 
            // tsbDeleteTrain
            // 
            tsbDeleteTrain.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbDeleteTrain.IconName = "train";
            tsbDeleteTrain.IconBadge = "delete";
            resources.ApplyResources(tsbDeleteTrain, "tsbDeleteTrain");
            tsbDeleteTrain.Name = "tsbDeleteTrain";
            // 
            // tsbCopyTrain
            // 
            tsbCopyTrain.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbCopyTrain.IconName = "train";
            tsbCopyTrain.IconBadge = "copy";
            resources.ApplyResources(tsbCopyTrain, "tsbCopyTrain");
            tsbCopyTrain.Name = "tsbCopyTrain";
            // 
            // toolStripSeparator10
            // 
            resources.ApplyResources(toolStripSeparator10, "toolStripSeparator10");
            toolStripSeparator10.Name = "toolStripSeparator10";
            // 
            // tsbStanica
            // 
            tsbStanica.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbStanica.IconName = "building";
            tsbStanica.IconBadge = "settings";
            resources.ApplyResources(tsbStanica, "tsbStanica");
            tsbStanica.Name = "tsbStanica";
            // 
            // tsbGlobalSettings
            // 
            tsbGlobalSettings.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbGlobalSettings.IconName = "globe";
            tsbGlobalSettings.IconBadge = "settings";
            resources.ApplyResources(tsbGlobalSettings, "tsbGlobalSettings");
            tsbGlobalSettings.Name = "tsbGlobalSettings";
            // 
            // toolStripSeparator11
            // 
            resources.ApplyResources(toolStripSeparator11, "toolStripSeparator11");
            toolStripSeparator11.Name = "toolStripSeparator11";
            // 
            // tsbAppSettings
            // 
            tsbAppSettings.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbAppSettings.IconName = "settings";
            resources.ApplyResources(tsbAppSettings, "tsbAppSettings");
            tsbAppSettings.Name = "tsbAppSettings";
            // 
            // tsbInformation
            // 
            tsbInformation.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbInformation.IconName = "info";
            resources.ApplyResources(tsbInformation, "tsbInformation");
            tsbInformation.Name = "tsbInformation";
            // 
            // toolStripSeparator13
            // 
            resources.ApplyResources(toolStripSeparator13, "toolStripSeparator13");
            toolStripSeparator13.Name = "toolStripSeparator13";
            // 
            // toolStripLabel1
            // 
            toolStripLabel1.Margin = new Padding(0);
            toolStripLabel1.Name = "toolStripLabel1";
            resources.ApplyResources(toolStripLabel1, "toolStripLabel1");
            // 
            // tscbStanica
            // 
            tscbStanica.DropDownStyle = ComboBoxStyle.DropDownList;
            tscbStanica.DropDownWidth = 200;
            resources.ApplyResources(tscbStanica, "tscbStanica");
            tscbStanica.Margin = new Padding(0, 1, 15, 2);
            tscbStanica.Name = "tscbStanica";
            tscbStanica.SelectedIndexChanged += tscbStanica_SelectedIndexChanged;
            // 
            // toolStripLabel2
            // 
            toolStripLabel2.Margin = new Padding(0);
            toolStripLabel2.Name = "toolStripLabel2";
            resources.ApplyResources(toolStripLabel2, "toolStripLabel2");
            // 
            // tscbObdobie
            // 
            tscbObdobie.DropDownStyle = ComboBoxStyle.DropDownList;
            tscbObdobie.DropDownWidth = 150;
            resources.ApplyResources(tscbObdobie, "tscbObdobie");
            tscbObdobie.Margin = new Padding(0, 1, 10, 2);
            tscbObdobie.Name = "tscbObdobie";
            tscbObdobie.SelectedIndexChanged += tscbObdobie_SelectedIndexChanged;
            // 
            // toolStripSeparator7
            // 
            toolStripSeparator7.Name = "toolStripSeparator7";
            resources.ApplyResources(toolStripSeparator7, "toolStripSeparator7");
            // 
            // tssbStartINISS
            // 
            tssbStartINISS.DropDownItems.AddRange(new ToolStripItem[] { tsmiStartupSettings, toolStripSeparator8 });
            tssbStartINISS.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            tssbStartINISS.IconName = "run";
            resources.ApplyResources(tssbStartINISS, "tssbStartINISS");
            tssbStartINISS.Name = "tssbStartINISS";
            // 
            // tsmiStartupSettings
            // 
            tsmiStartupSettings.IconName = "edit";
            resources.ApplyResources(tsmiStartupSettings, "tsmiStartupSettings");
            tsmiStartupSettings.Name = "tsmiStartupSettings";
            // 
            // toolStripSeparator8
            // 
            toolStripSeparator8.Name = "toolStripSeparator8";
            resources.ApplyResources(toolStripSeparator8, "toolStripSeparator8");
            // 
            // tsbKillINISS
            // 
            tsbKillINISS.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbKillINISS.IconName = "kill";
            resources.ApplyResources(tsbKillINISS, "tsbKillINISS");
            tsbKillINISS.Name = "tsbKillINISS";
            // 
            // tsbShutdownINISS
            // 
            tsbShutdownINISS.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbShutdownINISS.IconName = "stop";
            resources.ApplyResources(tsbShutdownINISS, "tsbShutdownINISS");
            tsbShutdownINISS.Name = "tsbShutdownINISS";
            // 
            // tsbRestartINISS
            // 
            tsbRestartINISS.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbRestartINISS.IconName = "rerun";
            resources.ApplyResources(tsbRestartINISS, "tsbRestartINISS");
            tsbRestartINISS.Name = "tsbRestartINISS";
            // 
            // toolStripSeparator19
            // 
            toolStripSeparator19.Name = "toolStripSeparator19";
            resources.ApplyResources(toolStripSeparator19, "toolStripSeparator19");
            // 
            // tsbDatObm
            // 
            tsbDatObm.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbDatObm.IconName = "calendar-sparkle";
            resources.ApplyResources(tsbDatObm, "tsbDatObm");
            tsbDatObm.Name = "tsbDatObm";
            // 
            // dgvTrains
            // 
            dgvTrains.AllowUserToAddRows = false;
            dgvTrains.AllowUserToDeleteRows = false;
            dgvTrains.AllowUserToOrderColumns = true;
            dgvTrains.AllowUserToResizeRows = false;
            dgvTrains.AutoGenerateColumns = false;
            dgvTrains.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 238);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.Window;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvTrains.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            resources.ApplyResources(dgvTrains, "dgvTrains");
            dgvTrains.Columns.AddRange(new DataGridViewColumn[] { cisloDataGridViewTextBoxColumn, nameDataGridViewTextBoxColumn, typDataGridViewTextBoxColumn, LinkaPrichod, smerovanieDataGridViewTextBoxColumn, prichodDataGridViewTextBoxColumn, odchodDataGridViewTextBoxColumn, dgvcVychodziaStanica, dgvcKonecnaStanica, DatumoveObmedzenieText, Kolaj, Dopravca, LinkaOdchod, Ostatne });
            dgvTrains.DataSource = vlakBindingSource;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = SystemColors.Window;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 238);
            dataGridViewCellStyle5.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dgvTrains.DefaultCellStyle = dataGridViewCellStyle5;
            dgvTrains.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvTrains.Name = "dgvTrains";
            dgvTrains.RowTemplate.Height = 24;
            dgvTrains.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTrains.CellClick += dgvTrains_CellClick;
            dgvTrains.CellFormatting += dgvTrains_CellFormatting;
            dgvTrains.CellValidating += dgvTrains_CellValidating;
            dgvTrains.CellValueChanged += dgvTrains_CellValueChanged;
            dgvTrains.DataError += dgvTrains_DataError;
            dgvTrains.RowsAdded += dgvTrains_RowsAdded;
            dgvTrains.RowsRemoved += dgvTrains_RowsRemoved;
            // 
            // cisloDataGridViewTextBoxColumn
            // 
            cisloDataGridViewTextBoxColumn.DataPropertyName = "NumberVariant";
            resources.ApplyResources(cisloDataGridViewTextBoxColumn, "cisloDataGridViewTextBoxColumn");
            cisloDataGridViewTextBoxColumn.Name = "cisloDataGridViewTextBoxColumn";
            cisloDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // nameDataGridViewTextBoxColumn
            // 
            nameDataGridViewTextBoxColumn.DataPropertyName = "Name";
            resources.ApplyResources(nameDataGridViewTextBoxColumn, "nameDataGridViewTextBoxColumn");
            nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            nameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // typDataGridViewTextBoxColumn
            // 
            typDataGridViewTextBoxColumn.DataPropertyName = "Type";
            resources.ApplyResources(typDataGridViewTextBoxColumn, "typDataGridViewTextBoxColumn");
            typDataGridViewTextBoxColumn.Name = "typDataGridViewTextBoxColumn";
            typDataGridViewTextBoxColumn.ReadOnly = true;
            typDataGridViewTextBoxColumn.Resizable = DataGridViewTriState.True;
            // 
            // LinkaPrichod
            // 
            LinkaPrichod.DataPropertyName = "LineArrival";
            resources.ApplyResources(LinkaPrichod, "LinkaPrichod");
            LinkaPrichod.Name = "LinkaPrichod";
            // 
            // smerovanieDataGridViewTextBoxColumn
            // 
            smerovanieDataGridViewTextBoxColumn.DataPropertyName = "RoutingImage";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.NullValue = resources.GetObject("dataGridViewCellStyle2.NullValue");
            smerovanieDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle2;
            resources.ApplyResources(smerovanieDataGridViewTextBoxColumn, "smerovanieDataGridViewTextBoxColumn");
            smerovanieDataGridViewTextBoxColumn.Name = "smerovanieDataGridViewTextBoxColumn";
            smerovanieDataGridViewTextBoxColumn.ReadOnly = true;
            smerovanieDataGridViewTextBoxColumn.Resizable = DataGridViewTriState.True;
            // 
            // prichodDataGridViewTextBoxColumn
            // 
            prichodDataGridViewTextBoxColumn.DataPropertyName = "Arrival";
            dataGridViewCellStyle3.Format = "HH:mm";
            prichodDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle3;
            resources.ApplyResources(prichodDataGridViewTextBoxColumn, "prichodDataGridViewTextBoxColumn");
            prichodDataGridViewTextBoxColumn.Name = "prichodDataGridViewTextBoxColumn";
            // 
            // odchodDataGridViewTextBoxColumn
            // 
            odchodDataGridViewTextBoxColumn.DataPropertyName = "Departure";
            dataGridViewCellStyle4.Format = "HH:mm";
            odchodDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle4;
            resources.ApplyResources(odchodDataGridViewTextBoxColumn, "odchodDataGridViewTextBoxColumn");
            odchodDataGridViewTextBoxColumn.Name = "odchodDataGridViewTextBoxColumn";
            // 
            // dgvcVychodziaStanica
            // 
            dgvcVychodziaStanica.DataPropertyName = "StartingStation";
            resources.ApplyResources(dgvcVychodziaStanica, "dgvcVychodziaStanica");
            dgvcVychodziaStanica.Name = "dgvcVychodziaStanica";
            dgvcVychodziaStanica.ReadOnly = true;
            // 
            // dgvcKonecnaStanica
            // 
            dgvcKonecnaStanica.DataPropertyName = "EndingStation";
            resources.ApplyResources(dgvcKonecnaStanica, "dgvcKonecnaStanica");
            dgvcKonecnaStanica.Name = "dgvcKonecnaStanica";
            dgvcKonecnaStanica.ReadOnly = true;
            // 
            // DatumoveObmedzenieText
            // 
            DatumoveObmedzenieText.DataPropertyName = "DateLimitText";
            resources.ApplyResources(DatumoveObmedzenieText, "DatumoveObmedzenieText");
            DatumoveObmedzenieText.Name = "DatumoveObmedzenieText";
            // 
            // Kolaj
            // 
            Kolaj.DataPropertyName = "Track";
            Kolaj.DataSource = trackBindingSource;
            Kolaj.DisplayMember = "Key";
            Kolaj.DropDownSelectedBackColor = SystemColors.Highlight;
            resources.ApplyResources(Kolaj, "Kolaj");
            Kolaj.Name = "Kolaj";
            exComboBoxStyle1.ArrowColor = null;
            exComboBoxStyle1.BackColor = null;
            exComboBoxStyle1.BorderColor = null;
            exComboBoxStyle1.ButtonBackColor = null;
            exComboBoxStyle1.ButtonBorderColor = null;
            exComboBoxStyle1.ButtonRenderFirst = null;
            exComboBoxStyle1.ForeColor = null;
            Kolaj.StyleDisabled = exComboBoxStyle1;
            exComboBoxStyle2.ArrowColor = null;
            exComboBoxStyle2.BackColor = null;
            exComboBoxStyle2.BorderColor = null;
            exComboBoxStyle2.ButtonBackColor = null;
            exComboBoxStyle2.ButtonBorderColor = null;
            exComboBoxStyle2.ButtonRenderFirst = null;
            exComboBoxStyle2.ForeColor = null;
            Kolaj.StyleHighlight = exComboBoxStyle2;
            exComboBoxStyle3.ArrowColor = null;
            exComboBoxStyle3.BackColor = null;
            exComboBoxStyle3.BorderColor = null;
            exComboBoxStyle3.ButtonBackColor = null;
            exComboBoxStyle3.ButtonBorderColor = Color.White;
            exComboBoxStyle3.ButtonRenderFirst = true;
            exComboBoxStyle3.ForeColor = null;
            Kolaj.StyleNormal = exComboBoxStyle3;
            exComboBoxStyle4.ArrowColor = null;
            exComboBoxStyle4.BackColor = null;
            exComboBoxStyle4.BorderColor = null;
            exComboBoxStyle4.ButtonBackColor = null;
            exComboBoxStyle4.ButtonBorderColor = null;
            exComboBoxStyle4.ButtonRenderFirst = null;
            exComboBoxStyle4.ForeColor = null;
            Kolaj.StyleSelected = exComboBoxStyle4;
            Kolaj.ValueMember = "This";
            // 
            // trackBindingSource
            // 
            trackBindingSource.DataSource = typeof(Track);
            // 
            // Dopravca
            // 
            Dopravca.DataPropertyName = "Operator";
            Dopravca.DataSource = operatorBindingSource;
            Dopravca.DisplayMember = "Name";
            Dopravca.DropDownSelectedBackColor = SystemColors.Highlight;
            resources.ApplyResources(Dopravca, "Dopravca");
            Dopravca.Name = "Dopravca";
            exComboBoxStyle5.ArrowColor = null;
            exComboBoxStyle5.BackColor = null;
            exComboBoxStyle5.BorderColor = null;
            exComboBoxStyle5.ButtonBackColor = null;
            exComboBoxStyle5.ButtonBorderColor = null;
            exComboBoxStyle5.ButtonRenderFirst = null;
            exComboBoxStyle5.ForeColor = null;
            Dopravca.StyleDisabled = exComboBoxStyle5;
            exComboBoxStyle6.ArrowColor = null;
            exComboBoxStyle6.BackColor = null;
            exComboBoxStyle6.BorderColor = null;
            exComboBoxStyle6.ButtonBackColor = null;
            exComboBoxStyle6.ButtonBorderColor = null;
            exComboBoxStyle6.ButtonRenderFirst = null;
            exComboBoxStyle6.ForeColor = null;
            Dopravca.StyleHighlight = exComboBoxStyle6;
            exComboBoxStyle7.ArrowColor = null;
            exComboBoxStyle7.BackColor = null;
            exComboBoxStyle7.BorderColor = null;
            exComboBoxStyle7.ButtonBackColor = null;
            exComboBoxStyle7.ButtonBorderColor = Color.White;
            exComboBoxStyle7.ButtonRenderFirst = true;
            exComboBoxStyle7.ForeColor = null;
            Dopravca.StyleNormal = exComboBoxStyle7;
            exComboBoxStyle8.ArrowColor = null;
            exComboBoxStyle8.BackColor = null;
            exComboBoxStyle8.BorderColor = null;
            exComboBoxStyle8.ButtonBackColor = null;
            exComboBoxStyle8.ButtonBorderColor = null;
            exComboBoxStyle8.ButtonRenderFirst = null;
            exComboBoxStyle8.ForeColor = null;
            Dopravca.StyleSelected = exComboBoxStyle8;
            Dopravca.ValueMember = "This";
            // 
            // operatorBindingSource
            // 
            operatorBindingSource.DataSource = typeof(Operator);
            // 
            // LinkaOdchod
            // 
            LinkaOdchod.DataPropertyName = "LineDeparture";
            resources.ApplyResources(LinkaOdchod, "LinkaOdchod");
            LinkaOdchod.Name = "LinkaOdchod";
            // 
            // Ostatne
            // 
            Ostatne.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            resources.ApplyResources(Ostatne, "Ostatne");
            Ostatne.Name = "Ostatne";
            Ostatne.UseColumnTextForButtonValue = true;
            // 
            // vlakBindingSource
            // 
            vlakBindingSource.DataSource = typeof(Train);
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.DataPropertyName = "VychodziaStanica";
            resources.ApplyResources(dataGridViewTextBoxColumn1, "dataGridViewTextBoxColumn1");
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.DataPropertyName = "KonecnaStanica";
            resources.ApplyResources(dataGridViewTextBoxColumn2, "dataGridViewTextBoxColumn2");
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.DataPropertyName = "VychodziaStanica";
            resources.ApplyResources(dataGridViewTextBoxColumn3, "dataGridViewTextBoxColumn3");
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.DataPropertyName = "KonecnaStanica";
            resources.ApplyResources(dataGridViewTextBoxColumn4, "dataGridViewTextBoxColumn4");
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewTextBoxColumn5.DataPropertyName = "VychodziaStanica";
            resources.ApplyResources(dataGridViewTextBoxColumn5, "dataGridViewTextBoxColumn5");
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewTextBoxColumn6.DataPropertyName = "KonecnaStanica";
            resources.ApplyResources(dataGridViewTextBoxColumn6, "dataGridViewTextBoxColumn6");
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.DataPropertyName = "VychodziaStanica";
            resources.ApplyResources(dataGridViewTextBoxColumn7, "dataGridViewTextBoxColumn7");
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            dataGridViewTextBoxColumn7.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewTextBoxColumn8.DataPropertyName = "KonecnaStanica";
            resources.ApplyResources(dataGridViewTextBoxColumn8, "dataGridViewTextBoxColumn8");
            dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            dataGridViewTextBoxColumn8.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn9
            // 
            dataGridViewTextBoxColumn9.DataPropertyName = "VychodziaStanica";
            resources.ApplyResources(dataGridViewTextBoxColumn9, "dataGridViewTextBoxColumn9");
            dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            dataGridViewTextBoxColumn9.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn10
            // 
            dataGridViewTextBoxColumn10.DataPropertyName = "KonecnaStanica";
            resources.ApplyResources(dataGridViewTextBoxColumn10, "dataGridViewTextBoxColumn10");
            dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            dataGridViewTextBoxColumn10.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn11
            // 
            dataGridViewTextBoxColumn11.DataPropertyName = "VychodziaStanica";
            resources.ApplyResources(dataGridViewTextBoxColumn11, "dataGridViewTextBoxColumn11");
            dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            dataGridViewTextBoxColumn11.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn12
            // 
            dataGridViewTextBoxColumn12.DataPropertyName = "KonecnaStanica";
            resources.ApplyResources(dataGridViewTextBoxColumn12, "dataGridViewTextBoxColumn12");
            dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
            dataGridViewTextBoxColumn12.ReadOnly = true;
            // 
            // dOpenELIS
            // 
            resources.ApplyResources(dOpenELIS, "dOpenELIS");
            // 
            // 
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, tsslTrainCountWithVariants, tsslTrainCount, tsslSelTrainName, tsslSelTrainVariants });
            resources.ApplyResources(statusStrip, "statusStrip");
            statusStrip.Name = "statusStrip";
            statusStrip.SizingGrip = false;
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            resources.ApplyResources(toolStripStatusLabel1, "toolStripStatusLabel1");
            toolStripStatusLabel1.Spring = true;
            // 
            // tsslTrainCountWithVariants
            // 
            tsslTrainCountWithVariants.Name = "tsslTrainCountWithVariants";
            resources.ApplyResources(tsslTrainCountWithVariants, "tsslTrainCountWithVariants");
            // 
            // tsslTrainCount
            // 
            tsslTrainCount.BorderSides = ToolStripStatusLabelBorderSides.Right;
            tsslTrainCount.Name = "tsslTrainCount";
            resources.ApplyResources(tsslTrainCount, "tsslTrainCount");
            // 
            // tsslSelTrainName
            // 
            tsslSelTrainName.Name = "tsslSelTrainName";
            resources.ApplyResources(tsslSelTrainName, "tsslSelTrainName");
            // 
            // tsslSelTrainVariants
            // 
            tsslSelTrainVariants.Name = "tsslSelTrainVariants";
            resources.ApplyResources(tsslSelTrainVariants, "tsslSelTrainVariants");
            // 
            // dataGridViewTextBoxColumn13
            // 
            dataGridViewTextBoxColumn13.DataPropertyName = "StartingStation";
            resources.ApplyResources(dataGridViewTextBoxColumn13, "dataGridViewTextBoxColumn13");
            dataGridViewTextBoxColumn13.Name = "dataGridViewTextBoxColumn13";
            dataGridViewTextBoxColumn13.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn14
            // 
            dataGridViewTextBoxColumn14.DataPropertyName = "EndingStation";
            resources.ApplyResources(dataGridViewTextBoxColumn14, "dataGridViewTextBoxColumn14");
            dataGridViewTextBoxColumn14.Name = "dataGridViewTextBoxColumn14";
            dataGridViewTextBoxColumn14.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn15
            // 
            dataGridViewTextBoxColumn15.DataPropertyName = "StartingStation";
            resources.ApplyResources(dataGridViewTextBoxColumn15, "dataGridViewTextBoxColumn15");
            dataGridViewTextBoxColumn15.Name = "dataGridViewTextBoxColumn15";
            dataGridViewTextBoxColumn15.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn16
            // 
            dataGridViewTextBoxColumn16.DataPropertyName = "EndingStation";
            resources.ApplyResources(dataGridViewTextBoxColumn16, "dataGridViewTextBoxColumn16");
            dataGridViewTextBoxColumn16.Name = "dataGridViewTextBoxColumn16";
            dataGridViewTextBoxColumn16.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn17
            // 
            dataGridViewTextBoxColumn17.DataPropertyName = "StartingStation";
            resources.ApplyResources(dataGridViewTextBoxColumn17, "dataGridViewTextBoxColumn17");
            dataGridViewTextBoxColumn17.Name = "dataGridViewTextBoxColumn17";
            dataGridViewTextBoxColumn17.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn18
            // 
            dataGridViewTextBoxColumn18.DataPropertyName = "EndingStation";
            resources.ApplyResources(dataGridViewTextBoxColumn18, "dataGridViewTextBoxColumn18");
            dataGridViewTextBoxColumn18.Name = "dataGridViewTextBoxColumn18";
            dataGridViewTextBoxColumn18.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn19
            // 
            dataGridViewTextBoxColumn19.DataPropertyName = "StartingStation";
            resources.ApplyResources(dataGridViewTextBoxColumn19, "dataGridViewTextBoxColumn19");
            dataGridViewTextBoxColumn19.Name = "dataGridViewTextBoxColumn19";
            dataGridViewTextBoxColumn19.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn20
            // 
            dataGridViewTextBoxColumn20.DataPropertyName = "EndingStation";
            resources.ApplyResources(dataGridViewTextBoxColumn20, "dataGridViewTextBoxColumn20");
            dataGridViewTextBoxColumn20.Name = "dataGridViewTextBoxColumn20";
            dataGridViewTextBoxColumn20.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn21
            // 
            dataGridViewTextBoxColumn21.DataPropertyName = "StartingStation";
            resources.ApplyResources(dataGridViewTextBoxColumn21, "dataGridViewTextBoxColumn21");
            dataGridViewTextBoxColumn21.Name = "dataGridViewTextBoxColumn21";
            dataGridViewTextBoxColumn21.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn22
            // 
            dataGridViewTextBoxColumn22.DataPropertyName = "EndingStation";
            resources.ApplyResources(dataGridViewTextBoxColumn22, "dataGridViewTextBoxColumn22");
            dataGridViewTextBoxColumn22.Name = "dataGridViewTextBoxColumn22";
            dataGridViewTextBoxColumn22.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn23
            // 
            dataGridViewTextBoxColumn23.DataPropertyName = "StartingStation";
            resources.ApplyResources(dataGridViewTextBoxColumn23, "dataGridViewTextBoxColumn23");
            dataGridViewTextBoxColumn23.Name = "dataGridViewTextBoxColumn23";
            dataGridViewTextBoxColumn23.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn24
            // 
            dataGridViewTextBoxColumn24.DataPropertyName = "EndingStation";
            resources.ApplyResources(dataGridViewTextBoxColumn24, "dataGridViewTextBoxColumn24");
            dataGridViewTextBoxColumn24.Name = "dataGridViewTextBoxColumn24";
            dataGridViewTextBoxColumn24.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn25
            // 
            dataGridViewTextBoxColumn25.DataPropertyName = "StartingStation";
            resources.ApplyResources(dataGridViewTextBoxColumn25, "dataGridViewTextBoxColumn25");
            dataGridViewTextBoxColumn25.Name = "dataGridViewTextBoxColumn25";
            dataGridViewTextBoxColumn25.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn26
            // 
            dataGridViewTextBoxColumn26.DataPropertyName = "EndingStation";
            resources.ApplyResources(dataGridViewTextBoxColumn26, "dataGridViewTextBoxColumn26");
            dataGridViewTextBoxColumn26.Name = "dataGridViewTextBoxColumn26";
            dataGridViewTextBoxColumn26.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn27
            // 
            dataGridViewTextBoxColumn27.DataPropertyName = "StartingStation";
            resources.ApplyResources(dataGridViewTextBoxColumn27, "dataGridViewTextBoxColumn27");
            dataGridViewTextBoxColumn27.Name = "dataGridViewTextBoxColumn27";
            dataGridViewTextBoxColumn27.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn28
            // 
            dataGridViewTextBoxColumn28.DataPropertyName = "EndingStation";
            resources.ApplyResources(dataGridViewTextBoxColumn28, "dataGridViewTextBoxColumn28");
            dataGridViewTextBoxColumn28.Name = "dataGridViewTextBoxColumn28";
            dataGridViewTextBoxColumn28.ReadOnly = true;
            // 
            // panelMain
            // 
            panelMain.Controls.Add(dgvTrains);
            resources.ApplyResources(panelMain, "panelMain");
            panelMain.Name = "panelMain";
            // 
            // dataGridViewExComboBoxColumn1
            // 
            dataGridViewExComboBoxColumn1.DataPropertyName = "Track";
            dataGridViewExComboBoxColumn1.DataSource = trackBindingSource;
            dataGridViewExComboBoxColumn1.DisplayMember = "Key";
            dataGridViewExComboBoxColumn1.DropDownSelectedBackColor = SystemColors.Highlight;
            resources.ApplyResources(dataGridViewExComboBoxColumn1, "dataGridViewExComboBoxColumn1");
            dataGridViewExComboBoxColumn1.Name = "dataGridViewExComboBoxColumn1";
            exComboBoxStyle9.ArrowColor = null;
            exComboBoxStyle9.BackColor = null;
            exComboBoxStyle9.BorderColor = null;
            exComboBoxStyle9.ButtonBackColor = null;
            exComboBoxStyle9.ButtonBorderColor = null;
            exComboBoxStyle9.ButtonRenderFirst = null;
            exComboBoxStyle9.ForeColor = null;
            dataGridViewExComboBoxColumn1.StyleDisabled = exComboBoxStyle9;
            exComboBoxStyle10.ArrowColor = null;
            exComboBoxStyle10.BackColor = null;
            exComboBoxStyle10.BorderColor = null;
            exComboBoxStyle10.ButtonBackColor = null;
            exComboBoxStyle10.ButtonBorderColor = null;
            exComboBoxStyle10.ButtonRenderFirst = null;
            exComboBoxStyle10.ForeColor = null;
            dataGridViewExComboBoxColumn1.StyleHighlight = exComboBoxStyle10;
            exComboBoxStyle11.ArrowColor = null;
            exComboBoxStyle11.BackColor = null;
            exComboBoxStyle11.BorderColor = null;
            exComboBoxStyle11.ButtonBackColor = null;
            exComboBoxStyle11.ButtonBorderColor = Color.White;
            exComboBoxStyle11.ButtonRenderFirst = true;
            exComboBoxStyle11.ForeColor = null;
            dataGridViewExComboBoxColumn1.StyleNormal = exComboBoxStyle11;
            exComboBoxStyle12.ArrowColor = null;
            exComboBoxStyle12.BackColor = null;
            exComboBoxStyle12.BorderColor = null;
            exComboBoxStyle12.ButtonBackColor = null;
            exComboBoxStyle12.ButtonBorderColor = null;
            exComboBoxStyle12.ButtonRenderFirst = null;
            exComboBoxStyle12.ForeColor = null;
            dataGridViewExComboBoxColumn1.StyleSelected = exComboBoxStyle12;
            dataGridViewExComboBoxColumn1.ValueMember = "This";
            // 
            // dataGridViewExComboBoxColumn2
            // 
            dataGridViewExComboBoxColumn2.DataPropertyName = "Operator";
            dataGridViewExComboBoxColumn2.DataSource = operatorBindingSource;
            dataGridViewExComboBoxColumn2.DisplayMember = "Name";
            dataGridViewExComboBoxColumn2.DropDownSelectedBackColor = SystemColors.Highlight;
            resources.ApplyResources(dataGridViewExComboBoxColumn2, "dataGridViewExComboBoxColumn2");
            dataGridViewExComboBoxColumn2.Name = "dataGridViewExComboBoxColumn2";
            exComboBoxStyle13.ArrowColor = null;
            exComboBoxStyle13.BackColor = null;
            exComboBoxStyle13.BorderColor = null;
            exComboBoxStyle13.ButtonBackColor = null;
            exComboBoxStyle13.ButtonBorderColor = null;
            exComboBoxStyle13.ButtonRenderFirst = null;
            exComboBoxStyle13.ForeColor = null;
            dataGridViewExComboBoxColumn2.StyleDisabled = exComboBoxStyle13;
            exComboBoxStyle14.ArrowColor = null;
            exComboBoxStyle14.BackColor = null;
            exComboBoxStyle14.BorderColor = null;
            exComboBoxStyle14.ButtonBackColor = null;
            exComboBoxStyle14.ButtonBorderColor = null;
            exComboBoxStyle14.ButtonRenderFirst = null;
            exComboBoxStyle14.ForeColor = null;
            dataGridViewExComboBoxColumn2.StyleHighlight = exComboBoxStyle14;
            exComboBoxStyle15.ArrowColor = null;
            exComboBoxStyle15.BackColor = null;
            exComboBoxStyle15.BorderColor = null;
            exComboBoxStyle15.ButtonBackColor = null;
            exComboBoxStyle15.ButtonBorderColor = Color.White;
            exComboBoxStyle15.ButtonRenderFirst = true;
            exComboBoxStyle15.ForeColor = null;
            dataGridViewExComboBoxColumn2.StyleNormal = exComboBoxStyle15;
            exComboBoxStyle16.ArrowColor = null;
            exComboBoxStyle16.BackColor = null;
            exComboBoxStyle16.BorderColor = null;
            exComboBoxStyle16.ButtonBackColor = null;
            exComboBoxStyle16.ButtonBorderColor = null;
            exComboBoxStyle16.ButtonRenderFirst = null;
            exComboBoxStyle16.ForeColor = null;
            dataGridViewExComboBoxColumn2.StyleSelected = exComboBoxStyle16;
            dataGridViewExComboBoxColumn2.ValueMember = "This";
            // 
            // dataGridViewExComboBoxColumn3
            // 
            dataGridViewExComboBoxColumn3.DataPropertyName = "Track";
            dataGridViewExComboBoxColumn3.DataSource = trackBindingSource;
            dataGridViewExComboBoxColumn3.DisplayMember = "Key";
            dataGridViewExComboBoxColumn3.DropDownSelectedBackColor = SystemColors.Highlight;
            resources.ApplyResources(dataGridViewExComboBoxColumn3, "dataGridViewExComboBoxColumn3");
            dataGridViewExComboBoxColumn3.Name = "dataGridViewExComboBoxColumn3";
            exComboBoxStyle17.ArrowColor = null;
            exComboBoxStyle17.BackColor = null;
            exComboBoxStyle17.BorderColor = null;
            exComboBoxStyle17.ButtonBackColor = null;
            exComboBoxStyle17.ButtonBorderColor = null;
            exComboBoxStyle17.ButtonRenderFirst = null;
            exComboBoxStyle17.ForeColor = null;
            dataGridViewExComboBoxColumn3.StyleDisabled = exComboBoxStyle17;
            exComboBoxStyle18.ArrowColor = null;
            exComboBoxStyle18.BackColor = null;
            exComboBoxStyle18.BorderColor = null;
            exComboBoxStyle18.ButtonBackColor = null;
            exComboBoxStyle18.ButtonBorderColor = null;
            exComboBoxStyle18.ButtonRenderFirst = null;
            exComboBoxStyle18.ForeColor = null;
            dataGridViewExComboBoxColumn3.StyleHighlight = exComboBoxStyle18;
            exComboBoxStyle19.ArrowColor = null;
            exComboBoxStyle19.BackColor = null;
            exComboBoxStyle19.BorderColor = null;
            exComboBoxStyle19.ButtonBackColor = null;
            exComboBoxStyle19.ButtonBorderColor = Color.White;
            exComboBoxStyle19.ButtonRenderFirst = true;
            exComboBoxStyle19.ForeColor = null;
            dataGridViewExComboBoxColumn3.StyleNormal = exComboBoxStyle19;
            exComboBoxStyle20.ArrowColor = null;
            exComboBoxStyle20.BackColor = null;
            exComboBoxStyle20.BorderColor = null;
            exComboBoxStyle20.ButtonBackColor = null;
            exComboBoxStyle20.ButtonBorderColor = null;
            exComboBoxStyle20.ButtonRenderFirst = null;
            exComboBoxStyle20.ForeColor = null;
            dataGridViewExComboBoxColumn3.StyleSelected = exComboBoxStyle20;
            dataGridViewExComboBoxColumn3.ValueMember = "This";
            // 
            // dataGridViewExComboBoxColumn4
            // 
            dataGridViewExComboBoxColumn4.DataPropertyName = "Operator";
            dataGridViewExComboBoxColumn4.DataSource = operatorBindingSource;
            dataGridViewExComboBoxColumn4.DisplayMember = "Name";
            dataGridViewExComboBoxColumn4.DropDownSelectedBackColor = SystemColors.Highlight;
            resources.ApplyResources(dataGridViewExComboBoxColumn4, "dataGridViewExComboBoxColumn4");
            dataGridViewExComboBoxColumn4.Name = "dataGridViewExComboBoxColumn4";
            exComboBoxStyle21.ArrowColor = null;
            exComboBoxStyle21.BackColor = null;
            exComboBoxStyle21.BorderColor = null;
            exComboBoxStyle21.ButtonBackColor = null;
            exComboBoxStyle21.ButtonBorderColor = null;
            exComboBoxStyle21.ButtonRenderFirst = null;
            exComboBoxStyle21.ForeColor = null;
            dataGridViewExComboBoxColumn4.StyleDisabled = exComboBoxStyle21;
            exComboBoxStyle22.ArrowColor = null;
            exComboBoxStyle22.BackColor = null;
            exComboBoxStyle22.BorderColor = null;
            exComboBoxStyle22.ButtonBackColor = null;
            exComboBoxStyle22.ButtonBorderColor = null;
            exComboBoxStyle22.ButtonRenderFirst = null;
            exComboBoxStyle22.ForeColor = null;
            dataGridViewExComboBoxColumn4.StyleHighlight = exComboBoxStyle22;
            exComboBoxStyle23.ArrowColor = null;
            exComboBoxStyle23.BackColor = null;
            exComboBoxStyle23.BorderColor = null;
            exComboBoxStyle23.ButtonBackColor = null;
            exComboBoxStyle23.ButtonBorderColor = Color.White;
            exComboBoxStyle23.ButtonRenderFirst = true;
            exComboBoxStyle23.ForeColor = null;
            dataGridViewExComboBoxColumn4.StyleNormal = exComboBoxStyle23;
            exComboBoxStyle24.ArrowColor = null;
            exComboBoxStyle24.BackColor = null;
            exComboBoxStyle24.BorderColor = null;
            exComboBoxStyle24.ButtonBackColor = null;
            exComboBoxStyle24.ButtonBorderColor = null;
            exComboBoxStyle24.ButtonRenderFirst = null;
            exComboBoxStyle24.ForeColor = null;
            dataGridViewExComboBoxColumn4.StyleSelected = exComboBoxStyle24;
            dataGridViewExComboBoxColumn4.ValueMember = "This";
            // 
            // dataGridViewExComboBoxColumn5
            // 
            dataGridViewExComboBoxColumn5.DataPropertyName = "Track";
            dataGridViewExComboBoxColumn5.DataSource = trackBindingSource;
            dataGridViewExComboBoxColumn5.DisplayMember = "Key";
            dataGridViewExComboBoxColumn5.DropDownSelectedBackColor = SystemColors.Highlight;
            resources.ApplyResources(dataGridViewExComboBoxColumn5, "dataGridViewExComboBoxColumn5");
            dataGridViewExComboBoxColumn5.Name = "dataGridViewExComboBoxColumn5";
            exComboBoxStyle25.ArrowColor = null;
            exComboBoxStyle25.BackColor = null;
            exComboBoxStyle25.BorderColor = null;
            exComboBoxStyle25.ButtonBackColor = null;
            exComboBoxStyle25.ButtonBorderColor = null;
            exComboBoxStyle25.ButtonRenderFirst = null;
            exComboBoxStyle25.ForeColor = null;
            dataGridViewExComboBoxColumn5.StyleDisabled = exComboBoxStyle25;
            exComboBoxStyle26.ArrowColor = null;
            exComboBoxStyle26.BackColor = null;
            exComboBoxStyle26.BorderColor = null;
            exComboBoxStyle26.ButtonBackColor = null;
            exComboBoxStyle26.ButtonBorderColor = null;
            exComboBoxStyle26.ButtonRenderFirst = null;
            exComboBoxStyle26.ForeColor = null;
            dataGridViewExComboBoxColumn5.StyleHighlight = exComboBoxStyle26;
            exComboBoxStyle27.ArrowColor = null;
            exComboBoxStyle27.BackColor = null;
            exComboBoxStyle27.BorderColor = null;
            exComboBoxStyle27.ButtonBackColor = null;
            exComboBoxStyle27.ButtonBorderColor = Color.White;
            exComboBoxStyle27.ButtonRenderFirst = true;
            exComboBoxStyle27.ForeColor = null;
            dataGridViewExComboBoxColumn5.StyleNormal = exComboBoxStyle27;
            exComboBoxStyle28.ArrowColor = null;
            exComboBoxStyle28.BackColor = null;
            exComboBoxStyle28.BorderColor = null;
            exComboBoxStyle28.ButtonBackColor = null;
            exComboBoxStyle28.ButtonBorderColor = null;
            exComboBoxStyle28.ButtonRenderFirst = null;
            exComboBoxStyle28.ForeColor = null;
            dataGridViewExComboBoxColumn5.StyleSelected = exComboBoxStyle28;
            dataGridViewExComboBoxColumn5.ValueMember = "This";
            // 
            // dataGridViewExComboBoxColumn6
            // 
            dataGridViewExComboBoxColumn6.DataPropertyName = "Operator";
            dataGridViewExComboBoxColumn6.DataSource = operatorBindingSource;
            dataGridViewExComboBoxColumn6.DisplayMember = "Name";
            dataGridViewExComboBoxColumn6.DropDownSelectedBackColor = SystemColors.Highlight;
            resources.ApplyResources(dataGridViewExComboBoxColumn6, "dataGridViewExComboBoxColumn6");
            dataGridViewExComboBoxColumn6.Name = "dataGridViewExComboBoxColumn6";
            exComboBoxStyle29.ArrowColor = null;
            exComboBoxStyle29.BackColor = null;
            exComboBoxStyle29.BorderColor = null;
            exComboBoxStyle29.ButtonBackColor = null;
            exComboBoxStyle29.ButtonBorderColor = null;
            exComboBoxStyle29.ButtonRenderFirst = null;
            exComboBoxStyle29.ForeColor = null;
            dataGridViewExComboBoxColumn6.StyleDisabled = exComboBoxStyle29;
            exComboBoxStyle30.ArrowColor = null;
            exComboBoxStyle30.BackColor = null;
            exComboBoxStyle30.BorderColor = null;
            exComboBoxStyle30.ButtonBackColor = null;
            exComboBoxStyle30.ButtonBorderColor = null;
            exComboBoxStyle30.ButtonRenderFirst = null;
            exComboBoxStyle30.ForeColor = null;
            dataGridViewExComboBoxColumn6.StyleHighlight = exComboBoxStyle30;
            exComboBoxStyle31.ArrowColor = null;
            exComboBoxStyle31.BackColor = null;
            exComboBoxStyle31.BorderColor = null;
            exComboBoxStyle31.ButtonBackColor = null;
            exComboBoxStyle31.ButtonBorderColor = Color.White;
            exComboBoxStyle31.ButtonRenderFirst = true;
            exComboBoxStyle31.ForeColor = null;
            dataGridViewExComboBoxColumn6.StyleNormal = exComboBoxStyle31;
            exComboBoxStyle32.ArrowColor = null;
            exComboBoxStyle32.BackColor = null;
            exComboBoxStyle32.BorderColor = null;
            exComboBoxStyle32.ButtonBackColor = null;
            exComboBoxStyle32.ButtonBorderColor = null;
            exComboBoxStyle32.ButtonRenderFirst = null;
            exComboBoxStyle32.ForeColor = null;
            dataGridViewExComboBoxColumn6.StyleSelected = exComboBoxStyle32;
            dataGridViewExComboBoxColumn6.ValueMember = "This";
            // 
            // dataGridViewExComboBoxColumn7
            // 
            dataGridViewExComboBoxColumn7.DataPropertyName = "Track";
            dataGridViewExComboBoxColumn7.DataSource = trackBindingSource;
            dataGridViewExComboBoxColumn7.DisplayMember = "Key";
            dataGridViewExComboBoxColumn7.DropDownSelectedBackColor = SystemColors.Highlight;
            resources.ApplyResources(dataGridViewExComboBoxColumn7, "dataGridViewExComboBoxColumn7");
            dataGridViewExComboBoxColumn7.Name = "dataGridViewExComboBoxColumn7";
            exComboBoxStyle33.ArrowColor = null;
            exComboBoxStyle33.BackColor = null;
            exComboBoxStyle33.BorderColor = null;
            exComboBoxStyle33.ButtonBackColor = null;
            exComboBoxStyle33.ButtonBorderColor = null;
            exComboBoxStyle33.ButtonRenderFirst = null;
            exComboBoxStyle33.ForeColor = null;
            dataGridViewExComboBoxColumn7.StyleDisabled = exComboBoxStyle33;
            exComboBoxStyle34.ArrowColor = null;
            exComboBoxStyle34.BackColor = null;
            exComboBoxStyle34.BorderColor = null;
            exComboBoxStyle34.ButtonBackColor = null;
            exComboBoxStyle34.ButtonBorderColor = null;
            exComboBoxStyle34.ButtonRenderFirst = null;
            exComboBoxStyle34.ForeColor = null;
            dataGridViewExComboBoxColumn7.StyleHighlight = exComboBoxStyle34;
            exComboBoxStyle35.ArrowColor = null;
            exComboBoxStyle35.BackColor = null;
            exComboBoxStyle35.BorderColor = null;
            exComboBoxStyle35.ButtonBackColor = null;
            exComboBoxStyle35.ButtonBorderColor = Color.White;
            exComboBoxStyle35.ButtonRenderFirst = true;
            exComboBoxStyle35.ForeColor = null;
            dataGridViewExComboBoxColumn7.StyleNormal = exComboBoxStyle35;
            exComboBoxStyle36.ArrowColor = null;
            exComboBoxStyle36.BackColor = null;
            exComboBoxStyle36.BorderColor = null;
            exComboBoxStyle36.ButtonBackColor = null;
            exComboBoxStyle36.ButtonBorderColor = null;
            exComboBoxStyle36.ButtonRenderFirst = null;
            exComboBoxStyle36.ForeColor = null;
            dataGridViewExComboBoxColumn7.StyleSelected = exComboBoxStyle36;
            dataGridViewExComboBoxColumn7.ValueMember = "This";
            // 
            // dataGridViewExComboBoxColumn8
            // 
            dataGridViewExComboBoxColumn8.DataPropertyName = "Operator";
            dataGridViewExComboBoxColumn8.DataSource = operatorBindingSource;
            dataGridViewExComboBoxColumn8.DisplayMember = "Name";
            dataGridViewExComboBoxColumn8.DropDownSelectedBackColor = SystemColors.Highlight;
            resources.ApplyResources(dataGridViewExComboBoxColumn8, "dataGridViewExComboBoxColumn8");
            dataGridViewExComboBoxColumn8.Name = "dataGridViewExComboBoxColumn8";
            exComboBoxStyle37.ArrowColor = null;
            exComboBoxStyle37.BackColor = null;
            exComboBoxStyle37.BorderColor = null;
            exComboBoxStyle37.ButtonBackColor = null;
            exComboBoxStyle37.ButtonBorderColor = null;
            exComboBoxStyle37.ButtonRenderFirst = null;
            exComboBoxStyle37.ForeColor = null;
            dataGridViewExComboBoxColumn8.StyleDisabled = exComboBoxStyle37;
            exComboBoxStyle38.ArrowColor = null;
            exComboBoxStyle38.BackColor = null;
            exComboBoxStyle38.BorderColor = null;
            exComboBoxStyle38.ButtonBackColor = null;
            exComboBoxStyle38.ButtonBorderColor = null;
            exComboBoxStyle38.ButtonRenderFirst = null;
            exComboBoxStyle38.ForeColor = null;
            dataGridViewExComboBoxColumn8.StyleHighlight = exComboBoxStyle38;
            exComboBoxStyle39.ArrowColor = null;
            exComboBoxStyle39.BackColor = null;
            exComboBoxStyle39.BorderColor = null;
            exComboBoxStyle39.ButtonBackColor = null;
            exComboBoxStyle39.ButtonBorderColor = Color.White;
            exComboBoxStyle39.ButtonRenderFirst = true;
            exComboBoxStyle39.ForeColor = null;
            dataGridViewExComboBoxColumn8.StyleNormal = exComboBoxStyle39;
            exComboBoxStyle40.ArrowColor = null;
            exComboBoxStyle40.BackColor = null;
            exComboBoxStyle40.BorderColor = null;
            exComboBoxStyle40.ButtonBackColor = null;
            exComboBoxStyle40.ButtonBorderColor = null;
            exComboBoxStyle40.ButtonRenderFirst = null;
            exComboBoxStyle40.ForeColor = null;
            dataGridViewExComboBoxColumn8.StyleSelected = exComboBoxStyle40;
            dataGridViewExComboBoxColumn8.ValueMember = "This";
            // 
            // dataGridViewComboBoxColumn1
            // 
            dataGridViewComboBoxColumn1.DataPropertyName = "Kolaj";
            resources.ApplyResources(dataGridViewComboBoxColumn1, "dataGridViewComboBoxColumn1");
            dataGridViewComboBoxColumn1.Name = "dataGridViewComboBoxColumn1";
            // 
            // dataGridViewComboBoxColumn2
            // 
            dataGridViewComboBoxColumn2.DataPropertyName = "Dopravca";
            resources.ApplyResources(dataGridViewComboBoxColumn2, "dataGridViewComboBoxColumn2");
            dataGridViewComboBoxColumn2.Name = "dataGridViewComboBoxColumn2";
            // 
            // dataGridViewComboBoxColumn3
            // 
            dataGridViewComboBoxColumn3.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewComboBoxColumn3.DataPropertyName = "Kolaj";
            resources.ApplyResources(dataGridViewComboBoxColumn3, "dataGridViewComboBoxColumn3");
            dataGridViewComboBoxColumn3.Name = "dataGridViewComboBoxColumn3";
            // 
            // dataGridViewComboBoxColumn4
            // 
            dataGridViewComboBoxColumn4.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewComboBoxColumn4.DataPropertyName = "Dopravca";
            resources.ApplyResources(dataGridViewComboBoxColumn4, "dataGridViewComboBoxColumn4");
            dataGridViewComboBoxColumn4.Name = "dataGridViewComboBoxColumn4";
            // 
            // dataGridViewComboBoxColumn5
            // 
            dataGridViewComboBoxColumn5.DataPropertyName = "Kolaj";
            resources.ApplyResources(dataGridViewComboBoxColumn5, "dataGridViewComboBoxColumn5");
            dataGridViewComboBoxColumn5.Name = "dataGridViewComboBoxColumn5";
            // 
            // dataGridViewComboBoxColumn6
            // 
            dataGridViewComboBoxColumn6.DataPropertyName = "Dopravca";
            resources.ApplyResources(dataGridViewComboBoxColumn6, "dataGridViewComboBoxColumn6");
            dataGridViewComboBoxColumn6.Name = "dataGridViewComboBoxColumn6";
            // 
            // dataGridViewComboBoxColumn7
            // 
            dataGridViewComboBoxColumn7.DataPropertyName = "Kolaj";
            resources.ApplyResources(dataGridViewComboBoxColumn7, "dataGridViewComboBoxColumn7");
            dataGridViewComboBoxColumn7.Name = "dataGridViewComboBoxColumn7";
            // 
            // dataGridViewComboBoxColumn8
            // 
            dataGridViewComboBoxColumn8.DataPropertyName = "Dopravca";
            resources.ApplyResources(dataGridViewComboBoxColumn8, "dataGridViewComboBoxColumn8");
            dataGridViewComboBoxColumn8.Name = "dataGridViewComboBoxColumn8";
            // 
            // dataGridViewComboBoxColumn9
            // 
            dataGridViewComboBoxColumn9.DataPropertyName = "Kolaj";
            resources.ApplyResources(dataGridViewComboBoxColumn9, "dataGridViewComboBoxColumn9");
            dataGridViewComboBoxColumn9.Name = "dataGridViewComboBoxColumn9";
            // 
            // dataGridViewComboBoxColumn10
            // 
            dataGridViewComboBoxColumn10.DataPropertyName = "Dopravca";
            resources.ApplyResources(dataGridViewComboBoxColumn10, "dataGridViewComboBoxColumn10");
            dataGridViewComboBoxColumn10.Name = "dataGridViewComboBoxColumn10";
            // 
            // dataGridViewExComboBoxColumn9
            // 
            dataGridViewExComboBoxColumn9.DataPropertyName = "Track";
            dataGridViewExComboBoxColumn9.DropDownSelectedBackColor = SystemColors.Highlight;
            resources.ApplyResources(dataGridViewExComboBoxColumn9, "dataGridViewExComboBoxColumn9");
            dataGridViewExComboBoxColumn9.Name = "dataGridViewExComboBoxColumn9";
            exComboBoxStyle41.ArrowColor = null;
            exComboBoxStyle41.BackColor = null;
            exComboBoxStyle41.BorderColor = null;
            exComboBoxStyle41.ButtonBackColor = null;
            exComboBoxStyle41.ButtonBorderColor = null;
            exComboBoxStyle41.ButtonRenderFirst = null;
            exComboBoxStyle41.ForeColor = null;
            dataGridViewExComboBoxColumn9.StyleDisabled = exComboBoxStyle41;
            exComboBoxStyle42.ArrowColor = null;
            exComboBoxStyle42.BackColor = null;
            exComboBoxStyle42.BorderColor = null;
            exComboBoxStyle42.ButtonBackColor = null;
            exComboBoxStyle42.ButtonBorderColor = null;
            exComboBoxStyle42.ButtonRenderFirst = null;
            exComboBoxStyle42.ForeColor = null;
            dataGridViewExComboBoxColumn9.StyleHighlight = exComboBoxStyle42;
            exComboBoxStyle43.ArrowColor = null;
            exComboBoxStyle43.BackColor = null;
            exComboBoxStyle43.BorderColor = null;
            exComboBoxStyle43.ButtonBackColor = null;
            exComboBoxStyle43.ButtonBorderColor = Color.White;
            exComboBoxStyle43.ButtonRenderFirst = true;
            exComboBoxStyle43.ForeColor = null;
            dataGridViewExComboBoxColumn9.StyleNormal = exComboBoxStyle43;
            exComboBoxStyle44.ArrowColor = null;
            exComboBoxStyle44.BackColor = null;
            exComboBoxStyle44.BorderColor = null;
            exComboBoxStyle44.ButtonBackColor = null;
            exComboBoxStyle44.ButtonBorderColor = null;
            exComboBoxStyle44.ButtonRenderFirst = null;
            exComboBoxStyle44.ForeColor = null;
            dataGridViewExComboBoxColumn9.StyleSelected = exComboBoxStyle44;
            // 
            // dataGridViewExComboBoxColumn10
            // 
            dataGridViewExComboBoxColumn10.DataPropertyName = "Operator";
            dataGridViewExComboBoxColumn10.DropDownSelectedBackColor = SystemColors.Highlight;
            resources.ApplyResources(dataGridViewExComboBoxColumn10, "dataGridViewExComboBoxColumn10");
            dataGridViewExComboBoxColumn10.Name = "dataGridViewExComboBoxColumn10";
            exComboBoxStyle45.ArrowColor = null;
            exComboBoxStyle45.BackColor = null;
            exComboBoxStyle45.BorderColor = null;
            exComboBoxStyle45.ButtonBackColor = null;
            exComboBoxStyle45.ButtonBorderColor = null;
            exComboBoxStyle45.ButtonRenderFirst = null;
            exComboBoxStyle45.ForeColor = null;
            dataGridViewExComboBoxColumn10.StyleDisabled = exComboBoxStyle45;
            exComboBoxStyle46.ArrowColor = null;
            exComboBoxStyle46.BackColor = null;
            exComboBoxStyle46.BorderColor = null;
            exComboBoxStyle46.ButtonBackColor = null;
            exComboBoxStyle46.ButtonBorderColor = null;
            exComboBoxStyle46.ButtonRenderFirst = null;
            exComboBoxStyle46.ForeColor = null;
            dataGridViewExComboBoxColumn10.StyleHighlight = exComboBoxStyle46;
            exComboBoxStyle47.ArrowColor = null;
            exComboBoxStyle47.BackColor = null;
            exComboBoxStyle47.BorderColor = null;
            exComboBoxStyle47.ButtonBackColor = null;
            exComboBoxStyle47.ButtonBorderColor = Color.White;
            exComboBoxStyle47.ButtonRenderFirst = true;
            exComboBoxStyle47.ForeColor = null;
            dataGridViewExComboBoxColumn10.StyleNormal = exComboBoxStyle47;
            exComboBoxStyle48.ArrowColor = null;
            exComboBoxStyle48.BackColor = null;
            exComboBoxStyle48.BorderColor = null;
            exComboBoxStyle48.ButtonBackColor = null;
            exComboBoxStyle48.ButtonBorderColor = null;
            exComboBoxStyle48.ButtonRenderFirst = null;
            exComboBoxStyle48.ForeColor = null;
            dataGridViewExComboBoxColumn10.StyleSelected = exComboBoxStyle48;
            // 
            // dataGridViewExComboBoxColumn11
            // 
            dataGridViewExComboBoxColumn11.DataPropertyName = "Track";
            dataGridViewExComboBoxColumn11.DropDownSelectedBackColor = SystemColors.Highlight;
            resources.ApplyResources(dataGridViewExComboBoxColumn11, "dataGridViewExComboBoxColumn11");
            dataGridViewExComboBoxColumn11.Name = "dataGridViewExComboBoxColumn11";
            exComboBoxStyle49.ArrowColor = null;
            exComboBoxStyle49.BackColor = null;
            exComboBoxStyle49.BorderColor = null;
            exComboBoxStyle49.ButtonBackColor = null;
            exComboBoxStyle49.ButtonBorderColor = null;
            exComboBoxStyle49.ButtonRenderFirst = null;
            exComboBoxStyle49.ForeColor = null;
            dataGridViewExComboBoxColumn11.StyleDisabled = exComboBoxStyle49;
            exComboBoxStyle50.ArrowColor = null;
            exComboBoxStyle50.BackColor = null;
            exComboBoxStyle50.BorderColor = null;
            exComboBoxStyle50.ButtonBackColor = null;
            exComboBoxStyle50.ButtonBorderColor = null;
            exComboBoxStyle50.ButtonRenderFirst = null;
            exComboBoxStyle50.ForeColor = null;
            dataGridViewExComboBoxColumn11.StyleHighlight = exComboBoxStyle50;
            exComboBoxStyle51.ArrowColor = null;
            exComboBoxStyle51.BackColor = null;
            exComboBoxStyle51.BorderColor = null;
            exComboBoxStyle51.ButtonBackColor = null;
            exComboBoxStyle51.ButtonBorderColor = Color.White;
            exComboBoxStyle51.ButtonRenderFirst = true;
            exComboBoxStyle51.ForeColor = null;
            dataGridViewExComboBoxColumn11.StyleNormal = exComboBoxStyle51;
            exComboBoxStyle52.ArrowColor = null;
            exComboBoxStyle52.BackColor = null;
            exComboBoxStyle52.BorderColor = null;
            exComboBoxStyle52.ButtonBackColor = null;
            exComboBoxStyle52.ButtonBorderColor = null;
            exComboBoxStyle52.ButtonRenderFirst = null;
            exComboBoxStyle52.ForeColor = null;
            dataGridViewExComboBoxColumn11.StyleSelected = exComboBoxStyle52;
            // 
            // dataGridViewExComboBoxColumn12
            // 
            dataGridViewExComboBoxColumn12.DataPropertyName = "Operator";
            dataGridViewExComboBoxColumn12.DropDownSelectedBackColor = SystemColors.Highlight;
            resources.ApplyResources(dataGridViewExComboBoxColumn12, "dataGridViewExComboBoxColumn12");
            dataGridViewExComboBoxColumn12.Name = "dataGridViewExComboBoxColumn12";
            exComboBoxStyle53.ArrowColor = null;
            exComboBoxStyle53.BackColor = null;
            exComboBoxStyle53.BorderColor = null;
            exComboBoxStyle53.ButtonBackColor = null;
            exComboBoxStyle53.ButtonBorderColor = null;
            exComboBoxStyle53.ButtonRenderFirst = null;
            exComboBoxStyle53.ForeColor = null;
            dataGridViewExComboBoxColumn12.StyleDisabled = exComboBoxStyle53;
            exComboBoxStyle54.ArrowColor = null;
            exComboBoxStyle54.BackColor = null;
            exComboBoxStyle54.BorderColor = null;
            exComboBoxStyle54.ButtonBackColor = null;
            exComboBoxStyle54.ButtonBorderColor = null;
            exComboBoxStyle54.ButtonRenderFirst = null;
            exComboBoxStyle54.ForeColor = null;
            dataGridViewExComboBoxColumn12.StyleHighlight = exComboBoxStyle54;
            exComboBoxStyle55.ArrowColor = null;
            exComboBoxStyle55.BackColor = null;
            exComboBoxStyle55.BorderColor = null;
            exComboBoxStyle55.ButtonBackColor = null;
            exComboBoxStyle55.ButtonBorderColor = Color.White;
            exComboBoxStyle55.ButtonRenderFirst = true;
            exComboBoxStyle55.ForeColor = null;
            dataGridViewExComboBoxColumn12.StyleNormal = exComboBoxStyle55;
            exComboBoxStyle56.ArrowColor = null;
            exComboBoxStyle56.BackColor = null;
            exComboBoxStyle56.BorderColor = null;
            exComboBoxStyle56.ButtonBackColor = null;
            exComboBoxStyle56.ButtonBorderColor = null;
            exComboBoxStyle56.ButtonRenderFirst = null;
            exComboBoxStyle56.ForeColor = null;
            dataGridViewExComboBoxColumn12.StyleSelected = exComboBoxStyle56;
            // 
            // dataGridViewExComboBoxColumn13
            // 
            dataGridViewExComboBoxColumn13.DataPropertyName = "Track";
            dataGridViewExComboBoxColumn13.DropDownSelectedBackColor = SystemColors.Highlight;
            resources.ApplyResources(dataGridViewExComboBoxColumn13, "dataGridViewExComboBoxColumn13");
            dataGridViewExComboBoxColumn13.Name = "dataGridViewExComboBoxColumn13";
            exComboBoxStyle57.ArrowColor = null;
            exComboBoxStyle57.BackColor = null;
            exComboBoxStyle57.BorderColor = null;
            exComboBoxStyle57.ButtonBackColor = null;
            exComboBoxStyle57.ButtonBorderColor = null;
            exComboBoxStyle57.ButtonRenderFirst = null;
            exComboBoxStyle57.ForeColor = null;
            dataGridViewExComboBoxColumn13.StyleDisabled = exComboBoxStyle57;
            exComboBoxStyle58.ArrowColor = null;
            exComboBoxStyle58.BackColor = null;
            exComboBoxStyle58.BorderColor = null;
            exComboBoxStyle58.ButtonBackColor = null;
            exComboBoxStyle58.ButtonBorderColor = null;
            exComboBoxStyle58.ButtonRenderFirst = null;
            exComboBoxStyle58.ForeColor = null;
            dataGridViewExComboBoxColumn13.StyleHighlight = exComboBoxStyle58;
            exComboBoxStyle59.ArrowColor = null;
            exComboBoxStyle59.BackColor = null;
            exComboBoxStyle59.BorderColor = null;
            exComboBoxStyle59.ButtonBackColor = null;
            exComboBoxStyle59.ButtonBorderColor = Color.White;
            exComboBoxStyle59.ButtonRenderFirst = true;
            exComboBoxStyle59.ForeColor = null;
            dataGridViewExComboBoxColumn13.StyleNormal = exComboBoxStyle59;
            exComboBoxStyle60.ArrowColor = null;
            exComboBoxStyle60.BackColor = null;
            exComboBoxStyle60.BorderColor = null;
            exComboBoxStyle60.ButtonBackColor = null;
            exComboBoxStyle60.ButtonBorderColor = null;
            exComboBoxStyle60.ButtonRenderFirst = null;
            exComboBoxStyle60.ForeColor = null;
            dataGridViewExComboBoxColumn13.StyleSelected = exComboBoxStyle60;
            // 
            // dataGridViewExComboBoxColumn14
            // 
            dataGridViewExComboBoxColumn14.DataPropertyName = "Operator";
            dataGridViewExComboBoxColumn14.DropDownSelectedBackColor = SystemColors.Highlight;
            resources.ApplyResources(dataGridViewExComboBoxColumn14, "dataGridViewExComboBoxColumn14");
            dataGridViewExComboBoxColumn14.Name = "dataGridViewExComboBoxColumn14";
            exComboBoxStyle61.ArrowColor = null;
            exComboBoxStyle61.BackColor = null;
            exComboBoxStyle61.BorderColor = null;
            exComboBoxStyle61.ButtonBackColor = null;
            exComboBoxStyle61.ButtonBorderColor = null;
            exComboBoxStyle61.ButtonRenderFirst = null;
            exComboBoxStyle61.ForeColor = null;
            dataGridViewExComboBoxColumn14.StyleDisabled = exComboBoxStyle61;
            exComboBoxStyle62.ArrowColor = null;
            exComboBoxStyle62.BackColor = null;
            exComboBoxStyle62.BorderColor = null;
            exComboBoxStyle62.ButtonBackColor = null;
            exComboBoxStyle62.ButtonBorderColor = null;
            exComboBoxStyle62.ButtonRenderFirst = null;
            exComboBoxStyle62.ForeColor = null;
            dataGridViewExComboBoxColumn14.StyleHighlight = exComboBoxStyle62;
            exComboBoxStyle63.ArrowColor = null;
            exComboBoxStyle63.BackColor = null;
            exComboBoxStyle63.BorderColor = null;
            exComboBoxStyle63.ButtonBackColor = null;
            exComboBoxStyle63.ButtonBorderColor = Color.White;
            exComboBoxStyle63.ButtonRenderFirst = true;
            exComboBoxStyle63.ForeColor = null;
            dataGridViewExComboBoxColumn14.StyleNormal = exComboBoxStyle63;
            exComboBoxStyle64.ArrowColor = null;
            exComboBoxStyle64.BackColor = null;
            exComboBoxStyle64.BorderColor = null;
            exComboBoxStyle64.ButtonBackColor = null;
            exComboBoxStyle64.ButtonBorderColor = null;
            exComboBoxStyle64.ButtonRenderFirst = null;
            exComboBoxStyle64.ForeColor = null;
            dataGridViewExComboBoxColumn14.StyleSelected = exComboBoxStyle64;
            // 
            // dataGridViewExComboBoxColumn15
            // 
            dataGridViewExComboBoxColumn15.DataPropertyName = "Track";
            dataGridViewExComboBoxColumn15.DropDownSelectedBackColor = SystemColors.Highlight;
            resources.ApplyResources(dataGridViewExComboBoxColumn15, "dataGridViewExComboBoxColumn15");
            dataGridViewExComboBoxColumn15.Name = "dataGridViewExComboBoxColumn15";
            exComboBoxStyle65.ArrowColor = null;
            exComboBoxStyle65.BackColor = null;
            exComboBoxStyle65.BorderColor = null;
            exComboBoxStyle65.ButtonBackColor = null;
            exComboBoxStyle65.ButtonBorderColor = null;
            exComboBoxStyle65.ButtonRenderFirst = null;
            exComboBoxStyle65.ForeColor = null;
            dataGridViewExComboBoxColumn15.StyleDisabled = exComboBoxStyle65;
            exComboBoxStyle66.ArrowColor = null;
            exComboBoxStyle66.BackColor = null;
            exComboBoxStyle66.BorderColor = null;
            exComboBoxStyle66.ButtonBackColor = null;
            exComboBoxStyle66.ButtonBorderColor = null;
            exComboBoxStyle66.ButtonRenderFirst = null;
            exComboBoxStyle66.ForeColor = null;
            dataGridViewExComboBoxColumn15.StyleHighlight = exComboBoxStyle66;
            exComboBoxStyle67.ArrowColor = null;
            exComboBoxStyle67.BackColor = null;
            exComboBoxStyle67.BorderColor = null;
            exComboBoxStyle67.ButtonBackColor = null;
            exComboBoxStyle67.ButtonBorderColor = Color.White;
            exComboBoxStyle67.ButtonRenderFirst = true;
            exComboBoxStyle67.ForeColor = null;
            dataGridViewExComboBoxColumn15.StyleNormal = exComboBoxStyle67;
            exComboBoxStyle68.ArrowColor = null;
            exComboBoxStyle68.BackColor = null;
            exComboBoxStyle68.BorderColor = null;
            exComboBoxStyle68.ButtonBackColor = null;
            exComboBoxStyle68.ButtonBorderColor = null;
            exComboBoxStyle68.ButtonRenderFirst = null;
            exComboBoxStyle68.ForeColor = null;
            dataGridViewExComboBoxColumn15.StyleSelected = exComboBoxStyle68;
            // 
            // dataGridViewExComboBoxColumn16
            // 
            dataGridViewExComboBoxColumn16.DataPropertyName = "Operator";
            dataGridViewExComboBoxColumn16.DropDownSelectedBackColor = SystemColors.Highlight;
            resources.ApplyResources(dataGridViewExComboBoxColumn16, "dataGridViewExComboBoxColumn16");
            dataGridViewExComboBoxColumn16.Name = "dataGridViewExComboBoxColumn16";
            exComboBoxStyle69.ArrowColor = null;
            exComboBoxStyle69.BackColor = null;
            exComboBoxStyle69.BorderColor = null;
            exComboBoxStyle69.ButtonBackColor = null;
            exComboBoxStyle69.ButtonBorderColor = null;
            exComboBoxStyle69.ButtonRenderFirst = null;
            exComboBoxStyle69.ForeColor = null;
            dataGridViewExComboBoxColumn16.StyleDisabled = exComboBoxStyle69;
            exComboBoxStyle70.ArrowColor = null;
            exComboBoxStyle70.BackColor = null;
            exComboBoxStyle70.BorderColor = null;
            exComboBoxStyle70.ButtonBackColor = null;
            exComboBoxStyle70.ButtonBorderColor = null;
            exComboBoxStyle70.ButtonRenderFirst = null;
            exComboBoxStyle70.ForeColor = null;
            dataGridViewExComboBoxColumn16.StyleHighlight = exComboBoxStyle70;
            exComboBoxStyle71.ArrowColor = null;
            exComboBoxStyle71.BackColor = null;
            exComboBoxStyle71.BorderColor = null;
            exComboBoxStyle71.ButtonBackColor = null;
            exComboBoxStyle71.ButtonBorderColor = Color.White;
            exComboBoxStyle71.ButtonRenderFirst = true;
            exComboBoxStyle71.ForeColor = null;
            dataGridViewExComboBoxColumn16.StyleNormal = exComboBoxStyle71;
            exComboBoxStyle72.ArrowColor = null;
            exComboBoxStyle72.BackColor = null;
            exComboBoxStyle72.BorderColor = null;
            exComboBoxStyle72.ButtonBackColor = null;
            exComboBoxStyle72.ButtonBorderColor = null;
            exComboBoxStyle72.ButtonRenderFirst = null;
            exComboBoxStyle72.ForeColor = null;
            dataGridViewExComboBoxColumn16.StyleSelected = exComboBoxStyle72;
            // 
            // FMain
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelMain);
            Controls.Add(toolMenu);
            Controls.Add(titleBar);
            Controls.Add(statusStrip);
            MainMenuStrip = mainMenu;
            Name = "FMain";
            WindowState = FormWindowState.Maximized;
            FormClosing += MainForm_FormClosing;
            Load += FMain_Load;
            titleBar.ResumeLayout(false);
            titleBar.PerformLayout();
            mainMenu.ResumeLayout(false);
            mainMenu.PerformLayout();
            toolMenu.ResumeLayout(false);
            toolMenu.PerformLayout();
            ((ISupportInitialize)dgvTrains).EndInit();
            ((ISupportInitialize)trackBindingSource).EndInit();
            ((ISupportInitialize)operatorBindingSource).EndInit();
            ((ISupportInitialize)vlakBindingSource).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            panelMain.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }
        private ExTitleBar titleBar;
        private MenuStrip mainMenu;
        private ToolStripMenuItem tsmiNastavenia;
        private IconToolStripMenuItem tsmiNew;
        private IconToolStripMenuItem tsmiOpen;
        private IconToolStripMenuItem tsmiInformation;
        private ToolStripMenuItem tsmiStanica;
        private ToolStrip toolMenu;
        private IconToolStripButton tsbAddGVD;
        private ToolStripMenuItem tsmiSubor;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripSeparator toolStripSeparator6;
        private IconToolStripMenuItem tsmiSave;
        private ToolStripMenuItem tsmiUpravit;
        private ToolStripMenuItem tsmiView;
        private IconToolStripMenuItem tsmiViewAnalysis;
        private IconToolStripMenuItem tsmiViewCompare;
        private ToolStripSeparator tssView1;
        private ToolStripMenuItem tsmiResetLayout;
        private IconToolStripMenuItem tsmiUndo;
        private IconToolStripMenuItem tsmiRedo;
        private ToolStripSeparator toolStripSeparator20;
        private IconToolStripSplitButton tssbUndo;
        private IconToolStripSplitButton tssbRedo;
        private ToolStripSeparator toolStripSeparator21;
        private IconToolStripMenuItem tsmiDuplikovat;
        private IconToolStripMenuItem tsmiVlastnostiStanice;

        #endregion
        private IconToolStripButton tsbSave;
        private IconToolStripButton tsbOpen;
        private ToolStripSeparator toolStripSeparator10;
        private IconToolStripButton tsbGlobalSettings;
        private IconToolStripButton tsbStanica;
        private ToolStripSeparator toolStripSeparator11;
        private IconToolStripButton tsbInformation;
        private ToolStripSeparator toolStripSeparator12;
        private ExToolStripComboBox tscbStanica;
        private ExToolStripComboBox tscbObdobie;
        private ToolStripSeparator toolStripSeparator13;
        private ToolStripLabel toolStripLabel1;
        private ToolStripLabel toolStripLabel2;
        private IconToolStripMenuItem tsmiRecent;
        private IconToolStripMenuItem tsmiGlobalSettings;
        private DataGridView dgvTrains;
        private IconToolStripMenuItem tsmimAddTrain;
        private IconToolStripMenuItem tsmimEditTrain;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripSeparator toolStripSeparator2;
        private IconToolStripMenuItem tsmiDeleteTrain;
        private IconToolStripButton tsbAddTrain;
        private IconToolStripButton tsbEditTrain;
        private IconToolStripButton tsbDeleteTrain;
        private IconToolStripButton tsbCopyTrain;
        private IconToolStripButton tsbAppSettings;
        private BindingSource vlakBindingSource;
        private BindingSource trackBindingSource;
        private BindingSource operatorBindingSource;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewComboBoxColumn dataGridViewComboBoxColumn1;
        private DataGridViewComboBoxColumn dataGridViewComboBoxColumn2;
        private IconToolStripSplitButton tssbRecentDirs;
        private ToolStripMenuItem tsmiChangelog;
        private ToolStripMenuItem tsmiCheckUpdates;
        private ToolStripMenuItem tsmiShowLogs;
        private ToolStripMenuItem tsmiReportBug;
        private ToolStripMenuItem tsmiSuggestFeature;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewComboBoxColumn dataGridViewComboBoxColumn3;
        private DataGridViewComboBoxColumn dataGridViewComboBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private DataGridViewComboBoxColumn dataGridViewComboBoxColumn5;
        private DataGridViewComboBoxColumn dataGridViewComboBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private DataGridViewComboBoxColumn dataGridViewComboBoxColumn7;
        private DataGridViewComboBoxColumn dataGridViewComboBoxColumn8;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;
        private DataGridViewComboBoxColumn dataGridViewComboBoxColumn9;
        private DataGridViewComboBoxColumn dataGridViewComboBoxColumn10;
        private ToolStripSeparator toolStripSeparator4;
        private IconToolStripMenuItem tsmiImport;
        private IconToolStripSplitButton tsbImport;
        private IconToolStripMenuItem tsmiAppSettings;
        private ToolStripSeparator toolStripSeparator5;
        private ToolStripMenuItem tsmiImportData;
        private ToolStripMenuItem tsmiImportGVD;
        private IconToolStripMenuItem tsmiExport;
        private ToolStripMenuItem tsmiExportIniss2;
        private IconToolStripMenuItem tsmiExportTrains;
        private IconToolStripMenuItem tsmiPrintTrains;
        private ToolStripMenuItem tsmimImportData;
        private ToolStripMenuItem tsmimImportGVD;
        private ToolStripMenuItem tsmiImportELIS;
        private ToolStripMenuItem tsmimImportELIS;
        private OpenFileDialog dOpenELIS;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel tsslTrainCountWithVariants;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel tsslTrainCount;
        private ToolStripStatusLabel tsslSelTrainName;
        private ToolStripStatusLabel tsslSelTrainVariants;
        private ToolStripSeparator toolStripSeparator7;
        private IconToolStripSplitButton tssbStartINISS;
        private IconToolStripMenuItem tsmiStartupSettings;
        private ToolStripSeparator toolStripSeparator8;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn13;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn14;
        private DataGridViewExComboBoxColumn dataGridViewExComboBoxColumn1;
        private DataGridViewExComboBoxColumn dataGridViewExComboBoxColumn2;
        private IconToolStripButton tsbKillINISS;
        private ToolStripMenuItem tsmiRun;
        private IconToolStripMenuItem tsmimStartupSettings;
        private ToolStripMenuItem tsmimInissSettings;
        private ToolStripSeparator toolStripSeparator9;
        private IconToolStripMenuItem tsmimStartINISS;
        private ToolStripSeparator toolStripSeparator14;
        private IconToolStripMenuItem tsmimKillINISS;
        private ToolStripMenuItem tsmiGrafikon;
        private ToolStripMenuItem tsmiJazykyHlaseni;
        private ToolStripMenuItem tsmiDopravcovia;
        private ToolStripMenuItem tsmiPlatforms;
        private ToolStripMenuItem tsmiKolaje;
        private ToolStripMenuItem tsmiTPhysical;
        private ToolStripMenuItem tsmiTLogical;
        private ToolStripMenuItem tsmiStanice;
        private ToolStripSeparator toolStripSeparator16;
        private ToolStripSeparator toolStripSeparator15;
        private ToolStripMenuItem tsmiTCatalog;
        private ToolStripMenuItem tsmiTabTab;
        private ToolStripMenuItem tsmiTTexts;
        private ToolStripMenuItem tsmiTFonts;
        private ToolStripMenuItem tsmiGrafikony;
        private ToolStripMenuItem tsmiLanguages;
        private ToolStripMenuItem tsmiMeskania;
        private ToolStripMenuItem tsmiTypyVlakov;
        private ToolStripMenuItem tsmiAudio;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn15;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn16;
        private DataGridViewExComboBoxColumn dataGridViewExComboBoxColumn3;
        private DataGridViewExComboBoxColumn dataGridViewExComboBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn17;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn18;
        private DataGridViewExComboBoxColumn dataGridViewExComboBoxColumn5;
        private DataGridViewExComboBoxColumn dataGridViewExComboBoxColumn6;
        private IconToolStripButton tsbRestartINISS;
        private IconToolStripMenuItem tsmimRestartINISS;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn19;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn20;
        private DataGridViewExComboBoxColumn dataGridViewExComboBoxColumn7;
        private DataGridViewExComboBoxColumn dataGridViewExComboBoxColumn8;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn21;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn22;
        private DataGridViewExComboBoxColumn dataGridViewExComboBoxColumn9;
        private DataGridViewExComboBoxColumn dataGridViewExComboBoxColumn10;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn23;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn24;
        private DataGridViewExComboBoxColumn dataGridViewExComboBoxColumn11;
        private DataGridViewExComboBoxColumn dataGridViewExComboBoxColumn12;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn25;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn26;
        private DataGridViewExComboBoxColumn dataGridViewExComboBoxColumn13;
        private DataGridViewExComboBoxColumn dataGridViewExComboBoxColumn14;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn27;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn28;
        private DataGridViewExComboBoxColumn dataGridViewExComboBoxColumn15;
        private DataGridViewExComboBoxColumn dataGridViewExComboBoxColumn16;
        private DataGridViewTextBoxColumn cisloDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn typDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn LinkaPrichod;
        private DataGridViewImageColumn smerovanieDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn prichodDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn odchodDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn dgvcVychodziaStanica;
        private DataGridViewTextBoxColumn dgvcKonecnaStanica;
        private DataGridViewTextBoxColumn DatumoveObmedzenieText;
        private DataGridViewTextBoxColumn LinkaOdchod;
        private DataGridViewExComboBoxColumn Kolaj;
        private DataGridViewExComboBoxColumn Dopravca;
        private DataGridViewButtonColumn Ostatne;
        private ToolStripSeparator toolStripSeparator17;
        private IconToolStripMenuItem tsmiTabTabEditor;
        private ToolStripSeparator toolStripSeparator18;
        private IconToolStripMenuItem tsmiAnalyze;
        private IconToolStripMenuItem tsmiCompare;
        private IconToolStripButton tsbShutdownINISS;
        private IconToolStripMenuItem tsmimShutdownINISS;
        private ToolStripMenuItem tsmiTools;
        private IconToolStripMenuItem tsmiDatObm;
        private IconToolStripMenuItem tsmiStateDgm;
        private ToolStripSeparator toolStripSeparator19;
        private IconToolStripButton tsbDatObm;
        private Panel panelMain;
    }
}

