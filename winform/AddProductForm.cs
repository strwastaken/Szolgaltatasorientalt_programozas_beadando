using System.Net.Http.Json;

namespace TechShopWinform;

public partial class AddProductForm : Form
{
    public AddProductForm()
    {
        InitializeComponent();
    }

    private async void okButton_Click(object sender, EventArgs e)
    {
        Product? product = ReadInput();
        if (product is null) return;

        okButton.Enabled = false;
        try
        {
            using HttpResponseMessage response = await Program.Client.PostAsJsonAsync("api/products", product);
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

    private Product? ReadInput()
    {
        if (string.IsNullOrWhiteSpace(name_input.Text) || string.IsNullOrWhiteSpace(category_input.Text)
            || string.IsNullOrWhiteSpace(brand_input.Text) || string.IsNullOrWhiteSpace(image_input.Text))
            messageLabel.Text = "A név, kategória, márka és kép URL nem lehet üres!";
        else if (!int.TryParse(price_input.Text, out int price) || price <= 0)
            messageLabel.Text = "Az ár 0-nál nagyobb egész szám legyen!";
        else if (!int.TryParse(stock_input.Text, out int stock) || stock < 0)
            messageLabel.Text = "A készlet nem lehet negatív!";
        else if (!double.TryParse(rating_input.Text, out double rating) || rating < 0 || rating > 5)
            messageLabel.Text = "Az értékelés 0 és 5 között legyen!";
        else
            return new Product
            {
                Name = name_input.Text.Trim(), Description = desc_input.Text.Trim(),
                Category = category_input.Text.Trim(), Brand = brand_input.Text.Trim(),
                Price = price, Currency = currency_input.Text.Trim(), Stock = stock, Rating = rating,
                CreatedAt = date_input.Text.Trim(), ImageUrl = image_input.Text.Trim()
            };
        return null;
    }
}
