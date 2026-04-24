using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KATAGUE_IT201WM_LabExam2_Midterm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitializePizzaHandlers(); // Wires up the 15 pizzas dynamically
        }

        // ==========================================
        // 1. HELPER METHODS (Based on your pattern)
        // ==========================================
        private void price_item_TextValue(string mealName, string price)
        {
            // Displays the price in the textbox
            txtPrice.Text = price;
        }

        private void quantityTxtbox()
        {
            // Sets a default quantity of 1 if the field is empty when an item is clicked
            if (string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                txtQuantity.Text = "1";
            }
        }

        // ==========================================
        // 2. CHECKBOX EVENTS (Food Bundles A & B)
        // ==========================================
        private void chkA1_CheckedChanged(object sender, EventArgs e)
        {
            if (chkA1.Checked)
            {
                price_item_TextValue("10 pcs. Fried Chicken", "650.00");
                lstDisplay.Items.Add(chkA1.Text + " - ₱" + txtPrice.Text);
                quantityTxtbox();
            }
        }

        private void chkA2_CheckedChanged(object sender, EventArgs e)
        {
            if (chkA2.Checked)
            {
                price_item_TextValue("2 Large Fries", "150.00");
                lstDisplay.Items.Add(chkA2.Text + " - ₱" + txtPrice.Text);
                quantityTxtbox();
            }
        }

        private void chkA3_CheckedChanged(object sender, EventArgs e)
        {
            if (chkA3.Checked)
            {
                price_item_TextValue("1.5 Coke", "80.00");
                lstDisplay.Items.Add(chkA3.Text + " - ₱" + txtPrice.Text);
                quantityTxtbox();
            }
        }

        private void chkA4_CheckedChanged(object sender, EventArgs e)
        {
            if (chkA4.Checked)
            {
                price_item_TextValue("4 Side Dishes", "120.00");
                lstDisplay.Items.Add(chkA4.Text + " - ₱" + txtPrice.Text);
                quantityTxtbox();
            }
        }

        private void chkA5_CheckedChanged(object sender, EventArgs e)
        {
            if (chkA5.Checked)
            {
                price_item_TextValue("Special Pizza Delights", "350.00");
                lstDisplay.Items.Add(chkA5.Text + " - ₱" + txtPrice.Text);
                quantityTxtbox();
            }
        }

        private void chkB1_CheckedChanged(object sender, EventArgs e)
        {
            if (chkB1.Checked)
            {
                price_item_TextValue("4 cups Halo Halo", "200.00");
                lstDisplay.Items.Add(chkB1.Text + " - ₱" + txtPrice.Text);
                quantityTxtbox();
            }
        }

        private void chkB2_CheckedChanged(object sender, EventArgs e)
        {
            if (chkB2.Checked)
            {
                price_item_TextValue("8 pcs. Fried Chicken", "500.00");
                lstDisplay.Items.Add(chkB2.Text + " - ₱" + txtPrice.Text);
                quantityTxtbox();
            }
        }

        private void chkB3_CheckedChanged(object sender, EventArgs e)
        {
            if (chkB3.Checked)
            {
                price_item_TextValue("Family Pack Carbonara", "300.00");
                lstDisplay.Items.Add(chkB3.Text + " - ₱" + txtPrice.Text);
                quantityTxtbox();
            }
        }

        private void chkB4_CheckedChanged(object sender, EventArgs e)
        {
            if (chkB4.Checked)
            {
                price_item_TextValue("Family Pack Fries", "180.00");
                lstDisplay.Items.Add(chkB4.Text + " - ₱" + txtPrice.Text);
                quantityTxtbox();
            }
        }

        private void chkB5_CheckedChanged(object sender, EventArgs e)
        {
            if (chkB5.Checked)
            {
                price_item_TextValue("Medium Hawaiian", "280.00");
                lstDisplay.Items.Add(chkB5.Text + " - ₱" + txtPrice.Text);
                quantityTxtbox();
            }
        }

        // ==========================================
        // 3. DYNAMIC PIZZA EVENTS
        // ==========================================
        // Instead of writing 15 identical methods, this loops through your pizza 
        // groupbox and applies your exact requested pattern to all of them at once.
        private void InitializePizzaHandlers()
        {
            foreach (Control control in grpPizzaChoices.Controls)
            {
                if (control is CheckBox chk)
                {
                    chk.CheckedChanged += (s, e) =>
                    {
                        if (chk.Checked)
                        {
                            // Giving all pizzas a flat rate of 350.00 for this example
                            price_item_TextValue(chk.Text, "350.00");
                            lstDisplay.Items.Add(chk.Text + " - ₱" + txtPrice.Text);
                            quantityTxtbox();
                        }
                    };
                }
            }
        }

        // ==========================================
        // 4. BUTTON FUNCTIONALITIES
        // ==========================================
        private void btnCalculateBills_Click(object sender, EventArgs e)
        {
            double total = 0;
            int totalQuantity = 0;

            // Calculate total from ListBox items
            foreach (var item in lstDisplay.Items)
            {
                string itemString = item.ToString();
                // Extracts the price after the "₱" symbol
                int splitIndex = itemString.IndexOf('₱');
                if (splitIndex != -1)
                {
                    string priceString = itemString.Substring(splitIndex + 1).Trim();
                    if (double.TryParse(priceString, out double parsedPrice))
                    {
                        total += parsedPrice;
                        totalQuantity++;
                    }
                }
            }

            // Apply Discount if any
            double discount = 0;
            if (double.TryParse(txtDiscountAmount.Text, out double parsedDiscount))
            {
                discount = parsedDiscount;
            }

            double discountedTotal = total - discount;
            if (discountedTotal < 0) discountedTotal = 0;

            // Display computations
            txtTotalQuantity.Text = totalQuantity.ToString();
            txtTotalBills.Text = total.ToString("0.00");
            txtDiscountedAmount.Text = discountedTotal.ToString("0.00");

            // Calculate Change if Cash is given
            if (double.TryParse(txtCashGiven.Text, out double cashGiven))
            {
                double change = cashGiven - discountedTotal;
                txtChange.Text = change >= 0 ? change.ToString("0.00") : "Insufficient Cash";
            }
            else
            {
                txtChange.Text = "0.00";
            }
        }

        private void btnRemoveOrder_Click(object sender, EventArgs e)
        {
            // Removes the highlighted item in the listbox
            if (lstDisplay.SelectedIndex != -1)
            {
                lstDisplay.Items.RemoveAt(lstDisplay.SelectedIndex);
            }
            else
            {
                MessageBox.Show("Please select an item from the list to remove.", "Select Item", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnPrintTransaction_Click(object sender, EventArgs e)
        {
            if (lstDisplay.Items.Count == 0)
            {
                MessageBox.Show("There are no items to print.", "Empty Order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string receipt = "=== 4JEE FOOD RECEIPT ===\n\n";
            foreach (var item in lstDisplay.Items)
            {
                receipt += item.ToString() + "\n";
            }

            receipt += $"\nTotal Bills: ₱{txtTotalBills.Text}";
            receipt += $"\nCash Given: ₱{txtCashGiven.Text}";
            receipt += $"\nChange: ₱{txtChange.Text}";
            receipt += "\n\nThank you for ordering!";

            MessageBox.Show(receipt, "Transaction Printed", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            // Clear all textboxes
            txtPrice.Clear();
            txtQuantity.Clear();
            txtDiscountAmount.Clear();
            txtDiscountedAmount.Clear();
            txtTotalBills.Clear();
            txtTotalQuantity.Clear();
            txtCashGiven.Clear();
            txtChange.Clear();

            // Clear listbox
            lstDisplay.Items.Clear();

            // Uncheck Food Bundle A
            foreach (Control c in grpFoodBundlesA.Controls)
                if (c is CheckBox chk) chk.Checked = false;

            // Uncheck Food Bundle B
            foreach (Control c in grpFoodBundlesB.Controls)
                if (c is CheckBox chk) chk.Checked = false;

            // Uncheck Pizzas
            foreach (Control c in grpPizzaChoices.Controls)
                if (c is CheckBox chk) chk.Checked = false;

            // Clear Radio Buttons
            rbFoodBundleA.Checked = false;
            rbFoodBundleB.Checked = false;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Exit Application", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}