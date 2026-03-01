using System.Windows.Forms;

namespace frmStudentRegistration
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
			this.Load += Form1_Load;      
			button1.Click += btnRegister_Click;   
		}

		private void Form1_Load(object sender, EventArgs e)
		{
	        //days 1-31
			for (int d = 1; d <= 31; d++)
			{
				comboBox2.Items.Add(d);
			}
			//month is 1-12 (Jan - Dec)
			for (int m = 1; m <= 12; m++)
			{
				comboBox1.Items.Add(m);
			}
			//years 1900 - Current
			int currentYear = DateTime.Now.Year;
			for (int y = 1900; y <= currentYear; y++)
			{
				comboBox3.Items.Add(y);
			}
		}

		private void btnRegister_Click(object sender, EventArgs e)
		{
		
			string firstName = textFirstName.Text;
			string lastName = textLastName.Text;
			string middleName = textMiddleName.Text;
			string gender = "";
			if (radioButton1.Checked)
				gender = "Male";
			else if (radioButton2.Checked)
				gender = "Female";

			string birthday = comboBox1.Text + "/" + comboBox2.Text + "/" + comboBox3.Text;
			string message =
				"First Name: " + firstName + "\n" +
				"Last Name: " + lastName + "\n" +
				"Middle Name: " + middleName + "\n" +
				"Gender: " + gender + "\n" +
				"Date of Birth: " + birthday;

			MessageBox.Show(message, "Student Information");
		}
	}
}

