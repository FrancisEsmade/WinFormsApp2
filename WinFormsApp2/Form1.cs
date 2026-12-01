namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SystemClass systemClass = new SystemClass();

         List<SystemClass> Store = new List<SystemClass>();
            systemClass.FullName = fullname.Text;
            
            if(!int.TryParse(age.Text,out int num))
            {
                MessageBox.Show("Must Input Age!!!");
                return;
            }
            systemClass.Age = num;
            if()
            {

            }


           
                

            Box1.Items.Add();
        }
    }
}
