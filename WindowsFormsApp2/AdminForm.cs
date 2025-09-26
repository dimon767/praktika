using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class AdminForm : Form
    {
        private readonly string currentRole;
        private readonly string headerTitle;
        private DataTable employeesTable;
        private DataTable salesTable;
        private DataTable usersTable;
        private DataTable rolesTable;
        private DataTable partnerTypesTable;
        private DataTable productsTable;
        private DataTable partnersTable;
        private DataTable productTypesTable;

        public AdminForm(string headerTitle = "Панель администратора — Управление БД", string role = "Admin")
        {
            InitializeComponent();
            this.headerTitle = headerTitle;
            this.currentRole = role;
            if (!string.IsNullOrWhiteSpace(headerTitle))
            {
                labelTitle.Text = headerTitle;
            }
            bool isManager = string.Equals(currentRole, "Manager", StringComparison.OrdinalIgnoreCase);
            if (isManager)
            {
                // Визуально отключим разрушительные действия для менеджера
                btnAdd.Enabled = true; // оставим активной, но проверим в обработчике для сообщения
                btnEdit.Enabled = true;
                btnDelete.Enabled = true;
            }
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            // Сначала инициализируем данные, затем переключаем селектор,
            // чтобы избежать обращения к null во время события SelectedIndexChanged
            InitializeEmployeesTable();
            BindTable(employeesTable);

            // Переопределяем список таблиц для роли Manager
            if (string.Equals(currentRole, "Manager", StringComparison.OrdinalIgnoreCase))
            {
                comboTables.Items.Clear();
                comboTables.Items.AddRange(new object[] {
                    "Products",
                    "Partners",
                    "PartnerTypes",
                    "ProductTypes",
                    "SalesHistory"
                });
                comboTables.SelectedIndex = 0;
            }
            else
            {
                comboTables.SelectedIndex = 0;
            }
        }

        private void InitializeEmployeesTable()
        {
            employeesTable = new DataTable("Employees");
            employeesTable.Columns.Add("EmployeeID", typeof(int));
            employeesTable.Columns.Add("FullName", typeof(string));
            employeesTable.Columns.Add("Position", typeof(string));
            employeesTable.Columns.Add("Department", typeof(string));
            employeesTable.Columns.Add("HireDate", typeof(DateTime));
            employeesTable.Columns.Add("Salary", typeof(decimal));
            employeesTable.Columns.Add("Phone", typeof(string));
            employeesTable.Columns.Add("Email", typeof(string));

            employeesTable.Rows.Add(1, "Клещицкий Евгений", "Генеральный директор", "Офис", new DateTime(2006, 9, 25), 100000m, "+79516646552", "ek@mail.com");
            employeesTable.Rows.Add(2, "Смирнова Анна", "Менеджер по продажам", "Отдел продаж", new DateTime(2023, 3, 15), 85000m, "+79101112233", "smirnova@company.ru");
            employeesTable.Rows.Add(3, "Кузнецов Дмитрий", "Закупщик", "Отдел закупок", new DateTime(2022, 7, 22), 78000m, "+79112223344", "kuznetsov@company.ru");
            employeesTable.Rows.Add(4, "Васильева Екатерина", "Бухгалтер", "Бухгалтерия", new DateTime(2023, 1, 10), 92000m, "+79123334455", "vasileva@company.ru");
            employeesTable.Rows.Add(5, "Орлов Алексей", "Начальник отдела", "Отдел продаж", new DateTime(2021, 11, 5), 120000m, "+79134445566", "orlov@company.ru");
        }

        private void InitializeSalesTable()
        {
            salesTable = new DataTable("Sales");
            salesTable.Columns.Add("SaleID", typeof(int));
            salesTable.Columns.Add("PartnerID", typeof(int));
            salesTable.Columns.Add("ProductID", typeof(int));
            salesTable.Columns.Add("EmployeeID", typeof(int));
            salesTable.Columns.Add("Quantity", typeof(int));
            salesTable.Columns.Add("SaleDate", typeof(DateTime));

            salesTable.Rows.Add(1, 2, 1, 1, 25, DateTime.Today.AddDays(-5));
            salesTable.Rows.Add(2, 1, 2, 3, 10, DateTime.Today.AddDays(-1));
        }

        private void InitializeUsersTable()
        {
            usersTable = new DataTable("Users");
            usersTable.Columns.Add("RoleID", typeof(int));
            usersTable.Columns.Add("UserID", typeof(int));
            usersTable.Columns.Add("Username", typeof(string));
            usersTable.Columns.Add("CreatedDate", typeof(DateTime));
            usersTable.Columns.Add("Password", typeof(string));
            usersTable.Columns.Add("FullName", typeof(string));
            usersTable.Columns.Add("PartnerID", typeof(int));
            usersTable.Columns.Add("Email", typeof(string));
            usersTable.Columns.Add("Phone", typeof(string));
            usersTable.Columns.Add("IsActive", typeof(bool));
            usersTable.Columns.Add("LastLogin", typeof(DateTime));

            DateTime today = DateTime.Today;
            usersTable.Rows.Add(1, 1, "admin", today, "admin123", "Администратор системы", 1, "admin@master.local", "+79000000001", true, today);
            usersTable.Rows.Add(2, 2, "manager", today, "manager123", "Иванов Иван", 2, "manager@master.local", "+79000000002", true, today);
            usersTable.Rows.Add(3, 3, "supplier", today, "supplier123", "Петров Петр", 3, "supplier@master.local", "+79000000003", false, today);
            usersTable.Rows.Add(4, 4, "partner", today, "partner123", "Сидоров Сидор", 4, "partner@test.local", "+79000000004", true, today);
        }

        private void InitializeRolesTable()
        {
            rolesTable = new DataTable("Roles");
            rolesTable.Columns.Add("RoleID", typeof(int));
            rolesTable.Columns.Add("RoleName", typeof(string));
            rolesTable.Columns.Add("Description", typeof(string));
            rolesTable.Columns.Add("CreatedDate", typeof(DateTime));

            DateTime ts = DateTime.Today.AddHours(11).AddMinutes(12);
            rolesTable.Rows.Add(1, "Admin", "Администратор - полный доступ к системе", ts);
            rolesTable.Rows.Add(2, "Manager", "Менеджер - управление партнерами и продажами", ts);
            rolesTable.Rows.Add(3, "Supplier", "Поставщик - просмотр заказов и поставок", ts);
            rolesTable.Rows.Add(4, "Partner", "Партнер - просмотр своих данных и заказов", ts);
        }

        private void InitializePartnerTypesTable()
        {
            partnerTypesTable = new DataTable("PartnerTypes");
            partnerTypesTable.Columns.Add("PartnerTypeID", typeof(int));
            partnerTypesTable.Columns.Add("TypeName", typeof(string));

            // В порядке как на скрине
            partnerTypesTable.Rows.Add(2, "Дилер");
            partnerTypesTable.Rows.Add(5, "Интернет-магазин");
            partnerTypesTable.Rows.Add(3, "Оптовик");
            partnerTypesTable.Rows.Add(1, "Поставщик");
            partnerTypesTable.Rows.Add(4, "Розничная сеть");
        }

        private void InitializeProductsTable()
        {
            productsTable = new DataTable("Products");
            productsTable.Columns.Add("ProductID", typeof(int));
            productsTable.Columns.Add("ProductName", typeof(string));
            productsTable.Columns.Add("ProductTypeID", typeof(int));

            productsTable.Rows.Add(1, "Ламинат", 2);
            productsTable.Rows.Add(3, "Картон", 2);
        }

        private void InitializePartnersTable()
        {
            partnersTable = new DataTable("Partners");
            partnersTable.Columns.Add("PartnerID", typeof(int));
            partnersTable.Columns.Add("PartnerName", typeof(string));
            partnersTable.Columns.Add("PartnerTypeID", typeof(int));
        }

        private void InitializeProductTypesTable()
        {
            productTypesTable = new DataTable("ProductTypes");
            productTypesTable.Columns.Add("ProductTypeID", typeof(int));
            productTypesTable.Columns.Add("TypeName", typeof(string));
        }

        private void BindTable(DataTable table)
        {
            if (table == null)
            {
                grid.DataSource = null;
                labelMeta.Text = "Данные не загружены";
                return;
            }

            grid.DataSource = table;
            labelMeta.Text = $"Таблица: {table.TableName} | Записей: {table.Rows.Count}";

            if (grid.Columns.Count >= 8)
            {
                grid.Columns[0].HeaderText = "EmployeeID";
                grid.Columns[1].HeaderText = "FullName";
                grid.Columns[2].HeaderText = "Position";
                grid.Columns[3].HeaderText = "Department";
                grid.Columns[4].HeaderText = "HireDate";
                grid.Columns[5].HeaderText = "Salary";
                grid.Columns[6].HeaderText = "Phone";
                grid.Columns[7].HeaderText = "Email";
            }

            // Права редактирования: админ может редактировать всё прямо в таблице
            bool isAdmin = string.Equals(currentRole, "Admin", StringComparison.OrdinalIgnoreCase);
            grid.ReadOnly = !isAdmin;
            grid.AllowUserToAddRows = isAdmin;
        }

        private void comboTables_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboTables.SelectedItem == null)
                return;

            string selected = comboTables.SelectedItem.ToString();
            if (selected == "Employees")
            {
                if (employeesTable == null)
                {
                    InitializeEmployeesTable();
                }
                BindTable(employeesTable);
            }
            else if (selected == "Products")
            {
                if (productsTable == null) InitializeProductsTable();
                BindTable(productsTable);
            }
            else if (selected == "Partners")
            {
                if (partnersTable == null) InitializePartnersTable();
                BindTable(partnersTable);
            }
            else if (selected == "ProductTypes")
            {
                if (productTypesTable == null) InitializeProductTypesTable();
                BindTable(productTypesTable);
            }
            else if (selected == "SalesHistory")
            {
                if (salesTable == null) InitializeSalesTable();
                BindTable(salesTable);
            }
            else if (selected == "Users")
            {
                if (usersTable == null)
                {
                    InitializeUsersTable();
                }
                BindTable(usersTable);
            }
            else if (selected == "Roles")
            {
                if (rolesTable == null)
                {
                    InitializeRolesTable();
                }
                BindTable(rolesTable);
            }
            else if (selected == "PartnerTypes")
            {
                if (partnerTypesTable == null)
                {
                    InitializePartnerTypesTable();
                }
                BindTable(partnerTypesTable);
            }
            else if (selected == "Sales")
            {
                if (salesTable == null)
                {
                    InitializeSalesTable();
                }
                BindTable(salesTable);
            }
            else
            {
                // For uniqueness, show an empty schema preview for other tables
                DataTable placeholder = new DataTable(selected);
                placeholder.Columns.Add("ID", typeof(int));
                placeholder.Columns.Add("Name", typeof(string));
                BindTable(placeholder);
            }
        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            // In a real app you would reload from DB. Here we just refresh binding
            if (grid.DataSource is DataTable table)
            {
                BindTable(table);
            }
        }

        // Open add dialog
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.Equals(currentRole, "Manager", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "У вас нет прав для добавления записей в эту таблицу!",
                    "Доступ запрещен",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            if (comboTables.SelectedItem == null)
                return;

            string selected = comboTables.SelectedItem.ToString();
            if (selected == "Employees")
            {
                using (var dlg = new EmployeeEditForm())
                {
                    dlg.SetTitle("Добавить запись");
                    if (dlg.ShowDialog(this) == DialogResult.OK && dlg.ResultRow != null)
                    {
                        if (employeesTable == null)
                        {
                            InitializeEmployeesTable();
                        }

                        DataRow src = dlg.ResultRow;
                        int nextId = employeesTable.Rows.Count == 0 ? 1 : Convert.ToInt32(employeesTable.Compute("MAX(EmployeeID)", string.Empty)) + 1;
                        employeesTable.Rows.Add(
                            nextId,
                            src["FullName"],
                            src["Position"],
                            src["Department"],
                            src["HireDate"],
                            src["Salary"],
                            src["Phone"],
                            src["Email"]
                        );
                        BindTable(employeesTable);
                    }
                }
            }
            else if (selected == "Sales")
            {
                using (var dlg = new SalesEditForm())
                {
                    dlg.SetTitle("Добавить запись");
                    if (dlg.ShowDialog(this) == DialogResult.OK && dlg.ResultRow != null)
                    {
                        if (salesTable == null)
                        {
                            InitializeSalesTable();
                        }

                        DataRow s = dlg.ResultRow;
                        int nextId = salesTable.Rows.Count == 0 ? 1 : Convert.ToInt32(salesTable.Compute("MAX(SaleID)", string.Empty)) + 1;
                        salesTable.Rows.Add(
                            nextId,
                            s["PartnerID"],
                            s["ProductID"],
                            s["EmployeeID"],
                            s["Quantity"],
                            s["SaleDate"]
                        );
                        BindTable(salesTable);
                    }
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.Equals(currentRole, "Manager", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "У вас нет прав для изменения записей!",
                    "Доступ запрещен",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // Для администратора — включаем редактирование ячейки
            if (grid.CurrentCell != null)
            {
                grid.BeginEdit(true);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.Equals(currentRole, "Manager", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "У вас нет прав для удаления записей!",
                    "Доступ запрещен",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (grid.SelectedRows.Count == 0 || !(grid.DataSource is DataTable table))
                return;

            foreach (DataGridViewRow r in grid.SelectedRows)
            {
                if (r.DataBoundItem is DataRowView view)
                {
                    view.Row.Delete();
                }
            }
            labelMeta.Text = $"Таблица: {table.TableName} | Записей: {table.Rows.Count}";
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            // Открываем окно истории по текущей таблице продаж
            if (salesTable == null)
            {
                InitializeSalesTable();
            }
            using (var frm = new SalesHistoryForm(salesTable, "ТехноМир"))
            {
                frm.ShowDialog(this);
            }
        }

        private void btnCalculator_Click(object sender, EventArgs e)
        {
            using (var calc = new MaterialsCalculatorForm())
            {
                calc.ShowDialog(this);
            }
        }
    }
}


