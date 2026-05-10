namespace OllamaManager;

public partial class Form1 : Form
{
    private readonly OllamaClient _ollamaClient;

    public Form1()
    {
        InitializeComponent();
        _ollamaClient = new OllamaClient();
        listViewModels.SelectedIndexChanged += listViewModels_SelectedIndexChanged;
    }

    private async void Form1_Load(object sender, EventArgs e)
    {
        await RefreshModelsAsync();
        refreshTimer.Start();
    }

    private async void refreshTimer_Tick(object? sender, EventArgs e)
    {
        await RefreshModelsAsync();
    }

    private async void btnRefresh_Click(object sender, EventArgs e)
    {
        await RefreshModelsAsync();
    }

    private async void btnStop_Click(object sender, EventArgs e)
    {
        if (listViewModels.SelectedItems.Count == 0) return;

        var selectedItem = listViewModels.SelectedItems[0];
        var modelName = selectedItem.Tag as string;

        if (string.IsNullOrEmpty(modelName)) return;

        btnStop.Enabled = false;
        lblStatus.Text = "Stopping model...";

        var success = await _ollamaClient.StopModelAsync(modelName);

        if (success)
        {
            lblStatus.Text = "Model stopped";
            await RefreshModelsAsync();
        }
        else
        {
            lblStatus.Text = "Failed to stop model";
            btnStop.Enabled = true;
        }
    }

    private async void btnStopAll_Click(object sender, EventArgs e)
    {
        var models = listViewModels.Items.Cast<ListViewItem>().Select(i => i.Tag as string).Where(n => !string.IsNullOrEmpty(n)).ToList();
        if (models.Count == 0) return;

        btnStopAll.Enabled = false;
        btnStop.Enabled = false;
        lblStatus.Text = "Stopping all models...";

        var successCount = 0;
        foreach (var model in models)
        {
            if (await _ollamaClient.StopModelAsync(model!))
                successCount++;
        }

        lblStatus.Text = $"Stopped {successCount} model(s)";
        await RefreshModelsAsync();
        btnStopAll.Enabled = true;
    }

    private void listViewModels_SelectedIndexChanged(object? sender, EventArgs e)
    {
        btnStop.Enabled = listViewModels.SelectedItems.Count > 0;
    }

    private void chkAlwaysOnTop_CheckedChanged(object? sender, EventArgs e)
    {
        TopMost = chkAlwaysOnTop.Checked;
    }

    private async Task RefreshModelsAsync()
    {
        lblStatus.Text = "Refreshing...";
        btnRefresh.Enabled = false;

        try
        {
            var models = await _ollamaClient.GetRunningModelsAsync();

            listViewModels.Items.Clear();

            foreach (var model in models)
            {
                var item = new ListViewItem(model.Name);
                item.SubItems.Add(model.Model);
                item.Tag = model.Name;
                listViewModels.Items.Add(item);
            }

            lblStatus.Text = $"Running models: {models.Count}";
        }
        catch (Exception ex)
        {
            lblStatus.Text = $"Error: {ex.Message}";
        }
        finally
        {
            btnRefresh.Enabled = true;
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        refreshTimer.Stop();
        _ollamaClient.Dispose();
        base.OnFormClosing(e);
    }
}