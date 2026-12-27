using Microsoft.Data.Sqlite;
using System.Data;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Text.Json;

namespace Xlebniy_Balagan
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            if (pbLogo.Image != null)
            {
                pbLogo.Image = SetImageOpacity(pbLogo.Image, 0.25f);
            }
        }

        public class RecipeIngredient
        {
            public string Name { get; set; } = "";
            public double Amount { get; set; }
            public string Unit { get; set; } = "г";
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            cmbNewProductUnit.Items.Clear();
            cmbNewProductUnit.Items.AddRange(new object[] { "г", "кг", "мл", "л", "шт" });
            cmbNewProductUnit.SelectedIndex = 0;
            cmbNewProductUnit.DropDownStyle = ComboBoxStyle.DropDownList;

            LoadWarehouseData();

            HideAllSections();
        }

        private void LoadWarehouseData()
        {
            using var connection = new SqliteConnection(Database.ConnectionString);
            connection.Open();

            string query = @"
    SELECT
        name AS 'Наименование',
        stock_quantity AS 'На складе',
        unit AS 'Ед. изм.'
    FROM Products
    WHERE id NOT IN (SELECT product_id FROM Recipes)
    ORDER BY name;";

            using var command = new SqliteCommand(query, connection);
            using var reader = command.ExecuteReader();

            DataTable table = new DataTable();
            table.Load(reader);
            dgvWarehouse.DataSource = table;

            dgvWarehouse.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWarehouse.RowHeadersVisible = false;
            dgvWarehouse.AllowUserToAddRows = false;
            dgvWarehouse.ReadOnly = true;
        }

        private void RefreshNewRecipeGrid()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Ингредиент", typeof(string));
            dt.Columns.Add("На 1 шт.", typeof(double));
            dt.Columns.Add("Ед.", typeof(string));

            foreach (var item in _currentRecipeIngredients)
            {
                dt.Rows.Add(item.Name, item.Amount, item.Unit);
            }

            dgvNewRecipeIngs.DataSource = dt;
            dgvNewRecipeIngs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNewRecipeIngs.RowHeadersVisible = false;
            dgvNewRecipeIngs.AllowUserToAddRows = false;
            dgvNewRecipeIngs.ReadOnly = true;
        }


        private void btnSaveRecipe_Click(object sender, EventArgs e)
        {
            string breadName = txtIngName.Text.Trim();


            if (string.IsNullOrEmpty(breadName))
            {
                MessageBox.Show("Введите название хлебобулочного изделия!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_currentRecipeIngredients.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы один ингредиент в состав рецепта!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string json = JsonSerializer.Serialize(_currentRecipeIngredients);

            using var connection = new SqliteConnection(Database.ConnectionString);
            connection.Open();


            using var workerCmd = connection.CreateCommand();
            workerCmd.CommandText = @"
        INSERT INTO Workers (id, full_name, position) 
        SELECT 1, 'Технолог пекарни', 'Технолог'
        WHERE NOT EXISTS (SELECT 1 FROM Workers WHERE id = 1);";
            workerCmd.ExecuteNonQuery();


            using var prodCmd = connection.CreateCommand();
            prodCmd.CommandText = @"
        INSERT OR IGNORE INTO Products (name, base_weight_grams, stock_quantity, unit) 
        VALUES (@name, 400, 0, 'шт');
        SELECT id FROM Products WHERE name = @name;";
            prodCmd.Parameters.AddWithValue("@name", breadName);
            long productId = (long)(prodCmd.ExecuteScalar() ?? 1);


            using var recCmd = connection.CreateCommand();
            recCmd.CommandText = @"
        INSERT INTO Recipes (product_id, worker_id, ingredients_json) 
        VALUES (@pid, 1, @json);";
            recCmd.Parameters.AddWithValue("@pid", productId);
            recCmd.Parameters.AddWithValue("@json", json);
            recCmd.ExecuteNonQuery();

            MessageBox.Show($"Рецепт «{breadName}» успешно сохранен!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);


            txtIngName.Clear();
            _currentRecipeIngredients.Clear();
            RefreshNewRecipeGrid();
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e) { }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            int shadowHeight = 12;
            Rectangle shadowRect = new Rectangle(0, pnlCatalogMenu.Bottom, this.ClientSize.Width, shadowHeight);

            using (LinearGradientBrush brush = new LinearGradientBrush(
                shadowRect,
                Color.FromArgb(75, 0, 0, 0),
                Color.FromArgb(0, 0, 0, 0),
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, shadowRect);
            }
        }

        private void pbLogo_Click(object sender, EventArgs e)
        {
            HideAllSections();
        }

        private Image SetImageOpacity(Image image, float opacity)
        {
            Bitmap bmp = new Bitmap(image.Width, image.Height);
            using (Graphics gfx = Graphics.FromImage(bmp))
            {
                ColorMatrix matrix = new ColorMatrix();
                matrix.Matrix33 = opacity;

                using (ImageAttributes attributes = new ImageAttributes())
                {
                    attributes.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                    gfx.DrawImage(
                        image,
                        new Rectangle(0, 0, bmp.Width, bmp.Height),
                        0, 0, image.Width, image.Height,
                        GraphicsUnit.Pixel,
                        attributes);
                }
            }
            return bmp;
        }

        private List<RecipeIngredient> _currentRecipeIngredients = new List<RecipeIngredient>();

        private void HideAllSections()
        {
            pnlWarehouse.Visible = false;
            pnlCalculator.Visible = false;
            pnlAddRecipe.Visible = false;
        }


        private void btnCatalog_Click(object sender, EventArgs e)
        {
            menuCatalog.Show(btnCatalog, new Point(0, btnCatalog.Height));
        }


        private void складToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HideAllSections();
            pnlWarehouse.Visible = true;
            pnlWarehouse.BringToFront();
        }


        private void калькуляторToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HideAllSections();
            pnlCalculator.Visible = true;
            pnlCalculator.BringToFront();
        }


        private void онлайнДоставкаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HideAllSections();
        }

        private void menuCatalog_Opening(object sender, System.ComponentModel.CancelEventArgs e) { }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            string name = txtNewProductName.Text.Trim();
            double amount = (double)numNewProductStock.Value;
            string unit = cmbNewProductUnit.SelectedItem?.ToString() ?? "г";

            if (string.IsNullOrEmpty(name) || amount <= 0)
            {
                MessageBox.Show("введите название продукта и количество больше 0!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var connection = new SqliteConnection(Database.ConnectionString);
            connection.Open();


            string sql = @"
        INSERT INTO Products (name, base_weight_grams, stock_quantity, unit)
        VALUES (@name, 100, @amount, @unit)
        ON CONFLICT(name) DO UPDATE SET 
            stock_quantity = stock_quantity + @amount,
            unit = @unit;";


            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@name", name);
            command.Parameters.AddWithValue("@amount", amount);
            command.Parameters.AddWithValue("@unit", unit);
            command.ExecuteNonQuery();

            txtNewProductName.Clear();
            numNewProductStock.Value = 0;

            LoadWarehouseData();
        }

        private void dgvWarehouse_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void label1_Click(object sender, EventArgs e) { }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void добавитьРецептыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HideAllSections();

            pnlAddRecipe.Parent = this;
            pnlAddRecipe.Location = pnlWarehouse.Location;
            pnlAddRecipe.Size = pnlWarehouse.Size;

            pnlAddRecipe.Visible = true;
            pnlAddRecipe.BringToFront();

            cmbIngUnit.Items.Clear();
            cmbIngUnit.Items.AddRange(new object[] { "г", "кг", "мл", "л", "шт" });
            cmbIngUnit.SelectedIndex = 0;
            cmbIngUnit.DropDownStyle = ComboBoxStyle.DropDownList;

            _currentRecipeIngredients.Clear();
            RefreshNewRecipeGrid();
        }

        private void btnAddIngToList_Click(object sender, EventArgs e)
        {
            string ingName = txtRecipeBreadName.Text.Trim();
            double amount = (double)numIngAmount.Value;
            string unit = cmbIngUnit.Text;

            if (string.IsNullOrEmpty(ingName) || amount <= 0)
            {
                MessageBox.Show("Укажите название ингредиента и количество больше 0!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _currentRecipeIngredients.Add(new RecipeIngredient
            {
                Name = ingName,
                Amount = amount,
                Unit = unit
            });

            txtRecipeBreadName.Clear();
            numIngAmount.Value = 0;
            RefreshNewRecipeGrid();
        }

        private void label4_Click(object sender, EventArgs e) { }

        private void dgvNewRecipeIngs_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void ShowSelectedRecipeGrid()
        {
            if (cmbCalcBread.SelectedItem == null || cmbCalcBread.SelectedValue == null || cmbCalcBread.SelectedValue is DataRowView)
            {
                dgvCalcResult.DataSource = null;
                return;
            }

            int recipeId = Convert.ToInt32(cmbCalcBread.SelectedValue);
            int quantity = (int)numCalcCount.Value;

            using var connection = new SqliteConnection(Database.ConnectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT ingredients_json FROM Recipes WHERE id = @id;";
            cmd.Parameters.AddWithValue("@id", recipeId);
            string? json = cmd.ExecuteScalar()?.ToString();

            if (string.IsNullOrEmpty(json)) return;

            var ingredients = JsonSerializer.Deserialize<List<RecipeIngredient>>(json) ?? new List<RecipeIngredient>();

            DataTable table = new DataTable();
            table.Columns.Add("Ингредиент", typeof(string));
            table.Columns.Add("На 1 шт.", typeof(string));
            table.Columns.Add("Всего нужно", typeof(string));
            table.Columns.Add("На складе", typeof(string));
            table.Columns.Add("Статус", typeof(string));

            foreach (var item in ingredients)
            {
                double totalNeeded = Math.Round(item.Amount * quantity, 3);
                string perOneText = $"{item.Amount} {item.Unit}";
                string totalText = $"{totalNeeded} {item.Unit}";

                using var stockCmd = connection.CreateCommand();
                stockCmd.CommandText = "SELECT stock_quantity, unit FROM Products WHERE LOWER(name) = LOWER(@name);";
                stockCmd.Parameters.AddWithValue("@name", item.Name);

                string stockText = "0";
                string statusText = "Нет на складе";

                using (var reader = stockCmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        double inStock = reader.GetDouble(0);
                        string stockUnit = reader.GetString(1);
                        stockText = $"{Math.Round(inStock, 3)} {stockUnit}";

                        double neededInStockUnits = ConvertUnits(totalNeeded, item.Unit, stockUnit);
                        statusText = inStock >= neededInStockUnits ? "Хватает" : "Не хватает";
                    }
                }

                table.Rows.Add(item.Name, perOneText, totalText, stockText, statusText);
            }

            dgvCalcResult.DataSource = table;
            dgvCalcResult.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCalcResult.RowHeadersVisible = false;
            dgvCalcResult.AllowUserToAddRows = false;
            dgvCalcResult.ReadOnly = true;
        }

        private void LoadCalculatorRecipes()
        {
            using var connection = new SqliteConnection(Database.ConnectionString);
            connection.Open();

            string query = @"
        SELECT r.id, p.name 
        FROM Recipes r
        JOIN Products p ON r.product_id = p.id
        ORDER BY p.name;";

            using var command = new SqliteCommand(query, connection);
            using var reader = command.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(reader);

            cmbCalcBread.DataSource = null;
            cmbCalcBread.DisplayMember = "name";
            cmbCalcBread.ValueMember = "id";
            cmbCalcBread.DataSource = dt;

            cmbCalcBread.DropDownStyle = ComboBoxStyle.DropDown;
            cmbCalcBread.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbCalcBread.AutoCompleteSource = AutoCompleteSource.ListItems;


            ShowSelectedRecipeGrid();
        }

        private void калькуляторToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            HideAllSections();

            pnlCalculator.Parent = this;
            pnlCalculator.Location = pnlWarehouse.Location;
            pnlCalculator.Size = pnlWarehouse.Size;

            pnlCalculator.Visible = true;
            pnlCalculator.BringToFront();

            LoadCalculatorRecipes();
        }

        private void numCalcCount_ValueChanged(object sender, EventArgs e)
        {
            ShowSelectedRecipeGrid();
        }

        private double ConvertUnits(double amount, string fromUnit, string toUnit)
        {
            fromUnit = fromUnit.Trim().ToLower();
            toUnit = toUnit.Trim().ToLower();

            if (fromUnit == toUnit) return amount;


            if (fromUnit == "г" && toUnit == "кг") return amount / 1000.0;
            if (fromUnit == "кг" && toUnit == "г") return amount * 1000.0;


            if (fromUnit == "мл" && toUnit == "л") return amount / 1000.0;
            if (fromUnit == "л" && toUnit == "мл") return amount * 1000.0;


            return amount;
        }

        private void btnCookAndDeduct_Click(object sender, EventArgs e)
        {
            if (cmbCalcBread.SelectedItem == null || cmbCalcBread.SelectedValue == null)
            {
                MessageBox.Show("Выберите рецепт из списка!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int recipeId = Convert.ToInt32(cmbCalcBread.SelectedValue);
            int quantity = (int)numCalcCount.Value;
            string breadName = cmbCalcBread.Text;

            using var connection = new SqliteConnection(Database.ConnectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT ingredients_json FROM Recipes WHERE id = @id;";
            cmd.Parameters.AddWithValue("@id", recipeId);
            string? json = cmd.ExecuteScalar()?.ToString();

            if (string.IsNullOrEmpty(json)) return;
            var ingredients = JsonSerializer.Deserialize<List<RecipeIngredient>>(json) ?? new List<RecipeIngredient>();


            foreach (var item in ingredients)
            {
                double totalNeeded = item.Amount * quantity;

                using var checkCmd = connection.CreateCommand();
                checkCmd.CommandText = "SELECT stock_quantity, unit FROM Products WHERE LOWER(name) = LOWER(@name);";
                checkCmd.Parameters.AddWithValue("@name", item.Name);

                using var reader = checkCmd.ExecuteReader();
                if (!reader.Read())
                {
                    MessageBox.Show($"Ингредиент «{item.Name}» отсутствует на складе!", "Нехватка сырья", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                double inStock = reader.GetDouble(0);
                string stockUnit = reader.GetString(1);
                double neededInStockUnits = ConvertUnits(totalNeeded, item.Unit, stockUnit);

                if (inStock < neededInStockUnits)
                {
                    MessageBox.Show(
                        $"Недостаточно сырья «{item.Name}»!\nТребуется: {Math.Round(neededInStockUnits, 3)} {stockUnit}\nНа складе: {Math.Round(inStock, 3)} {stockUnit}",
                        "Нехватка сырья",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }
            }


            using var transaction = connection.BeginTransaction();
            try
            {
                foreach (var item in ingredients)
                {
                    double totalNeeded = item.Amount * quantity;

                    using var getUnitCmd = connection.CreateCommand();
                    getUnitCmd.Transaction = transaction;
                    getUnitCmd.CommandText = "SELECT id, unit FROM Products WHERE LOWER(name) = LOWER(@name);";
                    getUnitCmd.Parameters.AddWithValue("@name", item.Name);

                    long prodId = 0;
                    string stockUnit = "г";
                    using (var reader = getUnitCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            prodId = reader.GetInt64(0);
                            stockUnit = reader.GetString(1);
                        }
                    }

                    double deductAmount = Math.Round(ConvertUnits(totalNeeded, item.Unit, stockUnit), 4);

                    using var updateCmd = connection.CreateCommand();
                    updateCmd.Transaction = transaction;
                    updateCmd.CommandText = "UPDATE Products SET stock_quantity = ROUND(stock_quantity - @deduct, 4) WHERE id = @id;";
                    updateCmd.Parameters.AddWithValue("@deduct", deductAmount);
                    updateCmd.Parameters.AddWithValue("@id", prodId);
                    updateCmd.ExecuteNonQuery();
                }

                transaction.Commit();
                MessageBox.Show($"Партия «{breadName}» ({quantity} шт.) успешно приготовлена, сырье списано со склада!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);


                ShowSelectedRecipeGrid();
                LoadWarehouseData();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                MessageBox.Show("Ошибка при списании со склада: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbCalcBread_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cmbCalcBread.SelectedValue != null && cmbCalcBread.SelectedValue is not DataRowView)
                ShowSelectedRecipeGrid();
        }

        private void главноеМенюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HideAllSections();
        }
    }
}
