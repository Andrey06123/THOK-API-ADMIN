namespace THOK.admin
{
    partial class Scene
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            dataProducts = new DataGridView();
            MainStage = new TabControl();
            ProductsPage = new TabPage();
            redoBtn = new Button();
            undoBtn = new Button();
            asyncSaveBtn = new Button();
            deleteBtn = new Button();
            createBtn = new Button();
            OrdersPage = new TabPage();
            editBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)dataProducts).BeginInit();
            MainStage.SuspendLayout();
            ProductsPage.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Symbol", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(25, 25);
            label1.Name = "label1";
            label1.Size = new Size(107, 45);
            label1.TabIndex = 0;
            label1.Text = "THOK";
            // 
            // dataProducts
            // 
            dataProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataProducts.Location = new Point(25, 106);
            dataProducts.Name = "dataProducts";
            dataProducts.Size = new Size(838, 499);
            dataProducts.TabIndex = 1;
            // 
            // MainStage
            // 
            MainStage.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            MainStage.Controls.Add(ProductsPage);
            MainStage.Controls.Add(OrdersPage);
            MainStage.Location = new Point(0, 0);
            MainStage.Name = "MainStage";
            MainStage.SelectedIndex = 0;
            MainStage.Size = new Size(1204, 730);
            MainStage.TabIndex = 3;
            // 
            // ProductsPage
            // 
            ProductsPage.BackColor = Color.LightGray;
            ProductsPage.Controls.Add(editBtn);
            ProductsPage.Controls.Add(redoBtn);
            ProductsPage.Controls.Add(undoBtn);
            ProductsPage.Controls.Add(asyncSaveBtn);
            ProductsPage.Controls.Add(deleteBtn);
            ProductsPage.Controls.Add(createBtn);
            ProductsPage.Controls.Add(label1);
            ProductsPage.Controls.Add(dataProducts);
            ProductsPage.Location = new Point(4, 30);
            ProductsPage.Name = "ProductsPage";
            ProductsPage.Padding = new Padding(3);
            ProductsPage.Size = new Size(1196, 696);
            ProductsPage.TabIndex = 0;
            ProductsPage.Text = "Products";
            // 
            // redoBtn
            // 
            redoBtn.Location = new Point(1056, 0);
            redoBtn.Name = "redoBtn";
            redoBtn.Size = new Size(71, 31);
            redoBtn.TabIndex = 8;
            redoBtn.Text = "Redo";
            redoBtn.UseVisualStyleBackColor = true;
            redoBtn.Click += redoBtn_Click_1;
            // 
            // undoBtn
            // 
            undoBtn.Location = new Point(1125, 0);
            undoBtn.Name = "undoBtn";
            undoBtn.Size = new Size(71, 31);
            undoBtn.TabIndex = 7;
            undoBtn.Text = "Undo";
            undoBtn.UseVisualStyleBackColor = true;
            undoBtn.Click += undoBtn_Click_1;
            // 
            // asyncSaveBtn
            // 
            asyncSaveBtn.Location = new Point(1076, 641);
            asyncSaveBtn.Name = "asyncSaveBtn";
            asyncSaveBtn.Size = new Size(108, 44);
            asyncSaveBtn.TabIndex = 6;
            asyncSaveBtn.Text = "Save";
            asyncSaveBtn.UseVisualStyleBackColor = true;
            asyncSaveBtn.Click += asyncSaveBtn_Click;
            // 
            // deleteBtn
            // 
            deleteBtn.Location = new Point(889, 238);
            deleteBtn.Name = "deleteBtn";
            deleteBtn.Size = new Size(108, 44);
            deleteBtn.TabIndex = 5;
            deleteBtn.Text = "Delete";
            deleteBtn.UseVisualStyleBackColor = true;
            deleteBtn.Click += deleteBtn_Click;
            // 
            // createBtn
            // 
            createBtn.Location = new Point(889, 106);
            createBtn.Name = "createBtn";
            createBtn.Size = new Size(108, 44);
            createBtn.TabIndex = 3;
            createBtn.Text = "Create";
            createBtn.UseVisualStyleBackColor = true;
            createBtn.Click += createBtn_Click;
            // 
            // OrdersPage
            // 
            OrdersPage.BackColor = Color.Silver;
            OrdersPage.Location = new Point(4, 24);
            OrdersPage.Name = "OrdersPage";
            OrdersPage.Padding = new Padding(3);
            OrdersPage.Size = new Size(1196, 702);
            OrdersPage.TabIndex = 1;
            OrdersPage.Text = "Orders";
            // 
            // editBtn
            // 
            editBtn.Location = new Point(889, 171);
            editBtn.Name = "editBtn";
            editBtn.Size = new Size(108, 44);
            editBtn.TabIndex = 9;
            editBtn.Text = "Edit";
            editBtn.UseVisualStyleBackColor = true;
            editBtn.Click += editBtn_Click;
            // 
            // Scene
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSlateGray;
            ClientSize = new Size(1200, 727);
            Controls.Add(MainStage);
            Font = new Font("Segoe UI Symbol", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 5, 4, 5);
            Name = "Scene";
            Text = "THOK";
            Load += Scene_Load;
            ((System.ComponentModel.ISupportInitialize)dataProducts).EndInit();
            MainStage.ResumeLayout(false);
            ProductsPage.ResumeLayout(false);
            ProductsPage.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataProducts;
        private TabControl MainStage;
        private TabPage ProductsPage;
        private TabPage OrdersPage;
        private Button createBtn;
        private Button deleteBtn;
        private Button asyncSaveBtn;
        private Button undoBtn;
        private Button redoBtn;
        private Button editBtn;
    }
}

