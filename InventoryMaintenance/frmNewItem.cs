//AUTHOR: Enrique A. Gonzalez
//COURSE: ISTM 250.502
//FORM: frmNewItem.cs
//PURPOSE: The form GUI enables the user to add new items to the list box.
//INPUT: For this form specifically, the user will input the item number, price,
// and description (not in order) data into the form to add a new item to the list box present
// in the frmInvMaint form.
//PROCESS: In this form, the data entered by the user is first validated and then the new InvItem
// is declared
//OUTPUT: This form outputs validated data to the list box present on frmInvMaint.
//HONOR CODE: “On my honor, as an Aggie, I have neither given
// nor received unauthorized aid on this academic
// work.”

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryMaintenance
{
    public partial class frmNewItem : Form
    {
        public frmNewItem()
        {
            InitializeComponent();
        }

        // This statement declares the inventory item.
        private InvItem invItem = null;

        // This method gets and returns a new item.
        public InvItem GetNewItem()
        {
            this.ShowDialog();
            return invItem;
        }

        // Save button click event handler
        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validation
            if (IsValidData())
            {
                // Add code here that creates a new item
                // and closes the form.
                invItem = new InvItem(Convert.ToInt32(txtItemNo.Text), 
                    txtDescription.Text, Convert.ToDecimal(txtPrice.Text));
                this.Close();
            }
        }

        // Validation boolean method
        private bool IsValidData()
        {
            return Validator.IsPresent(txtItemNo) &&
                   Validator.IsInt32(txtItemNo) &&
                   Validator.IsPresent(txtDescription) &&
                   Validator.IsPresent(txtPrice) &&
                   Validator.IsDecimal(txtPrice);
        }

        // Cancel click button event handler
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
