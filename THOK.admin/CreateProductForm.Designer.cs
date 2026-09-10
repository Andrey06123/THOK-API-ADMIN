namespace THOK.admin
{
    partial class CreateProductForm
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
            nameLabel = new Label();
            typeTextBox = new TextBox();
            label1 = new Label();
            nameTextBox = new TextBox();
            label2 = new Label();
            subTitleTextBox = new TextBox();
            descTextBox = new RichTextBox();
            label3 = new Label();
            priceTextBox = new TextBox();
            label4 = new Label();
            okBtn = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(21, 133);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(55, 21);
            nameLabel.TabIndex = 0;
            nameLabel.Text = "Name:";
            // 
            // typeTextBox
            // 
            typeTextBox.Location = new Point(21, 76);
            typeTextBox.Name = "typeTextBox";
            typeTextBox.Size = new Size(171, 29);
            typeTextBox.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 52);
            label1.Name = "label1";
            label1.Size = new Size(45, 21);
            label1.TabIndex = 2;
            label1.Text = "Type:";
            // 
            // nameTextBox
            // 
            nameTextBox.Location = new Point(21, 157);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(171, 29);
            nameTextBox.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 289);
            label2.Name = "label2";
            label2.Size = new Size(92, 21);
            label2.TabIndex = 4;
            label2.Text = "Description:";
            // 
            // subTitleTextBox
            // 
            subTitleTextBox.Location = new Point(21, 248);
            subTitleTextBox.Name = "subTitleTextBox";
            subTitleTextBox.Size = new Size(171, 29);
            subTitleTextBox.TabIndex = 5;
            // 
            // descTextBox
            // 
            descTextBox.Location = new Point(21, 313);
            descTextBox.Name = "descTextBox";
            descTextBox.Size = new Size(244, 124);
            descTextBox.TabIndex = 6;
            descTextBox.Text = "";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 224);
            label3.Name = "label3";
            label3.Size = new Size(69, 21);
            label3.TabIndex = 7;
            label3.Text = "SubTitle:";
            // 
            // priceTextBox
            // 
            priceTextBox.Location = new Point(21, 477);
            priceTextBox.Name = "priceTextBox";
            priceTextBox.Size = new Size(171, 29);
            priceTextBox.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(21, 453);
            label4.Name = "label4";
            label4.Size = new Size(47, 21);
            label4.TabIndex = 9;
            label4.Text = "Price:";
            // 
            // okBtn
            // 
            okBtn.Location = new Point(312, 557);
            okBtn.Name = "okBtn";
            okBtn.Size = new Size(100, 48);
            okBtn.TabIndex = 10;
            okBtn.Text = "OK";
            okBtn.UseVisualStyleBackColor = true;
            okBtn.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(193, 557);
            button2.Name = "button2";
            button2.Size = new Size(100, 48);
            button2.TabIndex = 11;
            button2.Text = "Cancel";
            button2.UseVisualStyleBackColor = true;
            // 
            // CreateProductForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(436, 630);
            Controls.Add(button2);
            Controls.Add(okBtn);
            Controls.Add(label4);
            Controls.Add(priceTextBox);
            Controls.Add(label3);
            Controls.Add(descTextBox);
            Controls.Add(subTitleTextBox);
            Controls.Add(label2);
            Controls.Add(nameTextBox);
            Controls.Add(label1);
            Controls.Add(typeTextBox);
            Controls.Add(nameLabel);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "CreateProductForm";
            Text = "CreateProductForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label nameLabel;
        private TextBox typeTextBox;
        private Label label1;
        private TextBox nameTextBox;
        private Label label2;
        private TextBox subTitleTextBox;
        private RichTextBox descTextBox;
        private Label label3;
        private TextBox priceTextBox;
        private Label label4;
        private Button okBtn;
        private Button button2;
    }
}