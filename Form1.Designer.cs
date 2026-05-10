namespace OllamaManager;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private ListView listViewModels;
    private ColumnHeader colModelName;
    private ColumnHeader colModel;
    private Button btnStop;
    private Button btnStopAll;
    private Button btnRefresh;
    private CheckBox chkAlwaysOnTop;
    private System.Windows.Forms.Timer refreshTimer;
    private Label lblStatus;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        listViewModels = new ListView();
        colModelName = new ColumnHeader();
        colModel = new ColumnHeader();
        btnStop = new Button();
        btnStopAll = new Button();
        btnRefresh = new Button();
        lblStatus = new Label();
        refreshTimer = new System.Windows.Forms.Timer(components);
        SuspendLayout();

        listViewModels.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        listViewModels.Columns.AddRange(new ColumnHeader[] { colModelName, colModel });
        listViewModels.FullRowSelect = true;
        listViewModels.GridLines = true;
        listViewModels.Location = new Point(12, 45);
        listViewModels.Name = "listViewModels";
        listViewModels.Size = new Size(296, 108);
        listViewModels.TabIndex = 0;
        listViewModels.UseCompatibleStateImageBehavior = false;
        listViewModels.View = View.Details;

        colModelName.Text = "Name";
        colModelName.Width = 148;

        colModel.Text = "Model";
        colModel.Width = 148;

        btnStop.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnStop.Enabled = false;
        btnStop.Location = new Point(262, 163);
        btnStop.Name = "btnStop";
        btnStop.Size = new Size(50, 27);
        btnStop.TabIndex = 1;
        btnStop.Text = "Stop";
        btnStop.UseVisualStyleBackColor = true;
        btnStop.Click += btnStop_Click;

        btnStopAll.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnStopAll.Location = new Point(213, 163);
        btnStopAll.Name = "btnStopAll";
        btnStopAll.Size = new Size(49, 27);
        btnStopAll.TabIndex = 5;
        btnStopAll.Text = "Stop All";
        btnStopAll.Font = new Font("Segoe UI", 7F);
        btnStopAll.UseVisualStyleBackColor = true;
        btnStopAll.Click += btnStopAll_Click;

        btnRefresh.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnRefresh.Location = new Point(12, 163);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(85, 27);
        btnRefresh.TabIndex = 2;
        btnRefresh.Text = "Refresh";
        btnRefresh.UseVisualStyleBackColor = true;
        btnRefresh.Click += btnRefresh_Click;

        chkAlwaysOnTop = new CheckBox();
        chkAlwaysOnTop.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        chkAlwaysOnTop.AutoSize = true;
        chkAlwaysOnTop.Location = new Point(103, 163);
        chkAlwaysOnTop.Name = "chkAlwaysOnTop";
        chkAlwaysOnTop.Size = new Size(99, 19);
        chkAlwaysOnTop.TabIndex = 4;
        chkAlwaysOnTop.Text = "Always on top";
        chkAlwaysOnTop.UseVisualStyleBackColor = true;
        chkAlwaysOnTop.CheckedChanged += chkAlwaysOnTop_CheckedChanged;

        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(12, 15);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(120, 17);
        lblStatus.TabIndex = 3;
        lblStatus.Text = "Refreshing...";

        refreshTimer.Interval = 5000;
        refreshTimer.Tick += refreshTimer_Tick;

        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(320, 195);
        Controls.Add(lblStatus);
        Controls.Add(chkAlwaysOnTop);
        Controls.Add(btnRefresh);
        Controls.Add(btnStopAll);
        Controls.Add(btnStop);
        Controls.Add(listViewModels);
        Name = "Form1";
        Text = "Ollama Model Manager";
        Load += Form1_Load;
        ResumeLayout(false);
        PerformLayout();
    }
}