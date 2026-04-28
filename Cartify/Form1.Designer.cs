namespace Cartify
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.but_vegetable = new System.Windows.Forms.Button();
            this.butFruit = new System.Windows.Forms.Button();
            this.but_food = new System.Windows.Forms.Button();
            this.but_drink = new System.Windows.Forms.Button();
            this.but_clothes = new System.Windows.Forms.Button();
            this.but_electronics = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.butFinal = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.butAddProduct = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.Controls.Add(this.but_vegetable, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.butFruit, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.but_food, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.but_drink, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.but_clothes, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.but_electronics, 2, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 78);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 51.25348F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 48.74652F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(755, 359);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // but_vegetable
            // 
            this.but_vegetable.BackColor = System.Drawing.Color.DimGray;
            this.but_vegetable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.but_vegetable.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_vegetable.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.but_vegetable.Location = new System.Drawing.Point(10, 193);
            this.but_vegetable.Margin = new System.Windows.Forms.Padding(10);
            this.but_vegetable.Name = "but_vegetable";
            this.but_vegetable.Size = new System.Drawing.Size(231, 156);
            this.but_vegetable.TabIndex = 0;
            this.but_vegetable.Text = "Vegetables";
            this.but_vegetable.UseVisualStyleBackColor = false;
            this.but_vegetable.Click += new System.EventHandler(this.but_vegetable_Click);
            // 
            // butFruit
            // 
            this.butFruit.BackColor = System.Drawing.Color.DimGray;
            this.butFruit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.butFruit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butFruit.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.butFruit.Location = new System.Drawing.Point(10, 10);
            this.butFruit.Margin = new System.Windows.Forms.Padding(10);
            this.butFruit.Name = "butFruit";
            this.butFruit.Size = new System.Drawing.Size(231, 163);
            this.butFruit.TabIndex = 1;
            this.butFruit.Text = "Fruits";
            this.butFruit.UseVisualStyleBackColor = false;
            this.butFruit.Click += new System.EventHandler(this.butFruit_Click);
            // 
            // but_food
            // 
            this.but_food.BackColor = System.Drawing.Color.DimGray;
            this.but_food.Dock = System.Windows.Forms.DockStyle.Fill;
            this.but_food.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_food.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.but_food.Location = new System.Drawing.Point(261, 193);
            this.but_food.Margin = new System.Windows.Forms.Padding(10);
            this.but_food.Name = "but_food";
            this.but_food.Size = new System.Drawing.Size(231, 156);
            this.but_food.TabIndex = 2;
            this.but_food.Text = "Foods";
            this.but_food.UseVisualStyleBackColor = false;
            this.but_food.Click += new System.EventHandler(this.but_food_Click);
            // 
            // but_drink
            // 
            this.but_drink.BackColor = System.Drawing.Color.DimGray;
            this.but_drink.Dock = System.Windows.Forms.DockStyle.Fill;
            this.but_drink.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_drink.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.but_drink.Location = new System.Drawing.Point(261, 10);
            this.but_drink.Margin = new System.Windows.Forms.Padding(10);
            this.but_drink.Name = "but_drink";
            this.but_drink.Size = new System.Drawing.Size(231, 163);
            this.but_drink.TabIndex = 3;
            this.but_drink.Text = "Drinks";
            this.but_drink.UseVisualStyleBackColor = false;
            this.but_drink.Click += new System.EventHandler(this.but_drink_Click);
            // 
            // but_clothes
            // 
            this.but_clothes.BackColor = System.Drawing.Color.DimGray;
            this.but_clothes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.but_clothes.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_clothes.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.but_clothes.Location = new System.Drawing.Point(512, 10);
            this.but_clothes.Margin = new System.Windows.Forms.Padding(10);
            this.but_clothes.Name = "but_clothes";
            this.but_clothes.Size = new System.Drawing.Size(233, 163);
            this.but_clothes.TabIndex = 4;
            this.but_clothes.Text = "Clothes";
            this.but_clothes.UseVisualStyleBackColor = false;
            this.but_clothes.Click += new System.EventHandler(this.but_clothes_Click);
            // 
            // but_electronics
            // 
            this.but_electronics.BackColor = System.Drawing.Color.DimGray;
            this.but_electronics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.but_electronics.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_electronics.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.but_electronics.Location = new System.Drawing.Point(505, 186);
            this.but_electronics.Name = "but_electronics";
            this.but_electronics.Size = new System.Drawing.Size(247, 170);
            this.but_electronics.TabIndex = 5;
            this.but_electronics.Text = "Electronics";
            this.but_electronics.UseVisualStyleBackColor = false;
            this.but_electronics.Click += new System.EventHandler(this.but_electronics_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(755, 75);
            this.label1.TabIndex = 2;
            this.label1.Text = "Welcome To Cartify";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // butFinal
            // 
            this.butFinal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.butFinal.BackColor = System.Drawing.Color.White;
            this.butFinal.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butFinal.Location = new System.Drawing.Point(658, 18);
            this.butFinal.Name = "butFinal";
            this.butFinal.Size = new System.Drawing.Size(85, 25);
            this.butFinal.TabIndex = 0;
            this.butFinal.Text = "Exit";
            this.butFinal.UseVisualStyleBackColor = false;
            this.butFinal.Click += new System.EventHandler(this.butFinal_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(this.butAddProduct);
            this.panel1.Controls.Add(this.butFinal);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 443);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(755, 50);
            this.panel1.TabIndex = 3;
            // 
            // butAddProduct
            // 
            this.butAddProduct.Location = new System.Drawing.Point(10, 18);
            this.butAddProduct.Name = "butAddProduct";
            this.butAddProduct.Size = new System.Drawing.Size(117, 23);
            this.butAddProduct.TabIndex = 1;
            this.butAddProduct.Text = "Add Products";
            this.butAddProduct.UseVisualStyleBackColor = true;
            this.butAddProduct.Click += new System.EventHandler(this.butAddProduct_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Cartify.Properties.Resources.Gemini_Generated_Image_49kryi49kryi49kr;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(755, 493);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tableLayoutPanel1);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Cartify";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button but_vegetable;
        private System.Windows.Forms.Button butFruit;
        private System.Windows.Forms.Button but_food;
        private System.Windows.Forms.Button but_drink;
        private System.Windows.Forms.Button but_clothes;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button but_electronics;
        private System.Windows.Forms.Button butFinal;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button butAddProduct;
    }
}

