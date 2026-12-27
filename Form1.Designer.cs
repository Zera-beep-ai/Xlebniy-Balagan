namespace Xlebniy_Balagan
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlCatalogMenu = new Panel();
            btnCatalog = new Button();
            pbLogo = new PictureBox();
            menuCatalog = new ContextMenuStrip(components);
            складToolStripMenuItem = new ToolStripMenuItem();
            калькуляторToolStripMenuItem = new ToolStripMenuItem();
            добавитьРецептыToolStripMenuItem = new ToolStripMenuItem();
            онлайндоставкаToolStripMenuItem = new ToolStripMenuItem();
            главноеМенюToolStripMenuItem = new ToolStripMenuItem();
            pnlWarehouse = new Panel();
            btnAddProduct = new Button();
            cmbNewProductUnit = new ComboBox();
            numNewProductStock = new NumericUpDown();
            txtNewProductName = new TextBox();
            dgvWarehouse = new DataGridView();
            label1 = new Label();
            pnlCalculator = new Panel();
            label8 = new Label();
            pnlAddRecipe = new Panel();
            txtIngName = new TextBox();
            btnSaveRecipe = new Button();
            dgvNewRecipeIngs = new DataGridView();
            btnAddIngToList = new Button();
            label4 = new Label();
            cmbIngUnit = new ComboBox();
            numIngAmount = new NumericUpDown();
            label3 = new Label();
            label2 = new Label();
            txtRecipeBreadName = new TextBox();
            label5 = new Label();
            btnCookAndDeduct = new Button();
            dgvCalcResult = new DataGridView();
            label7 = new Label();
            numCalcCount = new NumericUpDown();
            label6 = new Label();
            cmbCalcBread = new ComboBox();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            pnlCatalogMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            menuCatalog.SuspendLayout();
            pnlWarehouse.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numNewProductStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvWarehouse).BeginInit();
            pnlCalculator.SuspendLayout();
            pnlAddRecipe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNewRecipeIngs).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numIngAmount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCalcResult).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCalcCount).BeginInit();
            SuspendLayout();
            // 
            // pnlCatalogMenu
            // 
            pnlCatalogMenu.BackColor = Color.FromArgb(192, 0, 0);
            pnlCatalogMenu.Controls.Add(btnCatalog);
            pnlCatalogMenu.Dock = DockStyle.Top;
            pnlCatalogMenu.Location = new Point(0, 0);
            pnlCatalogMenu.Name = "pnlCatalogMenu";
            pnlCatalogMenu.Size = new Size(397, 82);
            pnlCatalogMenu.TabIndex = 0;
            pnlCatalogMenu.Paint += pnlHeader_Paint;
            // 
            // btnCatalog
            // 
            btnCatalog.Cursor = Cursors.Hand;
            btnCatalog.FlatAppearance.BorderSize = 0;
            btnCatalog.FlatStyle = FlatStyle.Flat;
            btnCatalog.Font = new Font("Stencil", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCatalog.ForeColor = Color.White;
            btnCatalog.Location = new Point(0, -5);
            btnCatalog.Name = "btnCatalog";
            btnCatalog.Size = new Size(407, 90);
            btnCatalog.TabIndex = 0;
            btnCatalog.Text = "☰ KATALOG                     ";
            btnCatalog.UseVisualStyleBackColor = true;
            btnCatalog.Click += btnCatalog_Click;
            // 
            // pbLogo
            // 
            pbLogo.BackColor = Color.Transparent;
            pbLogo.Image = Properties.Resources.xlebushek1;
            pbLogo.Location = new Point(48, 276);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(301, 298);
            pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pbLogo.TabIndex = 1;
            pbLogo.TabStop = false;
            pbLogo.Click += pbLogo_Click;
            // 
            // menuCatalog
            // 
            menuCatalog.AccessibleRole = AccessibleRole.None;
            menuCatalog.BackColor = Color.FromArgb(192, 0, 0);
            menuCatalog.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            menuCatalog.ImageScalingSize = new Size(20, 20);
            menuCatalog.ImeMode = ImeMode.NoControl;
            menuCatalog.Items.AddRange(new ToolStripItem[] { складToolStripMenuItem, калькуляторToolStripMenuItem, добавитьРецептыToolStripMenuItem, онлайндоставкаToolStripMenuItem, главноеМенюToolStripMenuItem });
            menuCatalog.Name = "menuCatalog";
            menuCatalog.ShowImageMargin = false;
            menuCatalog.Size = new Size(313, 164);
            menuCatalog.Opening += menuCatalog_Opening;
            // 
            // складToolStripMenuItem
            // 
            складToolStripMenuItem.ForeColor = Color.White;
            складToolStripMenuItem.Name = "складToolStripMenuItem";
            складToolStripMenuItem.Size = new Size(312, 32);
            складToolStripMenuItem.Text = "1. Склад";
            складToolStripMenuItem.Click += складToolStripMenuItem_Click;
            // 
            // калькуляторToolStripMenuItem
            // 
            калькуляторToolStripMenuItem.ForeColor = Color.White;
            калькуляторToolStripMenuItem.Name = "калькуляторToolStripMenuItem";
            калькуляторToolStripMenuItem.Size = new Size(312, 32);
            калькуляторToolStripMenuItem.Text = "2. Калькулятор";
            калькуляторToolStripMenuItem.Click += калькуляторToolStripMenuItem_Click_1;
            // 
            // добавитьРецептыToolStripMenuItem
            // 
            добавитьРецептыToolStripMenuItem.ForeColor = Color.White;
            добавитьРецептыToolStripMenuItem.Name = "добавитьРецептыToolStripMenuItem";
            добавитьРецептыToolStripMenuItem.Size = new Size(312, 32);
            добавитьРецептыToolStripMenuItem.Text = "3. Добавить рецепты";
            добавитьРецептыToolStripMenuItem.Click += добавитьРецептыToolStripMenuItem_Click;
            // 
            // онлайндоставкаToolStripMenuItem
            // 
            онлайндоставкаToolStripMenuItem.ForeColor = Color.White;
            онлайндоставкаToolStripMenuItem.Name = "онлайндоставкаToolStripMenuItem";
            онлайндоставкаToolStripMenuItem.Size = new Size(312, 32);
            онлайндоставкаToolStripMenuItem.Text = "4. Онлайн-доставка (скоро)";
            // 
            // главноеМенюToolStripMenuItem
            // 
            главноеМенюToolStripMenuItem.ForeColor = Color.White;
            главноеМенюToolStripMenuItem.Name = "главноеМенюToolStripMenuItem";
            главноеМенюToolStripMenuItem.Size = new Size(312, 32);
            главноеМенюToolStripMenuItem.Text = "5. Главное меню";
            главноеМенюToolStripMenuItem.Click += главноеМенюToolStripMenuItem_Click;
            // 
            // pnlWarehouse
            // 
            pnlWarehouse.Controls.Add(btnAddProduct);
            pnlWarehouse.Controls.Add(cmbNewProductUnit);
            pnlWarehouse.Controls.Add(numNewProductStock);
            pnlWarehouse.Controls.Add(txtNewProductName);
            pnlWarehouse.Controls.Add(dgvWarehouse);
            pnlWarehouse.Controls.Add(label1);
            pnlWarehouse.Location = new Point(0, 91);
            pnlWarehouse.Name = "pnlWarehouse";
            pnlWarehouse.Size = new Size(397, 529);
            pnlWarehouse.TabIndex = 2;
            // 
            // btnAddProduct
            // 
            btnAddProduct.BackColor = Color.FromArgb(192, 0, 0);
            btnAddProduct.Cursor = Cursors.Hand;
            btnAddProduct.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnAddProduct.ForeColor = Color.White;
            btnAddProduct.Location = new Point(290, 444);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(94, 61);
            btnAddProduct.TabIndex = 4;
            btnAddProduct.Text = "＋";
            btnAddProduct.UseVisualStyleBackColor = false;
            btnAddProduct.Click += btnAddProduct_Click;
            // 
            // cmbNewProductUnit
            // 
            cmbNewProductUnit.BackColor = Color.FromArgb(255, 192, 192);
            cmbNewProductUnit.ForeColor = Color.Black;
            cmbNewProductUnit.FormattingEnabled = true;
            cmbNewProductUnit.Location = new Point(142, 477);
            cmbNewProductUnit.Name = "cmbNewProductUnit";
            cmbNewProductUnit.Size = new Size(136, 28);
            cmbNewProductUnit.TabIndex = 3;
            cmbNewProductUnit.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // numNewProductStock
            // 
            numNewProductStock.BackColor = Color.FromArgb(255, 192, 192);
            numNewProductStock.ForeColor = Color.Black;
            numNewProductStock.Location = new Point(12, 477);
            numNewProductStock.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numNewProductStock.Name = "numNewProductStock";
            numNewProductStock.Size = new Size(111, 27);
            numNewProductStock.TabIndex = 2;
            // 
            // txtNewProductName
            // 
            txtNewProductName.BackColor = Color.FromArgb(255, 192, 192);
            txtNewProductName.ForeColor = Color.Black;
            txtNewProductName.Location = new Point(12, 444);
            txtNewProductName.Name = "txtNewProductName";
            txtNewProductName.Size = new Size(266, 27);
            txtNewProductName.TabIndex = 1;
            // 
            // dgvWarehouse
            // 
            dgvWarehouse.BackgroundColor = Color.FromArgb(255, 192, 192);
            dgvWarehouse.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWarehouse.Location = new Point(12, 15);
            dgvWarehouse.Name = "dgvWarehouse";
            dgvWarehouse.RowHeadersWidth = 51;
            dgvWarehouse.Size = new Size(372, 355);
            dgvWarehouse.TabIndex = 0;
            dgvWarehouse.CellContentClick += dgvWarehouse_CellContentClick;
            // 
            // label1
            // 
            label1.BackColor = Color.FromArgb(192, 0, 0);
            label1.Font = new Font("Stencil", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 373);
            label1.Name = "label1";
            label1.Size = new Size(372, 54);
            label1.TabIndex = 5;
            label1.Text = "ADD PRODUCTS";
            label1.Click += label1_Click;
            // 
            // pnlCalculator
            // 
            pnlCalculator.Controls.Add(label8);
            pnlCalculator.Controls.Add(pnlAddRecipe);
            pnlCalculator.Controls.Add(btnCookAndDeduct);
            pnlCalculator.Controls.Add(dgvCalcResult);
            pnlCalculator.Controls.Add(label7);
            pnlCalculator.Controls.Add(numCalcCount);
            pnlCalculator.Controls.Add(label6);
            pnlCalculator.Controls.Add(cmbCalcBread);
            pnlCalculator.Controls.Add(label9);
            pnlCalculator.Location = new Point(433, 100);
            pnlCalculator.Name = "pnlCalculator";
            pnlCalculator.Size = new Size(397, 529);
            pnlCalculator.TabIndex = 3;
            // 
            // label8
            // 
            label8.BackColor = Color.FromArgb(255, 192, 192);
            label8.Location = new Point(12, 458);
            label8.Name = "label8";
            label8.Size = new Size(376, 47);
            label8.TabIndex = 7;
            label8.Text = "(При нажатии кнопки нужное колличество сырья для приготовления спишется)";
            // 
            // pnlAddRecipe
            // 
            pnlAddRecipe.Controls.Add(txtIngName);
            pnlAddRecipe.Controls.Add(btnSaveRecipe);
            pnlAddRecipe.Controls.Add(dgvNewRecipeIngs);
            pnlAddRecipe.Controls.Add(btnAddIngToList);
            pnlAddRecipe.Controls.Add(label4);
            pnlAddRecipe.Controls.Add(cmbIngUnit);
            pnlAddRecipe.Controls.Add(numIngAmount);
            pnlAddRecipe.Controls.Add(label3);
            pnlAddRecipe.Controls.Add(label2);
            pnlAddRecipe.Controls.Add(txtRecipeBreadName);
            pnlAddRecipe.Controls.Add(label5);
            pnlAddRecipe.Location = new Point(12, 290);
            pnlAddRecipe.Name = "pnlAddRecipe";
            pnlAddRecipe.Size = new Size(397, 529);
            pnlAddRecipe.TabIndex = 3;
            // 
            // txtIngName
            // 
            txtIngName.BackColor = Color.FromArgb(255, 192, 192);
            txtIngName.Location = new Point(127, 12);
            txtIngName.Name = "txtIngName";
            txtIngName.Size = new Size(247, 27);
            txtIngName.TabIndex = 12;
            // 
            // btnSaveRecipe
            // 
            btnSaveRecipe.BackColor = Color.FromArgb(192, 0, 0);
            btnSaveRecipe.Cursor = Cursors.Hand;
            btnSaveRecipe.Font = new Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSaveRecipe.ForeColor = Color.White;
            btnSaveRecipe.Location = new Point(74, 408);
            btnSaveRecipe.Name = "btnSaveRecipe";
            btnSaveRecipe.Size = new Size(248, 63);
            btnSaveRecipe.TabIndex = 10;
            btnSaveRecipe.Text = "ADD RESIPE";
            btnSaveRecipe.UseVisualStyleBackColor = false;
            btnSaveRecipe.Click += btnSaveRecipe_Click;
            // 
            // dgvNewRecipeIngs
            // 
            dgvNewRecipeIngs.BackgroundColor = Color.FromArgb(255, 192, 192);
            dgvNewRecipeIngs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNewRecipeIngs.Location = new Point(12, 188);
            dgvNewRecipeIngs.Name = "dgvNewRecipeIngs";
            dgvNewRecipeIngs.RowHeadersWidth = 51;
            dgvNewRecipeIngs.Size = new Size(373, 214);
            dgvNewRecipeIngs.TabIndex = 9;
            dgvNewRecipeIngs.CellContentClick += dgvNewRecipeIngs_CellContentClick;
            // 
            // btnAddIngToList
            // 
            btnAddIngToList.BackColor = Color.FromArgb(192, 0, 0);
            btnAddIngToList.Cursor = Cursors.Hand;
            btnAddIngToList.Font = new Font("Stencil", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAddIngToList.ForeColor = Color.White;
            btnAddIngToList.Location = new Point(283, 100);
            btnAddIngToList.Name = "btnAddIngToList";
            btnAddIngToList.Size = new Size(94, 63);
            btnAddIngToList.TabIndex = 8;
            btnAddIngToList.Text = "ADD IN RECIPE";
            btnAddIngToList.UseVisualStyleBackColor = false;
            btnAddIngToList.Click += btnAddIngToList_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 136);
            label4.Name = "label4";
            label4.Size = new Size(113, 20);
            label4.TabIndex = 7;
            label4.Text = "Ед. измерения:";
            label4.Click += label4_Click;
            // 
            // cmbIngUnit
            // 
            cmbIngUnit.BackColor = Color.FromArgb(255, 192, 192);
            cmbIngUnit.FormattingEnabled = true;
            cmbIngUnit.Location = new Point(127, 133);
            cmbIngUnit.Name = "cmbIngUnit";
            cmbIngUnit.Size = new Size(150, 28);
            cmbIngUnit.TabIndex = 6;
            // 
            // numIngAmount
            // 
            numIngAmount.BackColor = Color.FromArgb(255, 192, 192);
            numIngAmount.Location = new Point(127, 100);
            numIngAmount.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numIngAmount.Name = "numIngAmount";
            numIngAmount.Size = new Size(150, 27);
            numIngAmount.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(11, 102);
            label3.Name = "label3";
            label3.Size = new Size(93, 20);
            label3.TabIndex = 3;
            label3.Text = "Количество:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 15);
            label2.Name = "label2";
            label2.Size = new Size(84, 20);
            label2.TabIndex = 1;
            label2.Text = "Название: ";
            // 
            // txtRecipeBreadName
            // 
            txtRecipeBreadName.BackColor = Color.FromArgb(255, 192, 192);
            txtRecipeBreadName.Location = new Point(127, 48);
            txtRecipeBreadName.Name = "txtRecipeBreadName";
            txtRecipeBreadName.Size = new Size(247, 27);
            txtRecipeBreadName.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(11, 51);
            label5.Name = "label5";
            label5.Size = new Size(100, 20);
            label5.TabIndex = 11;
            label5.Text = "Ингридиент: ";
            // 
            // btnCookAndDeduct
            // 
            btnCookAndDeduct.BackColor = Color.FromArgb(192, 0, 0);
            btnCookAndDeduct.Cursor = Cursors.Hand;
            btnCookAndDeduct.Font = new Font("Stencil", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCookAndDeduct.ForeColor = Color.White;
            btnCookAndDeduct.Location = new Point(84, 342);
            btnCookAndDeduct.Name = "btnCookAndDeduct";
            btnCookAndDeduct.Size = new Size(228, 70);
            btnCookAndDeduct.TabIndex = 6;
            btnCookAndDeduct.Text = "COOK";
            btnCookAndDeduct.UseVisualStyleBackColor = false;
            btnCookAndDeduct.Click += btnCookAndDeduct_Click;
            // 
            // dgvCalcResult
            // 
            dgvCalcResult.BackgroundColor = Color.FromArgb(255, 192, 192);
            dgvCalcResult.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCalcResult.Location = new Point(9, 96);
            dgvCalcResult.Name = "dgvCalcResult";
            dgvCalcResult.RowHeadersWidth = 51;
            dgvCalcResult.Size = new Size(379, 222);
            dgvCalcResult.TabIndex = 5;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(12, 53);
            label7.Name = "label7";
            label7.Size = new Size(97, 20);
            label7.TabIndex = 4;
            label7.Text = "Количество: ";
            // 
            // numCalcCount
            // 
            numCalcCount.BackColor = Color.FromArgb(255, 192, 192);
            numCalcCount.Location = new Point(142, 51);
            numCalcCount.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numCalcCount.Name = "numCalcCount";
            numCalcCount.Size = new Size(193, 27);
            numCalcCount.TabIndex = 3;
            numCalcCount.ValueChanged += numCalcCount_ValueChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 19);
            label6.Name = "label6";
            label6.Size = new Size(64, 20);
            label6.TabIndex = 2;
            label6.Text = "Рецепт: ";
            // 
            // cmbCalcBread
            // 
            cmbCalcBread.BackColor = Color.FromArgb(255, 192, 192);
            cmbCalcBread.FormattingEnabled = true;
            cmbCalcBread.Location = new Point(142, 16);
            cmbCalcBread.Name = "cmbCalcBread";
            cmbCalcBread.Size = new Size(193, 28);
            cmbCalcBread.TabIndex = 0;
            cmbCalcBread.SelectedIndexChanged += cmbCalcBread_SelectedIndexChanged_1;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.FromArgb(192, 0, 0);
            label9.ForeColor = Color.White;
            label9.Location = new Point(151, 431);
            label9.Name = "label9";
            label9.Size = new Size(75, 20);
            label9.TabIndex = 8;
            label9.Text = "СПРАВКА";
            // 
            // label10
            // 
            label10.BackColor = Color.Maroon;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label10.ForeColor = Color.White;
            label10.Location = new Point(66, 201);
            label10.Name = "label10";
            label10.Padding = new Padding(10);
            label10.Size = new Size(264, 110);
            label10.TabIndex = 4;
            label10.Text = "изменнение базы данных уже в приложении (скоро)";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.FromArgb(192, 0, 0);
            label11.Font = new Font("Stencil", 25.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.White;
            label11.Location = new Point(93, 100);
            label11.Name = "label11";
            label11.Size = new Size(212, 52);
            label11.TabIndex = 5;
            label11.Text = "Nowosti";
            // 
            // label12
            // 
            label12.BackColor = Color.Maroon;
            label12.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label12.ForeColor = Color.White;
            label12.Location = new Point(66, 329);
            label12.Name = "label12";
            label12.Padding = new Padding(10);
            label12.Size = new Size(264, 53);
            label12.TabIndex = 6;
            label12.Text = "Онлайн доставка (скоро)";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(397, 618);
            Controls.Add(pnlWarehouse);
            Controls.Add(pnlCalculator);
            Controls.Add(pnlCatalogMenu);
            Controls.Add(label10);
            Controls.Add(label12);
            Controls.Add(pbLogo);
            Controls.Add(label11);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Form1";
            Text = "Хлебный Балаган";
            Load += Form1_Load;
            Paint += Form1_Paint;
            pnlCatalogMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            menuCatalog.ResumeLayout(false);
            pnlWarehouse.ResumeLayout(false);
            pnlWarehouse.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numNewProductStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvWarehouse).EndInit();
            pnlCalculator.ResumeLayout(false);
            pnlCalculator.PerformLayout();
            pnlAddRecipe.ResumeLayout(false);
            pnlAddRecipe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNewRecipeIngs).EndInit();
            ((System.ComponentModel.ISupportInitialize)numIngAmount).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCalcResult).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCalcCount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlCatalogMenu;
        private PictureBox pbLogo;
        private Button btnCatalog;
        private ContextMenuStrip menuCatalog;
        private ToolStripMenuItem складToolStripMenuItem;
        private ToolStripMenuItem калькуляторToolStripMenuItem;
        private ToolStripMenuItem онлайндоставкаToolStripMenuItem;
        private Panel pnlWarehouse;
        private Panel pnlCalculator;
        private DataGridView dgvWarehouse;
        private NumericUpDown numNewProductStock;
        private TextBox txtNewProductName;
        private ComboBox cmbNewProductUnit;
        private Button btnAddProduct;
        private Label label1;
        private ToolStripMenuItem добавитьРецептыToolStripMenuItem;
        private Panel pnlAddRecipe;
        private Label label2;
        private TextBox txtRecipeBreadName;
        private Label label3;
        private NumericUpDown numIngAmount;
        private Label label4;
        private ComboBox cmbIngUnit;
        private Button btnAddIngToList;
        private DataGridView dgvNewRecipeIngs;
        private Button btnSaveRecipe;
        private TextBox txtIngName;
        private Label label5;
        private ComboBox cmbCalcBread;
        private Label label7;
        private NumericUpDown numCalcCount;
        private Label label6;
        private DataGridView dgvCalcResult;
        private Button btnCookAndDeduct;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private ToolStripMenuItem главноеМенюToolStripMenuItem;
    }
}
