using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace amireskandari5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'myshopDataSet1.shop' table. You can move, or remove it, as needed.
            this.shopTableAdapter.Fill(this.myshopDataSet1.shop);
            dataGridView1.DataSource = shopBindingSource;
            
        }

        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            if (txt_search.TextLength > 0)
            {
                shopTableAdapter.FillBySearch(myshopDataSet1.shop, int.Parse(txt_search.Text));
            }
            else
            {
                shopTableAdapter.Fill(myshopDataSet1.shop);
            }
        }

        private void txt_name_search_TextChanged(object sender, EventArgs e)
        {
            if (txt_name_search.TextLength > 0)
            {
                shopTableAdapter.FillBy_search_name(myshopDataSet1.shop,(txt_name_search.Text));
            }
            else
            {
                shopTableAdapter.Fill(myshopDataSet1.shop);
            }
        }


        private void button_Registration_Click(object sender, EventArgs e)
        {
            if (txt_add.TextLength > 0 && txt_add_Gheymat.TextLength > 0 && txt_add_name.TextLength > 0 && txt_add_Mojodi.TextLength > 0)
            {
                shopTableAdapter.InsertQuery(int.Parse(txt_add.Text), txt_add_name.Text, int.Parse(txt_add_Gheymat.Text), int.Parse(txt_add_Mojodi.Text));
                shopTableAdapter.Fill(myshopDataSet1.shop);
                
            }
        }

        private void button_update_Click(object sender, EventArgs e)
        {

            if (txt_add.TextLength > 0 && txt_add_Gheymat.TextLength > 0 && txt_add_name.TextLength > 0 && txt_add_Mojodi.TextLength > 0)
            {
                DialogResult a = MessageBox.Show("آیا می‌خواهید رکورد را ویرایش کنید؟", "پیام", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (a == DialogResult.Yes)
                {
                    int kodKala = int.Parse(txt_add.Text);

                    shopTableAdapter.UpdateQuery(
                        txt_add_name.Text,
                        int.Parse(txt_add_Gheymat.Text),
                        int.Parse(txt_add_Mojodi.Text),
                        kodKala
                    );

                    shopTableAdapter.Fill(this.myshopDataSet1.shop);

                    MessageBox.Show("ویرایش انجام شد", "پیام", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("لطفا تمام فیلد ها را کامل کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (txt_add.TextLength > 0)
            {
                DialogResult a = MessageBox.Show("آیا واقعاً می‌خواهید این رکورد حذف شود؟","تأیید حذف",MessageBoxButtons.YesNo,MessageBoxIcon.Warning);

                if (a == DialogResult.Yes)
                {
                    shopTableAdapter.DeleteQuery(int.Parse(txt_add.Text));
                    shopTableAdapter.Fill(this.myshopDataSet1.shop);

                    MessageBox.Show("رکورد با موفقیت حذف شد");

                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            txt_add.Clear();
            txt_add_name.Clear();
            txt_add_Gheymat.Clear();
            txt_add_Mojodi.Clear();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = dataGridView1.CurrentCell.RowIndex;
            txt_add.Text = dataGridView1.Rows[index].Cells[0].Value.ToString();
            txt_add_name.Text = dataGridView1.Rows[index].Cells[1].Value.ToString();
            txt_add_Gheymat.Text = dataGridView1.Rows[index].Cells[2].Value.ToString();
            txt_add_Mojodi.Text = dataGridView1.Rows[index].Cells[3].Value.ToString();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            shopBindingSource.MoveLast();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            shopBindingSource.MoveNext();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            shopBindingSource.MovePrevious();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            shopBindingSource.MoveFirst();
        }




    }
}
