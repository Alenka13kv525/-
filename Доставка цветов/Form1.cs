using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Доставка_цветов
{
    public partial class Form1 : Form
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=voiti;Integrated Security=True";

        private PictureBox[] pieces;
        private Point[] correctPositions;
        private PictureBox dragging = null;
        private Point startPoint;
        private bool captchaSolved = false;
        private int captchaErrors = 0;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void CreateCaptcha()
        {
            if (panelCaptcha == null) return;

            int imgWidth = 140;
            int imgHeight = 80;

            // Создаём изображение с зелёным фоном
            Bitmap original = new Bitmap(imgWidth, imgHeight);
            using (Graphics g = Graphics.FromImage(original))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                // ЗЕЛЁНЫЙ ФОН
                g.Clear(Color.FromArgb(144, 238, 144));

                Font font = new Font("Arial", 11, FontStyle.Bold);
                string text = "ЦВЕТЫ";

                // Измеряем текст
                SizeF textSize = g.MeasureString(text, font);

                // Вычисляем идеальные координаты для центрирования
                float x = (imgWidth - textSize.Width) / 2;
                float y = (imgHeight - textSize.Height) / 2;

                // Тень (для чёткости)
                g.DrawString(text, font, Brushes.Gray, x + 1, y + 1);

                // Основной текст строго по центру
                g.DrawString(text, font, Brushes.DarkBlue, x, y);

                // Рамка
                g.DrawRectangle(Pens.Black, 2, 2, imgWidth - 4, imgHeight - 4);
            }

            int pieceWidth = 70;
            int pieceHeight = 40;
            pieces = new PictureBox[4];
            correctPositions = new Point[4];

            panelCaptcha.Controls.Clear();

            for (int i = 0; i < 4; i++)
            {
                int row = i / 2;
                int col = i % 2;

                Bitmap piece = new Bitmap(pieceWidth, pieceHeight);
                using (Graphics g = Graphics.FromImage(piece))
                {
                    g.DrawImage(original, 0, 0, new Rectangle(col * pieceWidth, row * pieceHeight, pieceWidth, pieceHeight), GraphicsUnit.Pixel);
                }

                PictureBox pb = new PictureBox();
                pb.Image = piece;
                pb.Size = new Size(pieceWidth, pieceHeight);
                pb.SizeMode = PictureBoxSizeMode.StretchImage;

                // Разбросанные начальные позиции
                pb.Location = new Point(5 + (i * 38), 5 + (i % 2) * 15);
                pb.Cursor = Cursors.Hand;
                pb.Tag = i;

                pb.MouseDown += Pb_MouseDown;
                pb.MouseMove += Pb_MouseMove;
                pb.MouseUp += Pb_MouseUp;

                panelCaptcha.Controls.Add(pb);
                pieces[i] = pb;

                // Правильные позиции (без зазоров)
                correctPositions[i] = new Point(col * pieceWidth, row * pieceHeight);
            }
        }

        private void Pb_MouseDown(object sender, MouseEventArgs e)
        {
            dragging = sender as PictureBox;
            if (dragging != null)
            {
                startPoint = e.Location;
                dragging.BringToFront();
            }
        }

        private void Pb_MouseMove(object sender, MouseEventArgs e)
        {
            if (dragging != null)
            {
                dragging.Left += e.X - startPoint.X;
                dragging.Top += e.Y - startPoint.Y;
            }
        }

        private void Pb_MouseUp(object sender, MouseEventArgs e)
        {
            if (dragging != null)
            {
                int idx = (int)dragging.Tag;
                Point correct = correctPositions[idx];

                // Увеличил зону прилипания до 50 пикселей
                if (Math.Abs(dragging.Left - correct.X) < 50 && Math.Abs(dragging.Top - correct.Y) < 50)
                {
                    dragging.Location = correct;
                    dragging.Left = correct.X;
                    dragging.Top = correct.Y;
                }

                CheckCaptcha();
                dragging = null;
            }
        }

        private void CheckCaptcha()
        {
            bool allCorrect = true;
            for (int i = 0; i < pieces.Length; i++)
            {
                if (pieces[i] == null || pieces[i].Location != correctPositions[i])
                {
                    allCorrect = false;
                    break;
                }
            }

            if (allCorrect && !captchaSolved)
            {
                captchaSolved = true;
                MessageBox.Show("Пазл собран верно!", "Капча");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Авторизация - Служба по доставке цветов";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            if (panelCaptcha != null)
            {
                panelCaptcha.Size = new Size(300, 190);
                CreateCaptcha();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                MessageBox.Show("Введите логин!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите пароль!");
                return;
            }

            if (!captchaSolved)
            {
                captchaErrors++;
                if (captchaErrors >= 3)
                {
                    MessageBox.Show("Вы 3 раза не собрали пазл! Доступ заблокирован.");
                    return;
                }
                MessageBox.Show($"Соберите пазл! Осталось попыток: {3 - captchaErrors}");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT ФИО, Роль, Заблокирован FROM Пользователи WHERE Логин = @login AND Пароль = @password";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", txtLogin.Text);
                        cmd.Parameters.AddWithValue("@password", txtPassword.Text);

                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            bool isBlocked = reader.GetBoolean(2);
                            if (isBlocked)
                            {
                                MessageBox.Show("Вы заблокированы. Обратитесь к администратору.");
                                return;
                            }

                            string fio = reader.GetString(0);
                            string role = reader.GetString(1);

                            MessageBox.Show($"Добро пожаловать, {fio}!");

                            // Скрываем форму авторизации
                            this.Hide();

                            // Открываем окно в зависимости от роли
                            if (role == "Администратор")
                            {
                                Form2 form2 = new Form2();
                                form2.ShowDialog();
                            }
                            else if (role == "Флорист")
                            {
                                Form7 form7 = new Form7();  
                                form7.ShowDialog();
                            }
                            else if (role == "Доставщик")
                            {
                                Form11 form11 = new Form11();  
                                form11.ShowDialog();
                            }

                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Неверный логин или пароль!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка БД: {ex.Message}");
                }
            }
        }

        

        private void panelCaptcha_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
