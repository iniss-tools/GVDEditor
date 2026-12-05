using System.Data;
using GVDEditor.Domain.Entities;
using GVDEditor.Domain.Exchange;
using GVDEditor.Properties;
using GVDEditor.UI.Settings;
using ToolsCore.Iniss.Tools;
using TableFileReader = ToolsCore.Iniss.Tools.TableFileReader;
using ToolsCore.Tools;

namespace GVDEditor.UI.Import;

/// <summary>
/// Dialog - Import dát zo súborov resp. schránky.
/// </summary>
internal partial class FImportData : Form
{
    /// <summary>
    /// Kontext editora - nastavenia programu, instalacia INISS a otvoreny grafikon.
    /// </summary>
    private readonly EditorContext _ctx;

    private readonly GVDInfo _gvd;
    private DataTable? _dataTable;
    private object?[]? _firstRow;

    private List<ImportTrainColumnType> _selectedColumnTypes = [];

    // naposledy nacitany CSV subor - pri zmene kodovania sa nacita znova
    private string? _lastCsvPath;

    /// <summary>
    /// Naimportovane vlaky; do grafikonu ich prida hlavne okno.
    /// </summary>
    public List<Train> ImportedTrains { get; private set; } = [];

    /// <summary>
    /// Ci sa maju existujuce vlaky pred pridanim naimportovanych odstranit.
    /// </summary>
    public bool ReplaceTrains { get; private set; }


    /// <summary>
    /// Vytvori novy formular typu <see cref="FGlobalSettings"/>.
    /// </summary>
    /// <param name="gvd">aktulne vybrany grafikon.</param>
    public FImportData(EditorContext context, GVDInfo gvd)
    {
        _ctx = context;
        InitializeComponent();
        this.ApplyThemeAndFonts();

        _gvd = gvd;
        cbDataType.SelectedIndex = 0;
        cbEncoding.SelectedIndex = 0;

        // predvolene doplnit - nahradenie by zmazalo vsetky vlaky grafikonu
        rbAppend.Checked = true;
    }

    private void bImport_Click(object sender, EventArgs e)
    {
        if (_dataTable == null || _dataTable.Rows.Count == 0 || _dataTable.Columns.Count == 0)
        {
            Utils.ShowError(Resources.FImportData_Nie_sú_zadané_údaje_pre_import);
            DialogResult = DialogResult.None;
            return;
        }

        var required = ImportTrainColumnType.GetRequiredValues();
        if (!_selectedColumnTypes.ContainsAllItems(required))
        {
            var text = new StringBuilder(
                Resources.Import_RequiredColumns);
            for (var i = 0; i < required.Count; i++)
                if (i == required.Count - 1)
                    text.Append(required[i] + ".");
                else
                    text.Append(required[i] + ",\r\n");

            Utils.ShowError(text.ToString());
            DialogResult = DialogResult.None;
            return;
        }

        try
        {
            var rows = _dataTable.Rows.Cast<DataRow>()
                .Select(row => (IReadOnlyList<string>)row.ItemArray.Select(value => value?.ToString() ?? "").ToList())
                .ToList();
            ImportedTrains = TrainTableReader.Read(_selectedColumnTypes, rows, TrainTableContext.From(_ctx, _gvd));
        }
        catch (Exception ex) when (ErrorReport.CatchErrors)
        {
            ErrorReport.Show(ex, this);
            DialogResult = DialogResult.None;
            return;
        }

        ReplaceTrains = rbRemoveAndInsert.Checked;
        DialogResult = DialogResult.OK;
    }

    private void bStorno_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
    }

    private void bClipboard_Click(object sender, EventArgs e)
    {
        if (!Clipboard.ContainsText()) return;

        _lastCsvPath = null;
        LoadText(Clipboard.GetText());
    }

    private async void bCSV_Click(object sender, EventArgs e)
    {
        if (await ofDialogCSV.ShowDialogAsync(this) != DialogResult.OK || IsDisposed) return;

        LoadCsv(ofDialogCSV.FileName);
    }

    private void LoadCsv(string path)
    {
        _lastCsvPath = path;
        var encoding = cbEncoding.SelectedIndex == 1 ? Encodings.Win1250 : Encoding.UTF8;
        LoadText(File.ReadAllText(path, encoding));
    }

    private void LoadText(string text)
    {
        var reader = new CsvStringReader(text, rowsep: CsvStringReader.DetectSeparator(text));

        if (reader.RowCount == 0) return;

        SetTable(reader);
    }

    private async void bXLS_Click(object sender, EventArgs e)
    {
        if (await ofDialogXLS.ShowDialogAsync(this) != DialogResult.OK || IsDisposed) return;

        var reader = new XlsReader(ofDialogXLS.FileName);
        _lastCsvPath = null;

        if (reader.RowCount == 0) return;

        SetTable(reader);
    }

    private void cbDataType_SelectedIndexChanged(object sender, EventArgs e)
    {
    }

    private void cbEncoding_SelectedIndexChanged(object sender, EventArgs e)
    {
        // kodovanie sa tyka len CSV suboru - schranka aj XLS uz text maju; subor sa nacita znova
        if (_lastCsvPath != null && File.Exists(_lastCsvPath))
            LoadCsv(_lastCsvPath);
    }

    private void cboxFirstHeader_CheckedChanged(object sender, EventArgs e)
    {
        if (_dataTable != null && _dataTable.Rows.Count != 0)
        {
            if (cboxFirstHeader.Checked)
            {
                _firstRow = _dataTable.Rows[0].ItemArray;
                _selectedColumnTypes.Clear();

                for (var i = 0; i < dgvData.Columns.Count; i++)
                {
                    var type = ImportTrainColumnType.ParseColumnName((string)_firstRow[i]!);
                    dgvData.Columns[i].HeaderText = type.Name;
                    _selectedColumnTypes.Add(type);
                }

                _dataTable.Rows.RemoveAt(0);
            }
            else
            {
                if (_firstRow != null)
                {
                    _selectedColumnTypes.Clear();

                    for (var i = 0; i < _dataTable.Columns.Count; i++)
                    {
                        dgvData.Columns[i].HeaderText = ImportTrainColumnType.None.Name;
                        _selectedColumnTypes.Add(ImportTrainColumnType.None);
                    }

                    var row = _dataTable.NewRow();
                    row.ItemArray = _firstRow;
                    _dataTable.Rows.InsertAt(row, 0);
                }
            }
        }
    }

    private void dgvData_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
    {
        var index = e.ColumnIndex;

        var fcts = new FColumnTypeSelect();
        var result = fcts.ShowDialog();
        if (result == DialogResult.OK)
        {
            var type = fcts.SelectedType;
            _selectedColumnTypes[index] = fcts.SelectedType;

            dgvData.Columns[index].HeaderText = type.Name;
        }
        else if (result == DialogResult.No)
        {
            dgvData.Columns[index].HeaderText = ImportTrainColumnType.None.Name;
            _selectedColumnTypes[index] = ImportTrainColumnType.None;
        }
    }

    private void SetTable(TableFileReader reader)
    {
        _dataTable = new DataTable();
        _selectedColumnTypes = [];

        for (var i = 0; i < reader.ColumnCount; i++)
        {
            var ct = cboxFirstHeader.Checked ? ImportTrainColumnType.ParseColumnName(reader[0, i]) : ImportTrainColumnType.None;

            var dc = new DataColumn { Caption = ct.Name, DefaultValue = "" };

            _selectedColumnTypes.Add(ct);
            _dataTable.Columns.Add(dc);
        }

        for (var i = cboxFirstHeader.Checked ? 1 : 0; i < reader.RowCount; i++)
        {
            var row = _dataTable.NewRow();
            for (var j = 0; j < reader.ColumnCount; j++) row[j] = reader[i, j];
            _dataTable.Rows.Add(row);
        }

        reader.Dispose();

        dgvData.DataSource = null;
        dgvData.DataSource = _dataTable;

        for (var i = 0; i < dgvData.Columns.Count; i++)
        {
            var column = dgvData.Columns[i];
            column.HeaderText = _dataTable.Columns[i].Caption;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            column.AutoSizeMode = i == dgvData.Columns.Count - 1
                ? DataGridViewAutoSizeColumnMode.Fill
                : DataGridViewAutoSizeColumnMode.AllCells;
        }

        for (var i = 0; i < dgvData.Columns.Count; i++)
            if (i != dgvData.Columns.Count - 1)
            {
                var column = dgvData.Columns[i];

                var widthCol = column.Width;
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                column.Width = widthCol;
            }
    }

    private void FImportData_DragDrop(object sender, DragEventArgs e)
    {
        if (e.Data == null) return;

        var files = (string[])e.Data.GetData(DataFormats.FileDrop)!;
        switch (Path.GetExtension(files[0]).ToLowerInvariant())
        {
            case ".xls":
            case ".xlsx":
                var readerXLS = new XlsReader(files[0]);
                _lastCsvPath = null;

                if (readerXLS.RowCount == 0) return;
                SetTable(readerXLS);
                break;
            case ".txt":
            case ".csv":
                LoadCsv(files[0]);
                break;
        }
    }

    private void FImportData_DragEnter(object sender, DragEventArgs e)
    {
        e.Effect = e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.All : DragDropEffects.None;
    }
}