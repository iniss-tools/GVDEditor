namespace GVDEditor.UI.Compare
{
    partial class FCompareSource
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FCompareSource));
            this.cboxSettings = new ExControls.ExCheckBox();
            this.bBrowse = new ExControls.ExButton();
            this.tbFolder = new ExControls.ExTextBox();
            this.rbFolder = new ExControls.ExRadioButton();
            this.cboGrafikon = new ExControls.ExComboBox();
            this.rbGrafikon = new ExControls.ExRadioButton();
            this.rbSaved = new ExControls.ExRadioButton();
            this.lTitle = new System.Windows.Forms.Label();
            this.flpButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.bCancel = new ExControls.ExButton();
            this.bOK = new ExControls.ExButton();
            this.flpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // cboxSettings
            // 
            resources.ApplyResources(this.cboxSettings, "cboxSettings");
            this.cboxSettings.Checked = true;
            this.cboxSettings.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cboxSettings.Name = "cboxSettings";
            // 
            // bBrowse
            // 
            resources.ApplyResources(this.bBrowse, "bBrowse");
            this.bBrowse.Name = "bBrowse";
            this.bBrowse.Click += new System.EventHandler(this.bBrowse_Click);
            // 
            // tbFolder
            // 
            resources.ApplyResources(this.tbFolder, "tbFolder");
            this.tbFolder.Name = "tbFolder";
            // 
            // rbFolder
            // 
            resources.ApplyResources(this.rbFolder, "rbFolder");
            this.rbFolder.Name = "rbFolder";
            this.rbFolder.CheckedChanged += new System.EventHandler(this.Source_CheckedChanged);
            // 
            // cboGrafikon
            // 
            resources.ApplyResources(this.cboGrafikon, "cboGrafikon");
            this.cboGrafikon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGrafikon.FormattingEnabled = true;
            this.cboGrafikon.Name = "cboGrafikon";
            // 
            // rbGrafikon
            // 
            resources.ApplyResources(this.rbGrafikon, "rbGrafikon");
            this.rbGrafikon.Name = "rbGrafikon";
            this.rbGrafikon.CheckedChanged += new System.EventHandler(this.Source_CheckedChanged);
            // 
            // rbSaved
            // 
            resources.ApplyResources(this.rbSaved, "rbSaved");
            this.rbSaved.Checked = true;
            this.rbSaved.TabStop = true;
            this.rbSaved.Name = "rbSaved";
            this.rbSaved.CheckedChanged += new System.EventHandler(this.Source_CheckedChanged);
            // 
            // lTitle
            // 
            resources.ApplyResources(this.lTitle, "lTitle");
            this.lTitle.Name = "lTitle";
            // 
            // flpButtons
            // 
            this.flpButtons.Controls.Add(this.bCancel);
            this.flpButtons.Controls.Add(this.bOK);
            resources.ApplyResources(this.flpButtons, "flpButtons");
            this.flpButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpButtons.Name = "flpButtons";
            // 
            // bCancel
            // 
            resources.ApplyResources(this.bCancel, "bCancel");
            this.bCancel.MinimumSize = new System.Drawing.Size(88, 27);
            this.bCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.bCancel.Name = "bCancel";
            // 
            // bOK
            // 
            resources.ApplyResources(this.bOK, "bOK");
            this.bOK.MinimumSize = new System.Drawing.Size(88, 27);
            this.bOK.Name = "bOK";
            this.bOK.Click += new System.EventHandler(this.bOK_Click);
            // 
            // FCompareSource
            // 
            this.AcceptButton = this.bOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.bCancel;
            this.ClientSize = new System.Drawing.Size(512, 260);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Controls.Add(this.cboxSettings);
            this.Controls.Add(this.bBrowse);
            this.Controls.Add(this.tbFolder);
            this.Controls.Add(this.rbFolder);
            this.Controls.Add(this.cboGrafikon);
            this.Controls.Add(this.rbGrafikon);
            this.Controls.Add(this.rbSaved);
            this.Controls.Add(this.lTitle);
            this.Controls.Add(this.flpButtons);
            this.Name = "FCompareSource";
            resources.ApplyResources(this, "$this");
            this.flpButtons.ResumeLayout(false);
            this.flpButtons.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ExControls.ExCheckBox cboxSettings;
        private ExControls.ExButton bBrowse;
        private ExControls.ExTextBox tbFolder;
        private ExControls.ExRadioButton rbFolder;
        private ExControls.ExComboBox cboGrafikon;
        private ExControls.ExRadioButton rbGrafikon;
        private ExControls.ExRadioButton rbSaved;
        private System.Windows.Forms.Label lTitle;
        private System.Windows.Forms.FlowLayoutPanel flpButtons;
        private ExControls.ExButton bCancel;
        private ExControls.ExButton bOK;
    }
}
