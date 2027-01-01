namespace TechShopWinform;

partial class RemoveProductForm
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
        id_input = new TextBox();
        okButton = new Button();
        messageLabel = new Label();
        SuspendLayout();
        //
        // label1
        //
        label1.Name = "label1";
        label1.Location = new Point(12, 15);
        label1.AutoSize = true;
        label1.Text = "Termék ID";
        Controls.Add(label1);
        //
        // id_input
        //
        id_input.Name = "id_input";
        id_input.Location = new Point(150, 12);
        id_input.Size = new Size(100, 23);
        Controls.Add(id_input);
        //
        // okButton
        //
        okButton.Name = "okButton";
        okButton.Location = new Point(12, 50);
        okButton.Size = new Size(90, 34);
        okButton.Text = "Törlés";
        okButton.Click += okButton_Click;
        okButton.FlatStyle = FlatStyle.Flat;
        okButton.BackColor = Color.FromArgb(0, 121, 107);
        okButton.ForeColor = Color.White;
        Controls.Add(okButton);
        //
        // messageLabel
        //
        messageLabel.Name = "messageLabel";
        messageLabel.Location = new Point(12, 95);
        messageLabel.MaximumSize = new Size(400, 0);
        messageLabel.AutoSize = true;
        Controls.Add(messageLabel);
        //
        // RemoveProductForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(424, 140);
        Name = "RemoveProductForm";
        BackColor = Color.FromArgb(245, 247, 248);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Termék törlése";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label label1;
    private TextBox id_input;
    private Button okButton;
    private Label messageLabel;
}
