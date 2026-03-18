using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace derunov.model
{
    public partial class MallsForm : Form
    {
        DataTable table = new DataTable();
        public MallsForm()
        {
            InitializeComponent();
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("Название", typeof(string));
            table.Columns.Add("Статус", typeof(string));
            table.Columns.Add("Город", typeof(string));
            table.Columns.Add("Стоимость", typeof(decimal));
            table.Columns.Add("Этажи", typeof(int));

            table.Rows.Add(1, "Ривьера", "План", "Москва", 8260042, 4);
            table.Rows.Add(2, "Кабанери", "План", "Спб", 2512342, 7);
            table.Rows.Add(3, "Лакманус", "План", "Дмитров", 23123, 5);
            dataGridView1.DataSource = table;
        }

        private void MallsForm_Load(object sender, EventArgs e)
        {
            
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            MenuForm menu = new MenuForm();
            menu.Show();
            this.Close();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int maxId = 0;
                foreach (DataRow row in table.Rows)
                {
                    if ((int)row["ID"] > maxId)
                        maxId = (int)row["ID"];
                }

                table.Rows.Add(maxId + 1, "Новый ТЦ", "План", "Город", 1000000, 3);
                MessageBox.Show("Добавлено");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка " + ex.Message);
            }
        }

        private void ButtonToChange_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var row = dataGridView1.SelectedRows[0];
                int id = (int)row.Cells["ID"].Value;

                foreach (DataRow tableRow in table.Rows)
                {
                    if ((int)tableRow["ID"] == id)
                    {

                        string status = tableRow["Статус"].ToString();
                        if (status == "План")
                            tableRow["Статус"] = "Строительство";
                        else if (status == "Строительство")
                            tableRow["Статус"] = "Реализация";
                        else if (status == "Реализация")
                            tableRow["Статус"] = "Удален";
                        else
                            tableRow["Статус"] = "План";

                        MessageBox.Show("Изменено!");
                        break;
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите строку!");
            }
        }

        private void buttonDel_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Удалить?!", "Подтверждение",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    var row = dataGridView1.SelectedRows[0];
                    int id = (int)row.Cells["ID"].Value;

                    foreach (DataRow tableRow in table.Rows)
                    {
                        if ((int)tableRow["ID"] == id)
                        {
                            table.Rows.Remove(tableRow);
                            MessageBox.Show("Удалено");
                            break;
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите строку");
            }
        }
    }
}
