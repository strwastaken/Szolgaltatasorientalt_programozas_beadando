namespace TechShopWinform;

partial class AddProductForm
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
        label1 = new Label();
        name_input = new TextBox();
        label2 = new Label();
        desc_input = new TextBox();
        label3 = new Label();
        category_input = new TextBox();
        label4 = new Label();
        brand_input = new TextBox();
        label5 = new Label();
        price_input = new TextBox();
        label6 = new Label();
        currency_input = new TextBox();
        label7 = new Label();
        stock_input = new TextBox();
        label8 = new Label();
        rating_input = new TextBox();
        label9 = new Label();
        date_input = new TextBox();
        label10 = new Label();
        image_input = new TextBox();
        okButton = new Button();
        messageLabel = new Label();
        SuspendLayout();
        //
        // label1
        //
        label1.Name = "label1";
        label1.Location = new Point(12, 15);
        label1.AutoSize = true;
        label1.Text = "Név";
        Controls.Add(label1);
        //
        // name_input
        //
        name_input.Name = "name_input";
        name_input.Location = new Point(150, 12);
        name_input.Size = new Size(260, 23);
        Controls.Add(name_input);
        //
        // label2
        //
        label2.Name = "label2";
        label2.Location = new Point(12, 47);
        label2.AutoSize = true;
        label2.Text = "Leírás";
        Controls.Add(label2);
        //
        // desc_input
        //
        desc_input.Name = "desc_input";
        desc_input.Location = new Point(150, 44);
        desc_input.Size = new Size(260, 23);
        Controls.Add(desc_input);
        //
        // label3
        //
        label3.Name = "label3";
        label3.Location = new Point(12, 79);
        label3.AutoSize = true;
        label3.Text = "Kategória";
        Controls.Add(label3);
        //
        // category_input
        //
        category_input.Name = "category_input";
        category_input.Location = new Point(150, 76);
        category_input.Size = new Size(260, 23);
        Controls.Add(category_input);
        //
        // label4
        //
        label4.Name = "label4";
        label4.Location = new Point(12, 111);
        label4.AutoSize = true;
        label4.Text = "Márka";
        Controls.Add(label4);
        //
        // brand_input
        //
        brand_input.Name = "brand_input";
        brand_input.Location = new Point(150, 108);
        brand_input.Size = new Size(260, 23);
        Controls.Add(brand_input);
        //
        // label5
        //
        label5.Name = "label5";
        label5.Location = new Point(12, 143);
        label5.AutoSize = true;
        label5.Text = "Ár";
        Controls.Add(label5);
        //
        // price_input
        //
        price_input.Name = "price_input";
        price_input.Location = new Point(150, 140);
        price_input.Size = new Size(260, 23);
        Controls.Add(price_input);
        //
        // label6
        //
        label6.Name = "label6";
        label6.Location = new Point(12, 175);
        label6.AutoSize = true;
        label6.Text = "Pénznem";
        Controls.Add(label6);
        //
        // currency_input
        //
        currency_input.Name = "currency_input";
        currency_input.Location = new Point(150, 172);
        currency_input.Size = new Size(260, 23);
        Controls.Add(currency_input);
        //
        // label7
        //
        label7.Name = "label7";
        label7.Location = new Point(12, 207);
        label7.AutoSize = true;
        label7.Text = "Készlet";
        Controls.Add(label7);
        //
        // stock_input
        //
        stock_input.Name = "stock_input";
        stock_input.Location = new Point(150, 204);
        stock_input.Size = new Size(260, 23);
        Controls.Add(stock_input);
        //
        // label8
        //
        label8.Name = "label8";
        label8.Location = new Point(12, 239);
        label8.AutoSize = true;
        label8.Text = "Értékelés (0-5)";
        Controls.Add(label8);
        //
        // rating_input
        //
        rating_input.Name = "rating_input";
        rating_input.Location = new Point(150, 236);
        rating_input.Size = new Size(260, 23);
        Controls.Add(rating_input);
        //
        // label9
        //
        label9.Name = "label9";
        label9.Location = new Point(12, 271);
        label9.AutoSize = true;
        label9.Text = "Dátum (ÉÉÉÉ-HH-NN)";
        Controls.Add(label9);
        //
        // date_input
        //
        date_input.Name = "date_input";
        date_input.Location = new Point(150, 268);
        date_input.Size = new Size(260, 23);
        Controls.Add(date_input);
        //
        // label10
        //
        label10.Name = "label10";
        label10.Location = new Point(12, 303);
        label10.AutoSize = true;
        label10.Text = "Kép URL";
        Controls.Add(label10);
        //
        // image_input
        //
        image_input.Name = "image_input";
        image_input.Location = new Point(150, 300);
        image_input.Size = new Size(260, 23);
        Controls.Add(image_input);
        //
        // okButton
        //
        okButton.Name = "okButton";
        okButton.Location = new Point(12, 340);
        okButton.Size = new Size(90, 34);
        okButton.Text = "Mentés";
        okButton.Click += okButton_Click;
        okButton.FlatStyle = FlatStyle.Flat;
        okButton.BackColor = Color.FromArgb(0, 121, 107);
        okButton.ForeColor = Color.White;
        Controls.Add(okButton);
        //
        // messageLabel
        //
        messageLabel.Name = "messageLabel";
        messageLabel.Location = new Point(12, 385);
        messageLabel.MaximumSize = new Size(400, 0);
        messageLabel.AutoSize = true;
        Controls.Add(messageLabel);
        //
        // AddProductForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(424, 420);
        Name = "AddProductForm";
        BackColor = Color.FromArgb(245, 247, 248);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Új termék";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label label1;
    private TextBox name_input;
    private Label label2;
    private TextBox desc_input;
    private Label label3;
    private TextBox category_input;
    private Label label4;
    private TextBox brand_input;
    private Label label5;
    private TextBox price_input;
    private Label label6;
    private TextBox currency_input;
    private Label label7;
    private TextBox stock_input;
    private Label label8;
    private TextBox rating_input;
    private Label label9;
    private TextBox date_input;
    private Label label10;
    private TextBox image_input;
    private Button okButton;
    private Label messageLabel;
}
