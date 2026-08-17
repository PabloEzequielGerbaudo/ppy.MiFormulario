namespace ppy.MiFormulario
{
    public partial class Form1 : Form
    {
        string Añonacimiento;
        int Añodenacimiento;
        int añoActual;
        int edad;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        añoActual = DateTime.Now.Year;
        edad = añoActual - Añodenacimiento;
        MessageBox.Show("Su edad actual es: " + edad);
            
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            Añonacimiento=textBox2.Text;
            Añodenacimiento = Convert.ToInt32(Añonacimiento);
        }
    }
}
