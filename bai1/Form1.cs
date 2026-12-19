using EFC.models;

namespace EFC
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AppDbContext context = new AppDbContext();
            var dssv = context.Students.ToList();
            dataGridView1.DataSource = dssv;
        }
    }
}
