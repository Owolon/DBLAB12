using System;
using System.Data;
using System.Configuration;
using Microsoft.Office.Interop.Word;
using Microsoft.Office.Interop.Excel;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LAB11
{
    public partial class Form1 : Form
    {
        private SqlConnection connection;
        private SqlDataAdapter adapter;
        private string databaseName = "ComputerShopDB";

        public Form1()
        {
            InitializeComponent();
        }

        private void CreateDatabaseIfNotExists(String connectionString, string databaseName)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string forceDropDatabase = $@"
                -- Переключаемся на master
                USE master;
                
                -- Проверяем, существует ли база
                IF EXISTS (SELECT name FROM sys.databases WHERE name = N'{databaseName}')
                BEGIN
                    -- Завершаем все соединения с базой
                    DECLARE @sql NVARCHAR(MAX) = N'';
                    SELECT @sql = @sql + 'KILL ' + CAST(session_id AS NVARCHAR(10)) + ';'
                    FROM sys.dm_exec_sessions
                    WHERE database_id = DB_ID(N'{databaseName}');
                    
                    EXEC sp_executesql @sql;
                    
                    -- Удаляем базу
                    DROP DATABASE [{databaseName}];
                END
            ";

                    SqlCommand cmd = new SqlCommand(forceDropDatabase, conn);
                    cmd.ExecuteNonQuery();

                    string createDbQuery = $"CREATE DATABASE [{databaseName}]";
                    cmd = new SqlCommand(createDbQuery, conn);
                    cmd.ExecuteNonQuery();

                    conn.Close();
                }

                CreateTablesAndData(connectionString);

                MessageBox.Show("База данных и таблицы успешно созданы!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании БД: {ex.Message}\n\n" +
                    "Попробуйте выполнить удаление вручную через SQL Server Management Studio.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateTablesAndData(String connectionString)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string checkTableQuery = @"
                    SELECT COUNT(*) FROM information_schema.tables 
                    WHERE table_name = 'Products'";

                SqlCommand cmd = new SqlCommand(checkTableQuery, connection);
                int tableExists = (int)cmd.ExecuteScalar();

                if (tableExists > 0)
                {

                    DialogResult result = MessageBox.Show(
                        "База данных уже существует. Пересоздать таблицы? (Все данные будут удалены)",
                        "Подтверждение",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        string dropTablesQuery = @"
                    IF OBJECT_ID('OrderItems', 'U') IS NOT NULL DROP TABLE OrderItems;
                    IF OBJECT_ID('Orders', 'U') IS NOT NULL DROP TABLE Orders;
                    IF OBJECT_ID('Products', 'U') IS NOT NULL DROP TABLE Products;
                    IF OBJECT_ID('Clients', 'U') IS NOT NULL DROP TABLE Clients;
                    IF OBJECT_ID('Categories', 'U') IS NOT NULL DROP TABLE Categories;
                    IF OBJECT_ID('Manufacturers', 'U') IS NOT NULL DROP TABLE Manufacturers;
                ";
                        cmd = new SqlCommand(dropTablesQuery, connection);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Старые таблицы удалены. Создаём новые...", "Информация",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        connection.Close();
                        return;
                    }
                }

                string createTablesQuery = @"
                    -- Таблица категорий
                    CREATE TABLE Categories (
                        category_id INT IDENTITY(1,1) PRIMARY KEY,
                        category_name NVARCHAR(50) NOT NULL UNIQUE,
                        description NVARCHAR(200)
                    );
                    
                    -- Таблица производителей
                    CREATE TABLE Manufacturers (
                        manufacturer_id INT IDENTITY(1,1) PRIMARY KEY,
                        manufacturer_name NVARCHAR(100) NOT NULL UNIQUE,
                        country NVARCHAR(50)
                    );
                    
                    -- Таблица товаров
                    CREATE TABLE Products (
                        product_id INT IDENTITY(1,1) PRIMARY KEY,
                        product_name NVARCHAR(100) NOT NULL,
                        price DECIMAL(10,2) NOT NULL,
                        stock_quantity INT DEFAULT 0,
                        category_id INT FOREIGN KEY REFERENCES Categories(category_id),
                        manufacturer_id INT FOREIGN KEY REFERENCES Manufacturers(manufacturer_id)
                    );
                    
                    -- Таблица клиентов
                    CREATE TABLE Clients (
                        client_id INT IDENTITY(1,1) PRIMARY KEY,
                        first_name NVARCHAR(50) NOT NULL,
                        last_name NVARCHAR(50) NOT NULL,
                        email NVARCHAR(100),
                        phone NVARCHAR(20),
                        registration_date DATETIME DEFAULT GETDATE()
                    );
                    
                    -- Таблица заказов
                    CREATE TABLE Orders (
                        order_id INT IDENTITY(1,1) PRIMARY KEY,
                        client_id INT FOREIGN KEY REFERENCES Clients(client_id),
                        order_date DATETIME DEFAULT GETDATE(),
                        total_amount DECIMAL(10,2) DEFAULT 0
                    );
                    
                    -- Таблица позиций заказа
                    CREATE TABLE OrderItems (
                        order_item_id INT IDENTITY(1,1) PRIMARY KEY,
                        order_id INT FOREIGN KEY REFERENCES Orders(order_id),
                        product_id INT FOREIGN KEY REFERENCES Products(product_id),
                        quantity INT NOT NULL,
                        price DECIMAL(10,2) NOT NULL
                    );
                ";

                cmd = new SqlCommand(createTablesQuery, connection);
                cmd.ExecuteNonQuery();

                string insertDataQuery = @"
                    -- Категории
                    INSERT INTO Categories (category_name, description) VALUES
                    (N'Процессоры', N'Центральные процессоры'),
                    (N'Видеокарты', N'Графические ускорители'),
                    (N'Материнские платы', N'Системные платы'),
                    (N'Оперативная память', N'Модули RAM'),
                    (N'SSD накопители', N'Твердотельные накопители'),
                    (N'Готовые ПК', N'Собранные компьютеры');
                    
                    -- Производители
                    INSERT INTO Manufacturers (manufacturer_name, country) VALUES
                    ('Intel', N'США'),
                    ('AMD', N'США'),
                    ('NVIDIA', N'США'),
                    ('ASUS', N'Тайвань'),
                    ('Gigabyte', N'Тайвань'),
                    ('MSI', N'Тайвань'),
                    ('Kingston', N'США'),
                    ('Samsung', N'Южная Корея');
                    
                    -- Товары
                    INSERT INTO Products (product_name, price, stock_quantity, category_id, manufacturer_id) VALUES
                    ('Intel Core i9-13900K', 58000, 15, 1, 1),
                    ('Intel Core i7-13700K', 35000, 25, 1, 1),
                    ('AMD Ryzen 9 7950X', 60000, 10, 1, 2),
                    ('AMD Ryzen 7 7800X3D', 42000, 20, 1, 2),
                    ('NVIDIA RTX 4090', 180000, 8, 2, 3),
                    ('NVIDIA RTX 4080', 120000, 12, 2, 3),
                    ('ASUS ROG Maximus Z790', 45000, 10, 3, 4),
                    ('Gigabyte B650 Aorus', 22000, 18, 3, 5),
                    ('MSI B760 Tomahawk', 18000, 15, 3, 6),
                    ('Kingston Fury 32GB', 12000, 30, 4, 7),
                    ('Samsung 980 Pro 1TB', 15000, 25, 5, 8),
                    ('Gaming PC Ultra', 250000, 5, 6, 4),
                    ('Gaming PC Pro', 150000, 8, 6, 5);
                    
                    -- Клиенты
                    INSERT INTO Clients (first_name, last_name, email, phone) VALUES
                    (N'Иван', N'Петров', 'ivan@mail.ru', '+7-999-123-4567'),
                    (N'Мария', N'Сидорова', 'maria@mail.ru', '+7-999-234-5678'),
                    (N'Алексей', N'Иванов', 'alex@mail.ru', '+7-999-345-6789'),
                    (N'Елена', N'Козлова', 'elena@mail.ru', '+7-999-456-7890'),
                    (N'Дмитрий', N'Смирнов', 'dmitry@mail.ru', '+7-999-567-8901');
                    
                    -- Заказы
                    INSERT INTO Orders (client_id, order_date, total_amount) VALUES
                    (1, '2024-01-15', 0),
                    (2, '2024-01-20', 0),
                    (3, '2024-02-10', 0),
                    (1, '2024-02-25', 0),
                    (4, '2024-03-05', 0),
                    (5, '2024-03-12', 0);
                    
                    -- Позиции заказов
                    INSERT INTO OrderItems (order_id, product_id, quantity, price) VALUES
                    (1, 2, 1, 35000),
                    (1, 6, 1, 120000),
                    (2, 3, 1, 60000),
                    (3, 5, 1, 180000),
                    (3, 7, 1, 45000),
                    (4, 4, 1, 42000),
                    (4, 8, 1, 22000),
                    (5, 12, 1, 250000),
                    (6, 1, 1, 58000),
                    (6, 5, 1, 180000);
                    
                    -- Обновляем суммы заказов
                    UPDATE Orders SET total_amount = (
                        SELECT SUM(quantity * price) 
                        FROM OrderItems 
                        WHERE OrderItems.order_id = Orders.order_id
                    );
                ";

                cmd = new SqlCommand(insertDataQuery, connection);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Таблицы и данные успешно созданы!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                connection.Close();
            }
        }

        private void DisplayProductsWithManufacturers()
        {
            try
            {
                System.Data.DataTable dt = new System.Data.DataTable();
                string query = @"SELECT 
                                    p.product_name AS Название,
                                    p.price AS Цена,
                                    p.stock_quantity AS Наличие,
                                    c.category_name AS Категория,
                                    m.manufacturer_name AS Производитель
                                FROM Products p
                                INNER JOIN Categories c ON p.category_id = c.category_id
                                INNER JOIN Manufacturers m ON p.manufacturer_id = m.manufacturer_id";

                adapter = new SqlDataAdapter(query, connection);
                adapter.Fill(dt);
                DataTable.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
                if (connection.State == ConnectionState.Open) connection.Close();
            }
        }

        private void DisplayClientsWithOrders()
        {
            try
            {
                System.Data.DataTable dt = new System.Data.DataTable();
                string query = @"SELECT 
                                    c.first_name AS Имя,
                                    c.last_name AS Фамилия,
                                    c.phone AS Телефон,
                                    o.order_id AS НомерЗаказа,
                                    o.order_date AS ДатаЗаказа,
                                    o.total_amount AS Сумма
                                FROM Clients c
                                LEFT JOIN Orders o ON c.client_id = o.client_id
                                ORDER BY c.last_name";

                adapter = new SqlDataAdapter(query, connection);
                adapter.Fill(dt);
                DataTable.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
                if (connection.State == ConnectionState.Open) connection.Close();
            }
        }


        private void DisplayOrderDetails()
        {
            try
            {
                System.Data.DataTable dt = new System.Data.DataTable();
                string query = @"SELECT 
                                    o.order_id AS НомерЗаказа,
                                    c.last_name AS Клиент,
                                    p.product_name AS Товар,
                                    oi.quantity AS Количество,
                                    oi.price AS Цена,
                                    (oi.quantity * oi.price) AS Итого,
                                    o.order_date AS Дата
                                FROM Orders o
                                JOIN Clients c ON o.client_id = c.client_id
                                JOIN OrderItems oi ON o.order_id = oi.order_id
                                JOIN Products p ON oi.product_id = p.product_id
                                ORDER BY o.order_date DESC";

                adapter = new SqlDataAdapter(query, connection);
                adapter.Fill(dt);
                DataTable.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
                if (connection.State == ConnectionState.Open) connection.Close();
            }
        }

        private void DisplayClientTotalSpent()
        {
            try
            {
                System.Data.DataTable dt = new System.Data.DataTable();
                string query = @"SELECT 
                                    c.last_name AS Фамилия,
                                    c.first_name AS Имя,
                                    c.phone AS Телефон,
                                    COUNT(o.order_id) AS КоличествоЗаказов,
                                    ISNULL(SUM(o.total_amount), 0) AS ВсегоПотрачено
                                FROM Clients c
                                LEFT JOIN Orders o ON c.client_id = o.client_id
                                GROUP BY c.client_id, c.last_name, c.first_name, c.phone
                                ORDER BY ВсегоПотрачено DESC";

                adapter = new SqlDataAdapter(query, connection);
                adapter.Fill(dt);
                DataTable.DataSource = dt;

                if (DataTable.Columns["ВсегоПотрачено"] != null)
                {
                    DataTable.Columns["ВсегоПотрачено"].DefaultCellStyle.Format = "C2";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
                if (connection.State == ConnectionState.Open) connection.Close();
            }
        }

        private void DisplaySalesByCategory()
        {
            try
            {
                System.Data.DataTable dt = new System.Data.DataTable();
                string query = @"SELECT 
                                    cat.category_name AS Категория,
                                    COUNT(DISTINCT o.order_id) AS КоличествоЗаказов,
                                    SUM(oi.quantity) AS Продано,
                                    ISNULL(SUM(oi.quantity * oi.price), 0) AS ОбщаяВыручка
                                FROM Categories cat
                                JOIN Products p ON cat.category_id = p.category_id
                                JOIN OrderItems oi ON p.product_id = oi.product_id
                                JOIN Orders o ON oi.order_id = o.order_id
                                GROUP BY cat.category_id, cat.category_name
                                ORDER BY ОбщаяВыручка DESC";

                adapter = new SqlDataAdapter(query, connection);
                adapter.Fill(dt);
                DataTable.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
                if (connection.State == ConnectionState.Open) connection.Close();
            }
        }

        private void FilterByCategory()
        {
            string category = txtCategoryFilter.Text.Trim();
            if (string.IsNullOrEmpty(category))
            {
                MessageBox.Show("Введите категорию для поиска!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                connection.Open();
                System.Data.DataTable dt = new System.Data.DataTable();
                string query = @"SELECT 
                                    p.product_name AS Название,
                                    p.price AS Цена,
                                    p.stock_quantity AS Наличие,
                                    c.category_name AS Категория,
                                    m.manufacturer_name AS Производитель
                                FROM Products p
                                JOIN Categories c ON p.category_id = c.category_id
                                JOIN Manufacturers m ON p.manufacturer_id = m.manufacturer_id
                                WHERE c.category_name LIKE @Category";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@Category", "%" + category + "%");
                adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dt);
                DataTable.DataSource = dt;
                connection.Close();

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("По вашему запросу ничего не найдено.",
                        "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при фильтрации: " + ex.Message);
                if (connection.State == ConnectionState.Open) connection.Close();
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            connection = new SqlConnection(connectionString);

            CreateDatabaseIfNotExists(connectionString, databaseName);
            DisplayProductsWithManufacturers();
        }

        private void ExportToWord()
        {
            // 1. Проверяем, есть ли данные для экспорта
            if (DataTable.Rows.Count == 0)
            {
                MessageBox.Show("В таблице нет данных для экспорта в Word.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Засекаем время, чтобы не закрыть приложение раньше времени
            Cursor.Current = Cursors.WaitCursor;
            try
            {
                // 3. Создаем экземпляр Word
                Microsoft.Office.Interop.Word.Application wordApp = new Microsoft.Office.Interop.Word.Application();
                wordApp.Visible = true; // Делаем Word видимым

                // 4. Создаем новый документ
                Microsoft.Office.Interop.Word.Document doc = wordApp.Documents.Add();

                // 5. Формируем строку для "шапки" таблицы (заголовки столбцов)
                string headerText = "";
                for (int i = 0; i < DataTable.Columns.Count; i++)
                {
                    headerText += DataTable.Columns[i].HeaderText;
                    // Добавляем табуляцию, если это не последний столбец
                    if (i < DataTable.Columns.Count - 1)
                        headerText += "\t";
                }

                // Вставляем заголовки и делаем их жирными
                Microsoft.Office.Interop.Word.Paragraph headerParagraph = doc.Paragraphs.Add();
                headerParagraph.Range.Text = headerText;
                headerParagraph.Range.Bold = 1;
                headerParagraph.Range.InsertParagraphAfter(); // Переход на новую строку

                // 6. Добавляем данные из DataGridView в документ, строка за строкой
                for (int i = 0; i < DataTable.Rows.Count; i++)
                {
                    string rowText = "";
                    for (int j = 0; j < DataTable.Columns.Count; j++)
                    {
                        // Безопасно получаем значение ячейки
                        string cellValue = DataTable.Rows[i].Cells[j].Value?.ToString() ?? "";
                        rowText += cellValue;

                        // Добавляем табуляцию, если это не последний столбец
                        if (j < DataTable.Columns.Count - 1)
                            rowText += "\t";
                    }

                    // Вставляем строку данных
                    Microsoft.Office.Interop.Word.Paragraph dataParagraph = doc.Paragraphs.Add();
                    dataParagraph.Range.Text = rowText;
                    dataParagraph.Range.InsertParagraphAfter();
                }

                // 7. Преобразуем весь набранный текст в таблицу
                //    Это основной объект Range, который мы будем конвертировать
                object oEndOfDoc = "\\endofdoc"; /* Специальная закладка, указывающая на конец документа */
                Microsoft.Office.Interop.Word.Range wrdRng = doc.Bookmarks.get_Item(ref oEndOfDoc).Range;

                //    Создаем еще один объект Range для выделения всего текста
                object oStart = doc.Content.Start;
                object oEnd = doc.Content.End;
                Microsoft.Office.Interop.Word.Range fullRange = doc.Range(ref oStart, ref oEnd);

                //    Конвертируем текст, разделенный табуляцией, в таблицу
                fullRange.ConvertToTable(Separator: Microsoft.Office.Interop.Word.WdTableFieldSeparator.wdSeparateByTabs,
                                         NumRows: DataTable.Rows.Count + 1, // +1 для строки с заголовками
                                         NumColumns: DataTable.Columns.Count);

                // 8. (Опционально) Автоматически подгоняем ширину столбцов под содержимое
                doc.Tables[1].AutoFitBehavior(Microsoft.Office.Interop.Word.WdAutoFitBehavior.wdAutoFitContent);

                MessageBox.Show("Экспорт в Word успешно выполнен!", "Готово",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при экспорте в Word: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void ExportToExcel()
        {
            if (DataTable.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {

                Microsoft.Office.Interop.Excel.Application excelApp = new Microsoft.Office.Interop.Excel.Application();
                Microsoft.Office.Interop.Excel.Workbook workbook = excelApp.Workbooks.Add();
                Microsoft.Office.Interop.Excel.Worksheet worksheet = (Worksheet)workbook.ActiveSheet;

                excelApp.Visible = true;
                worksheet.Name = "ComputerShop Report";

                for (int i = 1; i <= DataTable.Columns.Count; i++)
                {
                    worksheet.Cells[1, i] = DataTable.Columns[i - 1].HeaderText;
                    ((Microsoft.Office.Interop.Excel.Range)worksheet.Cells[1, i]).Font.Bold = true;
                    ((Microsoft.Office.Interop.Excel.Range)worksheet.Cells[1, i]).Interior.Color =
                        System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightGray);
                }

                for (int i = 0; i < DataTable.Rows.Count; i++)
                {
                    for (int j = 0; j < DataTable.Columns.Count; j++)
                    {
                        if (DataTable.Rows[i].Cells[j].Value != null)
                        {
                            worksheet.Cells[i + 2, j + 1] = DataTable.Rows[i].Cells[j].Value.ToString();
                        }
                    }
                }

                worksheet.Columns.AutoFit();

                MessageBox.Show("Экспорт в Excel успешно выполнен!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при экспорте: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnShowReport_Click(object sender, EventArgs e)
        {
            if (cmbReports.SelectedItem == null)
            {
                MessageBox.Show("Выберите отчёт!");
                return;
            }

            string selected = cmbReports.SelectedItem.ToString();

            switch (selected)
            {
                case "1. Товары с производителями":
                    DisplayProductsWithManufacturers();
                    break;
                case "2. Клиенты и их заказы":
                    DisplayClientsWithOrders();
                    break;
                case "3. Детали заказов":
                    DisplayOrderDetails();
                    break;
                case "4. Сумма покупок по клиентам":
                    DisplayClientTotalSpent();
                    break;
                case "5. Продажи по категориям":
                    DisplaySalesByCategory();
                    break;
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ExportToExcel();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            FilterByCategory();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtCategoryFilter.Text = "";
            DisplayProductsWithManufacturers();
            cmbReports.SelectedIndex = 0;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ExportToWord();
        }
    }
}