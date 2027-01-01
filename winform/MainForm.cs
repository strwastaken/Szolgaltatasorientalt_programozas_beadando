namespace TechShopWinform;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
    }

    private async void loadButton_Click(object sender, EventArgs e) => await RefreshLists();

    private async Task RefreshLists()
    {
        loadButton.Enabled = false;
        loadingLabel.Visible = true;
        try
        {
            await Program.UpdateLists();
            topGrid.DataSource = Program.Top;
            productGrid.DataSource = Program.Products;
            statusLabel.Text = "Listák frissítve.";
        }
        catch (Exception ex)
        {
            statusLabel.Text = $"Hiba: {ex.Message}";
        }
        finally
        {
            loadingLabel.Visible = false;
            loadButton.Enabled = true;
        }
    }

    private async void loginButton_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(tokenBox.Text))
        {
            statusLabel.Text = "Add meg az API-tokent.";
            return;
        }

        loginButton.Enabled = false;
        try
        {
            await Program.LoginAsync(tokenBox.Text.Trim());
            statusLabel.Text = "Sikeres bejelentkezés.";
            addButton.Visible = editButton.Visible = removeButton.Visible = true;
            await RefreshLists();
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            statusLabel.Text = "Érvénytelen API-token.";
        }
        catch (Exception ex)
        {
            statusLabel.Text = $"Hiba: {ex.Message}";
        }
        finally
        {
            loginButton.Enabled = true;
        }
    }

    private async void addButton_Click(object sender, EventArgs e) => await Open(new AddProductForm());
    private async void editButton_Click(object sender, EventArgs e) => await Open(new EditProductForm());
    private async void removeButton_Click(object sender, EventArgs e) => await Open(new RemoveProductForm());

    private async Task Open(Form form)
    {
        using (form) form.ShowDialog();
        await RefreshLists();
    }
}
