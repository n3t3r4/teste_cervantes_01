using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;




namespace Cadastro
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            testConnection();
            loadData();
        }

        int idSelect = 0;

        
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                textBox1.Text = CadastroGrid.Rows[e.RowIndex].Cells["campo_texto"].Value.ToString();
                numericUpDown1.Value = Convert.ToDecimal(CadastroGrid.Rows[e.RowIndex].Cells["campo_numerico"].Value);
                idSelect = Convert.ToInt32(CadastroGrid.Rows[e.RowIndex].Cells["campo_numerico"].Value);
                //MessageBox.Show("Id selecionado :" + Convert.ToString(idSelect));
            } 
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }
        private void testConnection()
        {
            try
            {
                using (var conection = database.GetConnection())
                conection.Open();
                MessageBox.Show("Banco de Dados Conectado com Sucesso!");
            } catch (Exception error) {
                MessageBox.Show(@"Erro na conexão com o banco de dados!  
                            
Revise suas credenciais no arquivo database.cs


" + error.Message);
            }
        }

        private void loadData()
        {
            using (var conection = database.GetConnection())
            {
                conection.Open();

                string query = "SELECT id, campo_texto, campo_numerico FROM cadastro ORDER BY id";

                using (var data = new Npgsql.NpgsqlDataAdapter(query, conection))
                {
                    var rawData = new System.Data.DataTable();
                    data.Fill(rawData);
                    CadastroGrid.DataSource = rawData;
                }
            }
        }

        private void clearInput()
        {
            textBox1.Clear();
            numericUpDown1.Value = 0;
            idSelect = 0;
        }

        private void button4_Click(object sender, EventArgs e)
        {

            clearInput();
        
    }

        private void button1_Click(object sender, EventArgs e)
        {
            //idSelect = Convert.ToInt32((int)numericUpDown1.Value);
            //if (idSelect == 0)
            //{
            //    MessageBox.Show("Campo númerico deve ser maior que zero");
            //    return;
            //}
            try
            {
                using (var conection = database.GetConnection())
                {
                    conection.Open();

                    string query = "INSERT INTO cadastro (campo_texto, campo_numerico) VALUES (@texto, @numero)";

                    using (var insertData = new Npgsql.NpgsqlCommand(query, conection))
                    {
                        insertData.Parameters.AddWithValue("@texto", textBox1.Text);
                        insertData.Parameters.AddWithValue("@numero", numericUpDown1.Value);

                        insertData.ExecuteNonQuery();
                    }

                    loadData();
                    MessageBox.Show("Novo Cadastro criado com sucesso!");

                }
            } catch (Exception error)
            {
                MessageBox.Show("Erro ao criar registro :" + error.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            loadData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (idSelect == 0)
            {
                MessageBox.Show("Selecione um registro válido");
                return;
            } 
            try
            {
                using (var conection = database.GetConnection())
                {
                    conection.Open();

                    string query = "UPDATE cadastro SET campo_texto = @texto, campo_numerico = @numero WHERE campo_numerico = @numero";

                    using (var alterData = new Npgsql.NpgsqlCommand(query, conection))
                    {
                        alterData.Parameters.AddWithValue("@texto", textBox1.Text);
                        alterData.Parameters.AddWithValue("@numero", (int)numericUpDown1.Value);
                        alterData.Parameters.AddWithValue("@id", idSelect);

                        alterData.ExecuteNonQuery();
                    }
                }
                clearInput();
                loadData();
                MessageBox.Show("Registro atualizado com sucesso!");
                

            } catch (Exception error)
            {
                MessageBox.Show("Erro ao atualizar o registro : " + error.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (idSelect == 0)
            {
                MessageBox.Show("Selecione um registro válido");
                return;
            }
            var confirm = MessageBox.Show("Tem certeza que deseja excluir este registro?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.No)
            {
                return;
            }
            try
            {
                using (var conection = database.GetConnection())
                {
                    conection.Open();

                    string query = "DELETE FROM cadastro WHERE campo_numerico = @numero";

                    using (var deleteData = new Npgsql.NpgsqlCommand(query, conection))
                    {
                        deleteData.Parameters.AddWithValue("numero", (int)numericUpDown1.Value);
                        deleteData.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Registro Deletado com Sucesso!");
                clearInput();
                loadData();
            } catch (Exception error)
            {
                MessageBox.Show("Erro ao excluir registro : " + error.Message);
            }
        
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
