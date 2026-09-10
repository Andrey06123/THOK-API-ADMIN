using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using THOK.admin.Commands;
using THOK.admin.Data;
using THOK.api.Models;

namespace THOK.admin
{
    public partial class Scene : Form
    {
        private readonly CommandManager _commandManager = new CommandManager();
        private List<Product> _products = new List<Product>();
        public Scene()
        {
            InitializeComponent();

            this.MainStage.Width = this.Width;
            this.MainStage.Height = this.Height;

            if (this.MainStage != null)
            {
                this.MainStage.Dock = DockStyle.Fill;
            }
        }
        private async void Scene_Load(object sender, EventArgs e)
        {
            await DataManagement.LoadProductDataAsync();
            _products = DataManagement.GetProducts();

            dataProducts.DataSource = _products;
        }
        private async Task RefreshDataGridAsync()
        {
            await DataManagement.LoadProductDataAsync();
            _products = DataManagement.GetProducts();
            dataProducts.DataSource = _products;
            _commandManager.Clear();
            UpdateUIState();
        }
        private void RefreshGrid()
        {
            dataProducts.DataSource = null;
            dataProducts.DataSource = _products;
        }
        private void createBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var createForm = new CreateProductForm())
            {
                if (createForm.ShowDialog() == DialogResult.OK)
                {
                    var cmd = new AddProductCommand(createForm.CreatedProduct, _products);
                    _commandManager.ExecuteCommand(cmd);
                    UpdateUIState();
                }
            }
            this.Show();
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {

            var cmd = new DeleteCommand((Product)dataProducts.CurrentRow.DataBoundItem, _products);
            _commandManager.ExecuteCommand(cmd);
            UpdateUIState();
        }



        private async void asyncSaveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                asyncSaveBtn.Enabled = false;

                await DataManagement.SaveBatchAsync(_products.ToList());
                await RefreshDataGridAsync();

                _commandManager.Clear();
                MessageBox.Show("Changes saved to database!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UpdateUIState();
            }
        }
        private void undoBtn_Click_1(object sender, EventArgs e)
        {
            _commandManager.Undo();
            UpdateUIState();
        }

        private void redoBtn_Click_1(object sender, EventArgs e)
        {
            _commandManager.Redo();
            UpdateUIState();
        }
        private void UpdateUIState()
        {
            undoBtn.Enabled = _commandManager.CanUndo;
            redoBtn.Enabled = _commandManager.CanRedo;
            asyncSaveBtn.Enabled = _commandManager.CanUndo;

            RefreshGrid();
        }

        private void editBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var createForm = new CreateProductForm((Product)dataProducts.CurrentRow.DataBoundItem))
            {
                if (createForm.ShowDialog() == DialogResult.OK)
                {   
                    if(createForm.isEditMode)
                    {
                        var cmd = new EditProductCommand((Product)dataProducts.CurrentRow.DataBoundItem, createForm.CreatedProduct, _products);
                        _commandManager.ExecuteCommand(cmd);
                    }
                    else
                    {
                        var cmd = new AddProductCommand(createForm.CreatedProduct, _products);
                        _commandManager.ExecuteCommand(cmd);
                    }
                    UpdateUIState();
                }
            }
            this.Show();
        }
    }
}

