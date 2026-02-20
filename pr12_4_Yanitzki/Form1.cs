using System.Windows.Forms;

namespace pr12_4_Yanitzki
{
    public partial class Form1 : Form
    {
        Room[] rooms = new Room[10];
        int count = 0;
        public Form1()
        {
            InitializeComponent();
            SetupGrid();
        }
        private void SetupGrid()
        {
            dataGridView1.ColumnCount = 7;
            dataGridView1.Columns[0].Name = "Длина";
            dataGridView1.Columns[1].Name = "Ширина";
            dataGridView1.Columns[2].Name = "Высота";
            dataGridView1.Columns[3].Name = "Площадь";
            dataGridView1.Columns[4].Name = "Объем";
            dataGridView1.Columns[5].Name = "Обои (10м)";
            dataGridView1.Columns[6].Name = "Обои (15м)";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (count < 10)
            {
                try
                {
                    double l = Convert.ToDouble(textBox1.Text);
                    double w = Convert.ToDouble(textBox2.Text);
                    double h = Convert.ToDouble(textBox3.Text);
                    int winCount = Convert.ToInt32(textBox4.Text);
                    double winH = Convert.ToDouble(textBox5.Text);
                    double winW = Convert.ToDouble(textBox6.Text);

                    rooms[count] = new Room(l, w, h, winCount, winH, winW);

                    dataGridView1.Rows.Add(
                        rooms[count].Length,
                        rooms[count].Width,
                        rooms[count].Height,
                        rooms[count].GetArea(),
                        rooms[count].GetVolume(),
                        rooms[count].GetWallpaperRolls(10),
                        rooms[count].GetWallpaperRolls(15)
                    );

                    count++;
                    label7.Text = $"Добавлено: {count} из 10";
                }
                catch { MessageBox.Show("Введите корректные числовые данные!"); }
            }
            else
            {
                MessageBox.Show("Массив заполнен (10 объектов)!");
            }
        }
    }
}
