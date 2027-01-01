namespace TechShopWinform;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        titleLabel = new Label();
        tokenBox = new TextBox();
        loginButton = new Button();
        loadButton = new Button();
        addButton = new Button();
        editButton = new Button();
        removeButton = new Button();
        loadingLabel = new Label();
        statusLabel = new Label();
        allLabel = new Label();
        productGrid = new DataGridView();
        topLabel = new Label();
        topGrid = new DataGridView();
        sidePanel = new Panel();
        ((System.ComponentModel.ISupportInitialize)productGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)topGrid).BeginInit();
        SuspendLayout();
        //
        // titleLabel
        //
        titleLabel.Name = "titleLabel";
        titleLabel.Location = new Point(15, 15);
        titleLabel.AutoSize = true;
        titleLabel.Text = "TechShop";
        titleLabel.BackColor = Color.FromArgb(38, 50, 56);
        titleLabel.ForeColor = Color.White;
        titleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        Controls.Add(titleLabel);
        //
        // tokenBox
        //
        tokenBox.Name = "tokenBox";
        tokenBox.Location = new Point(15, 65);
        tokenBox.Size = new Size(150, 23);
        tokenBox.PlaceholderText = "API-token";
        tokenBox.UseSystemPasswordChar = true;
        Controls.Add(tokenBox);
        //
        // loginButton
        //
        loginButton.Name = "loginButton";
        loginButton.Location = new Point(15, 95);
        loginButton.Size = new Size(150, 34);
        loginButton.Text = "Belépés";
        loginButton.Click += loginButton_Click;
        loginButton.FlatStyle = FlatStyle.Flat;
        loginButton.BackColor = Color.FromArgb(0, 121, 107);
        loginButton.ForeColor = Color.White;
        Controls.Add(loginButton);
        //
        // loadButton
        //
        loadButton.Name = "loadButton";
        loadButton.Location = new Point(15, 160);
        loadButton.Size = new Size(150, 34);
        loadButton.Text = "Adatok betöltése";
        loadButton.Click += loadButton_Click;
        loadButton.FlatStyle = FlatStyle.Flat;
        loadButton.BackColor = Color.FromArgb(0, 121, 107);
        loadButton.ForeColor = Color.White;
        Controls.Add(loadButton);
        //
        // addButton
        //
        addButton.Name = "addButton";
        addButton.Location = new Point(15, 215);
        addButton.Size = new Size(150, 34);
        addButton.Text = "+ Termék felvétele";
        addButton.Click += addButton_Click;
        addButton.FlatStyle = FlatStyle.Flat;
        addButton.BackColor = Color.FromArgb(0, 121, 107);
        addButton.ForeColor = Color.White;
        addButton.Visible = false;
        Controls.Add(addButton);
        //
        // editButton
        //
        editButton.Name = "editButton";
        editButton.Location = new Point(15, 255);
        editButton.Size = new Size(150, 34);
        editButton.Text = "Szerkesztés";
        editButton.Click += editButton_Click;
        editButton.FlatStyle = FlatStyle.Flat;
        editButton.BackColor = Color.FromArgb(0, 121, 107);
        editButton.ForeColor = Color.White;
        editButton.Visible = false;
        Controls.Add(editButton);
        //
        // removeButton
        //
        removeButton.Name = "removeButton";
        removeButton.Location = new Point(15, 295);
        removeButton.Size = new Size(150, 34);
        removeButton.Text = "Eltávolítás";
        removeButton.Click += removeButton_Click;
        removeButton.FlatStyle = FlatStyle.Flat;
        removeButton.BackColor = Color.FromArgb(0, 121, 107);
        removeButton.ForeColor = Color.White;
        removeButton.Visible = false;
        Controls.Add(removeButton);
        //
        // loadingLabel
        //
        loadingLabel.Name = "loadingLabel";
        loadingLabel.Location = new Point(15, 350);
        loadingLabel.AutoSize = true;
        loadingLabel.Text = "Betöltés...";
        loadingLabel.BackColor = Color.FromArgb(38, 50, 56);
        loadingLabel.ForeColor = Color.White;
        loadingLabel.Visible = false;
        Controls.Add(loadingLabel);
        //
        // statusLabel
        //
        statusLabel.Name = "statusLabel";
        statusLabel.Location = new Point(15, 380);
        statusLabel.AutoSize = true;
        statusLabel.Text = "";
        statusLabel.BackColor = Color.FromArgb(38, 50, 56);
        statusLabel.ForeColor = Color.White;
        statusLabel.MaximumSize = new Size(150, 0);
        Controls.Add(statusLabel);
        //
        // allLabel
        //
        allLabel.Name = "allLabel";
        allLabel.Location = new Point(200, 12);
        allLabel.AutoSize = true;
        allLabel.Text = "Teljes kínálat";
        Controls.Add(allLabel);
        //
        // productGrid
        //
        productGrid.Name = "productGrid";
        productGrid.Location = new Point(200, 35);
        productGrid.Size = new Size(985, 320);
        productGrid.AllowUserToAddRows = false;
        productGrid.AllowUserToDeleteRows = false;
        productGrid.ReadOnly = true;
        productGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        productGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        productGrid.BackgroundColor = Color.White;
        productGrid.RowHeadersVisible = false;
        productGrid.EnableHeadersVisualStyles = false;
        productGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 121, 107);
        productGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        productGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(232, 245, 233);
        Controls.Add(productGrid);
        //
        // topLabel
        //
        topLabel.Name = "topLabel";
        topLabel.Location = new Point(200, 370);
        topLabel.AutoSize = true;
        topLabel.Text = "Legkelendőbb 10 termék (eladott darabszám szerint)";
        Controls.Add(topLabel);
        //
        // topGrid
        //
        topGrid.Name = "topGrid";
        topGrid.Location = new Point(200, 393);
        topGrid.Size = new Size(985, 232);
        topGrid.AllowUserToAddRows = false;
        topGrid.AllowUserToDeleteRows = false;
        topGrid.ReadOnly = true;
        topGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        topGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        topGrid.BackgroundColor = Color.White;
        topGrid.RowHeadersVisible = false;
        topGrid.EnableHeadersVisualStyles = false;
        topGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 121, 107);
        topGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        topGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(232, 245, 233);
        Controls.Add(topGrid);
        //
        // sidePanel
        //
        sidePanel.Name = "sidePanel";
        sidePanel.Dock = DockStyle.Left;
        sidePanel.Size = new Size(180, 640);
        sidePanel.BackColor = Color.FromArgb(38, 50, 56);
        Controls.Add(sidePanel);
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1200, 640);
        Name = "MainForm";
        BackColor = Color.FromArgb(245, 247, 248);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "TechShop termékkezelő";
        ((System.ComponentModel.ISupportInitialize)productGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)topGrid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label titleLabel;
    private TextBox tokenBox;
    private Button loginButton;
    private Button loadButton;
    private Button addButton;
    private Button editButton;
    private Button removeButton;
    private Label loadingLabel;
    private Label statusLabel;
    private Label allLabel;
    private DataGridView productGrid;
    private Label topLabel;
    private DataGridView topGrid;
    private Panel sidePanel;
}
