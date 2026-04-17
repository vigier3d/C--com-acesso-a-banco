using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;


//Teixeira, Brenda e kaylanne (vcs serão meus ajudantes hoje e podem andar na sala para ajudar)
using Npgsql; //1) declare a variavel de controle do banco


namespace WindowsFormsApplication5
{
    public partial class Form1 : Form
    {
        //2) declare as variaveis de controle
        static string serverName = "127.0.0.1";           //localhost
        static string port = "5432";        //porta default
        static string userName = "postgres"; //nome do administrador
        static string password = "pgadmin";    //senha do administrador
        static string databaseName = "aluno"; //nome do banco de dados
        NpgsqlConnection pgsqlConnection = null;
        string connString = null;

        public Form1()
        {
            InitializeComponent();
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            


       
       
        }

        private void button1_Click(object sender, EventArgs e)
        {
            connString = String.Format("Server={0};Port={1};User Id={2};Password={3};Database={4};", serverName, port, userName, password, databaseName);
            DataTable dt = new DataTable();

           
                using (pgsqlConnection = new NpgsqlConnection(connString))
                {
                    // abre a conexão com o PgSQL e define a instrução SQL
                    pgsqlConnection.Open();
                    string cmdinserir = "INSERT INTO nota(nome, portugues, matematica) VALUES ('" +textBox1.Text+"', '"+textBox2.Text +" ', '"+textBox3.Text+ "');";

                    using (NpgsqlDataAdapter Adpt = new NpgsqlDataAdapter(cmdinserir, pgsqlConnection))
                    {
                        Adpt.Fill(dt);
                    }


                    pgsqlConnection.Close(); 
                }

            }

            

        

        private void button2_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            connString = String.Format("Server={0};Port={1};User Id={2};Password={3};Database={4};", serverName, port, userName, password, databaseName);
            DataTable dt = new DataTable();

            
                using (NpgsqlConnection pgsqlConnection = new NpgsqlConnection(connString))
                {
                    //Abra a conexão com o PgSQL
                    pgsqlConnection.Open();
                    string cmdSeleciona = "Select * from nota Where nome like '%" + textBox1.Text +"%'" ;

                    using (NpgsqlDataAdapter Adpt = new NpgsqlDataAdapter(cmdSeleciona, pgsqlConnection))
                    {
                        Adpt.Fill(dt);
                    }

                    pgsqlConnection.Close(); 
                }

                 foreach (DataRow row in dt.Rows)
            {

                string itemText = "Nome: '" + row["nome"].ToString() + "'<> " + "port: '" + row["portugues"].ToString() + "'<> " + "Mat: '" + row["matematica"].ToString() + "'";
                listBox1.Items.Add(itemText);
            }


                //if (dt.Rows.Count > 0)
               // {
                //    DataRow row = dt.Rows[numero];
                //    textBox1.Text = row["nome"].ToString();
                //    textBox2.Text = row["portugues"].ToString();
               // }
               


               
        
   
        }

        private void button3_Click(object sender, EventArgs e)
        {
            connString = String.Format("Server={0};Port={1};User Id={2};Password={3};Database={4};", serverName, port, userName, password, databaseName);
            DataTable dt = new DataTable();


            using (pgsqlConnection = new NpgsqlConnection(connString))
            {
                // abre a conexão com o PgSQL e define a instrução SQL
                pgsqlConnection.Open();
                string cmdalterar = "Update nota set portugues='" + textBox2.Text + "', matematica='" + textBox3.Text + "' where nome= '"+ textBox1.Text + "'";
                MessageBox.Show(cmdalterar ); 

                using (NpgsqlDataAdapter Adpt = new NpgsqlDataAdapter(cmdalterar, pgsqlConnection))
                {
                    Adpt.Fill(dt);
                }


                pgsqlConnection.Close();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            connString = String.Format("Server={0};Port={1};User Id={2};Password={3};Database={4};", serverName, port, userName, password, databaseName);
            DataTable dt = new DataTable();


            using (pgsqlConnection = new NpgsqlConnection(connString))
            {
                // abre a conexão com o PgSQL e define a instrução SQL
                pgsqlConnection.Open();
                string cmdinserir = "delete from nota where nome= '"+ textBox1.Text + "'";

                using (NpgsqlDataAdapter Adpt = new NpgsqlDataAdapter(cmdinserir, pgsqlConnection))
                {
                    Adpt.Fill(dt);
                }


                pgsqlConnection.Close();
            }
        }
           
           //string cmdinserir = "insert into nota values 'Rafael','10','5'";
            //using(NpgsqlCommand pgssqlcomand=new NpgsqlCommand (cmdinserir, pgsqlConnection));
        

        }
    }

