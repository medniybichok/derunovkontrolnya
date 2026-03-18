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
    public partial class TenantsForm : Form
    {
        DataTable table = new DataTable();
        public TenantsForm()
        {
            InitializeComponent();
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("Название", typeof(string));
            table.Columns.Add("Телефон", typeof(string));
            table.Columns.Add("Адрес", typeof(string));
 

            table.Rows.Add(1, "Мослифт", "+7(991)322-15-22", "Москва,Новгородская д.16");
            table.Rows.Add(2, "Валдебрис", "+7(921)213-12-52", "Москва,Алтуфьевское шоссе д.100");
            table.Rows.Add(3, "Озон", "+7(212)641-26-12", "СПБ, Невский проспект д.53");
            dataGridView1.DataSource = table;

        }

        private void TenanrsForm_Load(object sender, EventArgs e)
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

                table.Rows.Add(maxId + 1, "Новый арендатор", "+7(999)000-00-00", "Адрес");
                MessageBox.Show("Добавлено");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка " + ex.Message);
            }
        }

        private void buttonToChange_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var row = dataGridView1.SelectedRows[0];
                int id = (int)row.Cells["ID"].Value;

                foreach (DataRow tableRow in table.Rows)
                {
                    if ((int)tableRow["ID"] == id)
                    {
                        tableRow["Название"] = tableRow["Название"] + " (изменено)";
                        MessageBox.Show("Изменено");
                        break;
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите строку");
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

        private void tenantsDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
