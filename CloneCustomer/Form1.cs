namespace CloneCustomer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private Customer customer = null!;

        private void Form1_Load(object sender, EventArgs e)
        {
            customer = new("John", "Mendez", "jmendez@msysco.com");
            lblCustomer.Text = customer.GetDisplayText();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private CustomList<IDisplayable> MakeCopiesForDisplay(ICloneable copyee, int amount)
        {
            var list = new CustomList<IDisplayable>();

            for (int i = 0; i < amount; i++)
            {
                IDisplayable copy = copyee.Clone() as IDisplayable;
                list.Add(copy);
            }

            return list;
        }

        private void btnClone_Click(object sender, EventArgs e)
        {
             if (Validator.IsInt32(txtCopies.Text, "copies text") == "")
            {
                var copiesList = MakeCopiesForDisplay(customer, Convert.ToInt32(txtCopies.Text));

                for (int i = 0; i < copiesList.Count; i++)
                {
                    lstCustomers.Items.Add(copiesList[i].GetDisplayText());
                }
            }
        }
    }
}