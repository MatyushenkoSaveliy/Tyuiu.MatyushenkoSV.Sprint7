namespace Project.V4
{
    public partial class formMain_MSV : Form
    {
        public formMain_MSV()
        {
            InitializeComponent();
        }

        private void dataGridViewBooks_MSV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridViewBooks_MSV_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonAddBook_MSV_Click(object sender, EventArgs e)
        {
            dataGridViewBooks_MSV.Rows.Add(textBoxTitle_MSV.Text, textBoxAuthor_MSV.Text, textBoxYear_MSV.Text);
        }
    }
}
