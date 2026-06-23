// =======================================================
// Name: Randall Rojas
// Email: rrojas5@student.cnm.edu
// Program: RojasP5
// File: SprocketForm.xaml.cs
// Purpose: Custom dialog window used to create a sprocket
// item and return it to the main order form.
// =======================================================

using System.Windows;

namespace RojasP5
{
    public partial class SprocketForm : Window
    {
        public Sprocket NewSprocket { get; private set; }

        public SprocketForm()
        {
            InitializeComponent();

            cbMaterial.Items.Add("Steel");
            cbMaterial.Items.Add("Aluminum");
            cbMaterial.Items.Add("Plastic");
            cbMaterial.SelectedIndex = 0;
        }

        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            int itemID;
            int numTeeth;
            int numItems;

            if (!int.TryParse(txbItemID.Text, out itemID))
            {
                MessageBox.Show("Please enter a valid item ID.");
                return;
            }

            if (!int.TryParse(txbNumTeeth.Text, out numTeeth))
            {
                MessageBox.Show("Please enter a valid number of teeth.");
                return;
            }

            if (!int.TryParse(txbNumItems.Text, out numItems))
            {
                MessageBox.Show("Please enter a valid number of items.");
                return;
            }

            if (numTeeth <= 0 || numItems <= 0)
            {
                MessageBox.Show("Number of teeth and number of items must be greater than zero.");
                return;
            }

            string material = cbMaterial.Text;

            if (material == "Steel")
            {
                NewSprocket = new SteelSprocket(itemID, numItems, numTeeth);
            }
            else if (material == "Aluminum")
            {
                NewSprocket = new AluminumSprocket(itemID, numItems, numTeeth);
            }
            else if (material == "Plastic")
            {
                NewSprocket = new PlasticSprocket(itemID, numItems, numTeeth);
            }

            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}