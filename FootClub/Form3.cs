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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace FootClub
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void matchesBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.matchesBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.football_clubDataSet);

        }
        SqlConnection con;
        SqlDataAdapter da;
        SqlCommand cmd;
        DataSet ds;
        void Get_List()
        {
            con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\football_club.mdf;Integrated Security=True");
            da = new SqlDataAdapter("select * from Matches", con);
            ds = new DataSet();
            con.Open();
            da.Fill(ds, "Matches");
            matchesDataGridView.DataSource = ds.Tables["Matches"];
            matchesDataGridView.Columns[0].HeaderText = "ID Матча";
            matchesDataGridView.Columns[1].HeaderText = "Дата матча";
            matchesDataGridView.Columns[2].HeaderText = "Оппоненты";
            matchesDataGridView.Columns[3].HeaderText = "Место проведения";
            matchesDataGridView.Columns[4].HeaderText = "Результата";
            matchesDataGridView.Columns[5].HeaderText = "Желтые карточки";
            matchesDataGridView.Columns[6].HeaderText = "Красные карточки";
            con.Close();
        }
        void vidimost()
        {
            matchDateTimeDateTimePicker.Value = DateTime.Today;
            opponentTextBox.Text = "";
            venueTextBox.Text = "";
            resultTextBox.Text = "";
            yellowCardsTextBox.Text = "";
            redCardsTextBox.Text = "";
        }


        private void Form3_Load(object sender, EventArgs e)
        {
            Get_List();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "INSERT INTO Matches (MatchDateTime, Opponent, Venue, Result, YellowCards, RedCards) " +
                "VALUES (@MatchDateTime, @Opponent, @Venue, @Result, @YellowCards, @RedCards)";
            cmd.Parameters.AddWithValue("@MatchDateTime", matchDateTimeDateTimePicker.Value.Date);
            cmd.Parameters.AddWithValue("@Opponent", opponentTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Venue", venueTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Result", resultTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@YellowCards", yellowCardsTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@RedCards", redCardsTextBox.Text.Trim());

            cmd.ExecuteNonQuery();
            con.Close();
            Get_List();
            vidimost();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (matchesDataGridView.CurrentRow == null) return;

            int id = Convert.ToInt32(matchesDataGridView.CurrentRow.Cells[0].Value);

            cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "UPDATE Matches SET MatchDateTime=@MatchDateTime, Opponent=@Opponent, Venue=@Venue, Result=@Result, YellowCards=@YellowCards, RedCards=@RedCards WHERE id = @id";

            cmd.Parameters.AddWithValue("@MatchDateTime", matchDateTimeDateTimePicker.Value.Date);
            cmd.Parameters.AddWithValue("@Opponent", opponentTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Venue", venueTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Result", resultTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@YellowCards", yellowCardsTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@RedCards", redCardsTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
            con.Close();

            Get_List();
            vidimost();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            {
                cmd = new SqlCommand();
                con.Open();
                cmd.Connection = con;
                if (matchesDataGridView.CurrentRow != null)
                {
                    cmd.CommandText = " delete from Matches where id = " + matchesDataGridView[0, matchesDataGridView.CurrentRow.Index].Value.ToString(); ;

                    DialogResult rezalt = MessageBox.Show("Удалить матч? ", "    УДАЛЕНИЕ",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (rezalt == DialogResult.Yes)
                    {
                        cmd.ExecuteNonQuery();
                    }
                    con.Close();
                    Get_List();
                }
            }
        }
    }
}
