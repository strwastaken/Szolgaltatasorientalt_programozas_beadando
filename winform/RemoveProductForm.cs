namespace TechShopWinform;

public partial class RemoveProductForm : Form
{
    public RemoveProductForm()
    {
        InitializeComponent();
    }

    private async void okButton_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(id_input.Text, out int id) || !Program.Products.Exists(x => x.Id == id))
        {
            messageLabel.Text = "A megadott termék nem létezik!";
            return;
        }

        okButton.Enabled = false;
        try
        {
            using HttpResponseMessage response = await Program.Client.DeleteAsync($"api/products/{id}");
            messageLabel.Text = await Program.ResultAsync(response);
        }
        catch (Exception ex)
        {
            messageLabel.Text = $"Hiba a kérés közben: {ex.Message}";
        }
        finally
        {
            okButton.Enabled = true;
        }
    }
}
