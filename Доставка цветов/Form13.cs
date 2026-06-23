using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Доставка_цветов
{
    enum RowState3
    {
        Existed,
        New,
        Modified,
        ModifiedNew,
        Deleted
    }


    public partial class Form13 : Form
    {
        DataBase dataBase = new DataBase();

        int selectedRow;

        public Form13()
        {
            InitializeComponent();
        }

        private void CreateColumns()
        {
            dataGridView1.Columns.Add("OrderNumber", "Номер заказа");
            dataGridView1.Columns.Add("ClientAddress", "Адрес");
            dataGridView1.Columns.Add("ClientContacts", "Контактные данные клиента");
            dataGridView1.Columns.Add("ShopAddress", "Адрес магазина");
            dataGridView1.Columns.Add("DeliveryTime", "Время доставки");
            dataGridView1.Columns.Add("OrderStatus", "Статус");
            dataGridView1.Columns.Add("Isnew", String.Empty);
        }

        private void ReadSingleRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetInt32(0), record.GetString(1), record.GetString(2), record.GetString(3), record.GetString(4), record.GetString(5), RowState3.ModifiedNew);
        }

        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();

            string queryString = $"select * from success";

            SqlCommand command = new SqlCommand(queryString, dataBase.GetConnection());

            dataBase.openConnection();

            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                ReadSingleRow(dgw, reader);
            }
            reader.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form11 form11 = new Form11();
            form11.Show();   // Показываем Form11
            this.Hide();    // Скрываем Form12, но не закрываем её, чтобы можно было вернуться
        }

        private void Form13_Load(object sender, EventArgs e)
        {
            CreateColumns();
            RefreshDataGrid(dataGridView1);
        }
    }
}
