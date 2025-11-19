using System;
using System.Data;
using System.Windows.Forms;

namespace _67
{
    public partial class Form1 : Form
    {
        private DataTable clientsTable;
        private DataTable projectsTable;

        public Form1()
        {
            InitializeComponent();
            InitializeClientsTable();
            InitializeProjectsTable();

            // Привязываем обработчики, если не назначены в Designer
            btnAddClient.Click += btnAddClient_Click;
            btnEditClient.Click += btnEditClient_Click;
            btnDeleteClient.Click += btnDeleteClient_Click;
            btnAddProject.Click += btnAddProject_Click;
            btnEditProject.Click += btnEditProject_Click;
            btnDeleteProject.Click += btnDeleteProject_Click;

            // Подписываемся на CheckedChanged у checkBox1 — сортировка по Budget
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
        }

        private void InitializeClientsTable()
        {
            clientsTable = new DataTable("Clients");
            clientsTable.Columns.Add("ID", typeof(int));
            clientsTable.Columns.Add("Name", typeof(string));
            clientsTable.Columns.Add("Phone", typeof(string));

            // 3–4 записи
            clientsTable.Rows.Add(1, "ООО «Альфа»", "+7(4212)123-456");
            clientsTable.Rows.Add(2, "ИП Иванов", "+7(4212)234-567");
            clientsTable.Rows.Add(3, "ЗАО «Бета»", "+7(4212)345-678");
            clientsTable.Rows.Add(4, "ИП Петров", "+7(4212)456-789");

            dataGridViewClients.DataSource = clientsTable;
        }

        private void InitializeProjectsTable()
        {
            projectsTable = new DataTable("Projects");
            projectsTable.Columns.Add("ID", typeof(int));
            projectsTable.Columns.Add("ClientID", typeof(int));
            projectsTable.Columns.Add("ProjectName", typeof(string));
            projectsTable.Columns.Add("Budget", typeof(decimal));

            // 3–4 записи
            projectsTable.Rows.Add(1, 1, "Кампания баннеров", 70000m);
            projectsTable.Rows.Add(2, 2, "Соцсети + таргет", 50000m);
            projectsTable.Rows.Add(3, 3, "Комплексная реклама", 90000m);

            dataGridViewProjects.DataSource = projectsTable;
        }

        // Кнопка Добавить клиента
        private void btnAddClient_Click(object sender, EventArgs e)
        {
            int id = clientsTable.Rows.Count + 1;
            clientsTable.Rows.Add(id, "Новый клиент", "000-000");
        }

        // Кнопка Изменить клиента
        private void btnEditClient_Click(object sender, EventArgs e)
        {
            if (dataGridViewClients.CurrentRow?.DataBoundItem is DataRowView drv)
            {
                drv.Row["Name"] = "Изменено";
                drv.Row["Phone"] = "111-111";
            }
        }

        // Кнопка Удалить клиента
        private void btnDeleteClient_Click(object sender, EventArgs e)
        {
            if (dataGridViewClients.CurrentRow?.DataBoundItem is DataRowView drv)
            {
                // Удаляем из DataTable — корректно обновляет привязанный DataGridView
                drv.Row.Delete();
            }
        }

        // Кнопки для проектов
        private void btnAddProject_Click(object sender, EventArgs e)
        {
            int id = projectsTable.Rows.Count + 1;
            projectsTable.Rows.Add(id, 1, "Новый проект", 10000m);
        }

        private void btnEditProject_Click(object sender, EventArgs e)
        {
            if (dataGridViewProjects.CurrentRow?.DataBoundItem is DataRowView drv)
            {
                drv.Row["ProjectName"] = "Изменено";
                drv.Row["Budget"] = 12345m;
            }
        }

        private void btnDeleteProject_Click(object sender, EventArgs e)
        {
            if (dataGridViewProjects.CurrentRow?.DataBoundItem is DataRowView drv)
            {
                drv.Row.Delete();
            }
        }

        // Обработчик для checkBox1: сортирует проекты по Budget от большего к меньшему
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (projectsTable == null)
                return;

            // Сортировка выполняется через DefaultView.Sort
            projectsTable.DefaultView.Sort = checkBox1.Checked ? "Budget DESC" : string.Empty;

            // Обновляем источник отображения на случай, если DataGridView привязан не к DefaultView напрямую
            dataGridViewProjects.Refresh();
        }
    }
}
