//AUTHOR: Enrique A. Gonzalez
//COURSE: ISTM 250.502
//FORM: frmInvMaint.cs
//PURPOSE: The form GUI enables the user to add and delete items
// from a list box. The list box contains information for an
// inventory tally, each item containing an item number, description,
// and price. This form specifically shows the added items and redirects
// the user to the "Add" and "Delete" dialogs when the respective buttons
// are pressed. Also utilizes an "Exit" button to exit the form.
//INPUT: For this form specifically, the form only required the clicking of
// the Add button to redirect to the respective dialog box. For the "Delete"
// button, one must also select an item from the list box to delete a
// desired item. The "Exit" button works the same as the "Add" button.
//PROCESS: In this form specifically, the add and delete buttons require
// their respective click event handlers to load their respective dialog boxes.
// The "Add" button will open a form, inside of which I will describe the
// processes executed in the code there.
//OUTPUT: The list items (stored in an XML bin file) will be displayed in the
// list box.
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
    public partial class frmInvMaint : Form
	{
		public frmInvMaint()
		{
			InitializeComponent();
		}

		// Declares the list of items.
		private List<InvItem> invItems = null;

		// frmInvMaint Load event handler
		private void frmInvMaint_Load(object sender, EventArgs e)
		{
			// Add a statement here that gets the list of items.
			invItems = InvItemDB.GetItems();
			FillItemListBox();
		}

		// Method for loading list box with items in previously declared list.
		private void FillItemListBox()
		{
			lstItems.Items.Clear();
            // Iterates thru items in list
			foreach (InvItem item in invItems)
			{
				lstItems.Items.Add(item.GetDisplayText());
			}
		}

		// Add button event handler
		private void btnAdd_Click(object sender, EventArgs e)
		{
            // Add code here that creates an instance of the New Item form
            // and then gets a new item from that form.
			frmNewItem newItemForm = new frmNewItem();
			InvItem invItem = newItemForm.GetNewItem();
			if (invItem != null)
			{
				invItems.Add(invItem);
				InvItemDB.SaveItems(invItems);
				FillItemListBox();
			}
		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
			int i = lstItems.SelectedIndex;
			if (i != -1)
			{
                // Add code here that displays a dialog box to confirm
                // the deletion and then removes the item from the list,
                // saves the list of products, and refreshes the list box
                // if the deletion is confirmed.
				InvItem invItem = invItems[i];
				string msg = "Are you sure you would like to delete " 
					+ invItem.Description + "?";
				DialogResult button =
					MessageBox.Show(msg, "Confirm Delete", MessageBoxButtons.YesNo);

				// When yes is clicked
				if (button == DialogResult.Yes)
				{
					invItems.Remove(invItem);
					InvItemDB.SaveItems(invItems);
					FillItemListBox();
				}

			}
		}

		// Exit btn click event handler.
		private void btnExit_Click(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}