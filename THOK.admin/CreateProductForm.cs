using System;
using System.Windows.Forms;
using THOK.admin.Data;
using THOK.api.Models;

namespace THOK.admin
{
    public partial class CreateProductForm : Form
    {
        // Public property to pass the created product back to the main form
        public Product CreatedProduct { get; private set; }
        public bool isEditMode = false;

        public CreateProductForm()
        {
            InitializeComponent();
        }
        public CreateProductForm(Product productToEdit)
            : this()
        {
            isEditMode = true;
            CreatedProduct = productToEdit;
            if (productToEdit != null)
            {
                typeTextBox.Text = productToEdit.Type;
                nameTextBox.Text = productToEdit.Name;
                descTextBox.Text = productToEdit.Description;
                subTitleTextBox.Text = productToEdit.SubTitle;
                priceTextBox.Text = productToEdit.Price.ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                MessageBox.Show("Please enter a product name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!float.TryParse(priceTextBox.Text, out float price))
            {
                MessageBox.Show("Please enter a valid numeric price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            CreatedProduct = new Product
            {
                Type = typeTextBox.Text,
                Slug = nameTextBox.Text.Trim().ToLower().Replace(" ", "-"),
                Name = nameTextBox.Text.Trim(),
                Description = descTextBox.Text,
                SubTitle = subTitleTextBox.Text,
                Price = price
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}