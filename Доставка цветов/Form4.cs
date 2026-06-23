using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Доставка_цветов
{
    public partial class Form4 : Form
    {

        string connectionString = @"Data Source=localhost;Initial Catalog=voiti;Integrated Security=True";

        public Form4()
        {
            InitializeComponent();
            this.Load += Form4_Load;
        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();   // Показываем Form2
            this.Hide();    // Скрываем Form3, но не закрываем её, чтобы можно было вернуться
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(maskedTextBox1.Text))
            {
                MessageBox.Show("❌ Введите ФИО клиента!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                maskedTextBox1.Focus();
                return;
            }

            // maskedTextBox2 = Телефон
            if (string.IsNullOrWhiteSpace(maskedTextBox2.Text))
            {
                MessageBox.Show("❌ Введите телефон клиента!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                maskedTextBox2.Focus();
                return;
            }

            // maskedTextBox3 = Адрес доставки (НЕ СУММА!)
            if (string.IsNullOrWhiteSpace(maskedTextBox3.Text))
            {
                MessageBox.Show("❌ Введите адрес доставки!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                maskedTextBox3.Focus();
                return;
            }

            // ========================================
            // ПРОВЕРКА ВРЕМЕНИ (maskedTextBox6)
            // ========================================
            if (string.IsNullOrWhiteSpace(maskedTextBox6.Text) || maskedTextBox6.Text == "  :  ")
            {
                MessageBox.Show("❌ Введите время доставки в формате ЧЧ:ММ!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                maskedTextBox6.Focus();
                return;
            }

            DateTime timeValue;
            if (!DateTime.TryParseExact(maskedTextBox6.Text, "HH:mm", null, System.Globalization.DateTimeStyles.None, out timeValue))
            {
                MessageBox.Show("❌ Введите корректное время в формате ЧЧ:ММ (например, 14:30)!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                maskedTextBox6.Focus();
                maskedTextBox6.SelectAll();
                return;
            }

            // ========================================
            // ПРОВЕРКА СУММЫ (maskedTextBox4)
            // ========================================
            if (string.IsNullOrWhiteSpace(maskedTextBox4.Text))
            {
                MessageBox.Show("❌ Введите сумму заказа!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                maskedTextBox4.Focus();
                return;
            }

            string amountText = maskedTextBox4.Text.Replace(" ", "").Replace(",", ".");

            decimal totalAmount = 0;
            if (!decimal.TryParse(amountText, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out totalAmount))
            {
                MessageBox.Show("❌ Введите корректную сумму (например, 3500 или 3500.50)!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                maskedTextBox4.Focus();
                maskedTextBox4.SelectAll();
                return;
            }

            if (totalAmount <= 0)
            {
                MessageBox.Show("❌ Сумма должна быть больше 0!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                maskedTextBox4.Focus();
                maskedTextBox4.SelectAll();
                return;
            }

            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("❌ Выберите магазин!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox2.Focus();
                return;
            }

            // ========================================
            // СОБИРАЕМ ДАТУ И ВРЕМЯ
            // ========================================
            DateTime deliveryDate = dateTimePicker1.Value.Date;
            DateTime deliveryTime = DateTime.ParseExact(maskedTextBox6.Text, "HH:mm", null);
            DateTime deliveryDateTime = deliveryDate.Date + deliveryTime.TimeOfDay;

            // ========================================
            // СОХРАНЕНИЕ В БАЗУ
            // ========================================

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
                        INSERT INTO [dbo].[Orders] (
                            [ClientName],
                            [ClientPhone],
                            [DeliveryAddress],
                            [DeliveryTime],
                            [ShopID],
                            [ShopAddress],
                            [OrderStatus],
                            [TotalAmount]
                        ) VALUES (
                            @ClientName,
                            @ClientPhone,
                            @DeliveryAddress,
                            @DeliveryTime,
                            @ShopID,
                            @ShopAddress,
                            @OrderStatus,
                            @TotalAmount
                        )";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ClientName", maskedTextBox1.Text);
                        cmd.Parameters.AddWithValue("@ClientPhone", maskedTextBox2.Text);
                        cmd.Parameters.AddWithValue("@DeliveryAddress", maskedTextBox3.Text); // АДРЕС!
                        cmd.Parameters.AddWithValue("@DeliveryTime", deliveryDateTime);
                        cmd.Parameters.AddWithValue("@ShopID", comboBox2.SelectedValue);
                        cmd.Parameters.AddWithValue("@ShopAddress", comboBox2.Text);
                        cmd.Parameters.AddWithValue("@OrderStatus", comboBox1.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("✅ Заказ успешно создан!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            maskedTextBox1.Clear(); // Клиент
            maskedTextBox2.Clear(); // Телефон
            maskedTextBox3.Clear(); // Адрес доставки
            maskedTextBox4.Text = ""; // Сумма
            dateTimePicker1.Text = DateTime.Now.ToString("dd.MM.yyyy"); // Дата
            maskedTextBox6.Text = DateTime.Now.ToString("HH:mm"); // Время
            dateTimePicker1.Value = DateTime.Now.AddDays(1); // ✅ ИСПРАВЛЕНО!
            comboBox1.SelectedIndex = 0;
            maskedTextBox1.Focus();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            this.Text = "Добавление нового заказа";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Убираем маску у суммы
            if (maskedTextBox4 != null)
            {
                maskedTextBox4.Mask = "";
                maskedTextBox4.Text = "";
                maskedTextBox4.TextAlign = HorizontalAlignment.Left; // ← ЛЕВЫЙ КРАЙ
            }

            // Настраиваем время
            if (maskedTextBox6 != null)
            {
                maskedTextBox6.Mask = "00:00";
                maskedTextBox6.Text = DateTime.Now.ToString("HH:mm");
                maskedTextBox6.TextAlign = HorizontalAlignment.Left; // ← ЛЕВЫЙ КРАЙ
            }

            // Заполняем ComboBox статусов
            if (comboBox1 != null)
            {
                comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
                comboBox1.Items.AddRange(new string[] {
                    "Ожидает оплаты",
                    "Оплачен",
                    "В работе",
                    "Готов к доставке",
                    "Доставлен",
                    "Возврат"
                });
                comboBox1.SelectedIndex = 0;
            }

            // Заполняем ComboBox магазинов
            if (comboBox2 != null)
            {
                comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
                LoadShops();
            }

            // Настройка DateTimePicker
            if (dateTimePicker1 != null)
            {
                dateTimePicker1.Format = DateTimePickerFormat.Short;
                dateTimePicker1.Value = DateTime.Now.AddDays(1);
            }
        }

        private void LoadShops()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT [ShopID], [ShopAddress] FROM [dbo].[Shops] ORDER BY [ShopAddress]";

                    SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    comboBox2.DataSource = dt;
                    comboBox2.DisplayMember = "ShopAddress";
                    comboBox2.ValueMember = "ShopID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка загрузки магазинов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void maskedTextBox3_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }
    }
}
