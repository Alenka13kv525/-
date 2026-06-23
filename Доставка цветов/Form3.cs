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
    enum RowState1
    {
        Existed,
        New,
        Modified,
        ModifiedNew,
        Deleted
    }


    public partial class Form3 : Form
    {
        DataBase dataBase = new DataBase();

        int selectedRow;

        public Form3()
        {
            InitializeComponent();
            this.Load += Form3_Load;
        }

        private void CreateColumns()
        {
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("OrderNumber", "№ заказа");
            dataGridView1.Columns.Add("ClientName", "Клиент");
            dataGridView1.Columns.Add("ClientPhone", "Телефон");
            dataGridView1.Columns.Add("DeliveryAddress", "Адрес доставки");
            dataGridView1.Columns.Add("DeliveryTime", "Время доставки");
            dataGridView1.Columns.Add("DeliveryDate", "Дата");
            dataGridView1.Columns.Add("ShopAddress", "Адрес магазина");
            dataGridView1.Columns.Add("OrderStatus", "Статус");
            dataGridView1.Columns.Add("TotalAmount", "Сумма");
            dataGridView1.Columns.Add("IsNew", String.Empty);

            // Скрываем колонку IsNew
            dataGridView1.Columns["IsNew"].Visible = false;
        }

        private void ReadSingleRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(
                record.GetInt32(0),                 // OrderNumber
                record.GetString(1),                // ClientName
                record.GetString(2),                // ClientPhone
                record.GetString(3),                // DeliveryAddress
                Convert.ToDateTime(record[4]).ToString("HH:mm"), // DeliveryTime (только время)
                Convert.ToDateTime(record[4]).ToString("dd.MM.yyyy"), // DeliveryDate (только дата)
                record.GetString(5),                // ShopAddress
                record.GetString(6),                // OrderStatus
                record.GetDecimal(7),               // TotalAmount
                RowState.ModifiedNew
            );
        }

        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();

            // ТОЛЬКО АКТИВНЫЕ ЗАКАЗЫ (Оплачен, В работе, Готов к доставке)
            string queryString = @"
                SELECT 
                    [OrderID],
                    [ClientName],
                    [ClientPhone],
                    [DeliveryAddress],
                    [DeliveryTime],
                    [ShopAddress],
                    [OrderStatus],
                    [TotalAmount]
                FROM [dbo].[Orders]
                WHERE [OrderStatus] IN (N'Оплачен', N'В работе', N'Готов к доставке')
                ORDER BY [DeliveryTime]";

            SqlCommand command = new SqlCommand(queryString, dataBase.GetConnection());

            dataBase.openConnection();

            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                ReadSingleRow(dgw, reader);
            }
            reader.Close();

            dataBase.closeConnection();

            // Подсчёт количества заказов
            dataGridView1.ClearSelection();
        }



        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();   // Показываем Form2
            this.Hide();    // Скрываем Form3, но не закрываем её, чтобы можно было вернуться
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            CreateColumns();
            RefreshDataGrid(dataGridView1);
        }
    }
}
