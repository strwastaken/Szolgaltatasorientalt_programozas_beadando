using System.Net.Http.Json;

namespace TechShopWinform;

public partial class EditProductForm : Form
{
    public EditProductForm()
    {
        InitializeComponent();
    }

    private Product? selected;

    private void searchButton_Click(object sender, EventArgs e)
    {
        selected = int.TryParse(id_input.Text, out int id) ? Program.Products.Find(x => x.Id == id) : null;
        foreach (TextBox box in Controls.OfType<TextBox>())
            if (box != id_input) box.Visible = selected is not null;

        messageLabel.Text = selected is null ? "A megadott termék nem létezik!" : "";
        if (selected is null) return;

        Product p = selected;
        name_input.Text = p.Name;
        desc_input.Text = p.Description;
        category_input.Text = p.Category;
        brand_input.Text = p.Brand;
        price_input.Text = p.Price.ToString();
        currency_input.Text = p.Currency;
        stock_input.Text = p.Stock.ToString();
        rating_input.Text = p.Rating.ToString();
        date_input.Text = p.CreatedAt;
        image_input.Text = p.ImageUrl;
    }

    private async void okButton_Click(object sender, EventArgs e)
    {
        if (selected is null)
        {
            messageLabel.Text = "Előbb keress rá egy termékre!";
            return;
        }
        Product? product = ReadInput();
        if (product is null) return;
        product.Id = selected.Id;

        okButton.Enabled = false;
        try
        {
            using HttpResponseMessage response = await Program.Client.PutAsJsonAsync($"api/products/{product.Id}", product);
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
