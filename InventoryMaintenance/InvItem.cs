using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace InventoryMaintenance
{
    // Declaration of class for handling item objects
    public class InvItem
    {
        // Declaration of global variables
        private int itemNo;
        private string description;
        private decimal price;
        
        // Empty constructor
        public InvItem() { }

        // Custom constructor
        public InvItem(int itemNo, string description, decimal price)
        {
            this.ItemNo = itemNo;
            this.Description = description;
            this.Price = price;
        }
        
        // Properties below for item number, description, and price respective to each item object.
        // They are named accordingly. :)
        public int ItemNo
        {
            get
            {
                return itemNo;
            }
            set
            {
                itemNo = value;
            }
        }

        public string Description
        {
            get
            {
                return description;
            }
            set
            {
                description = value;
            }
        }

        public decimal Price
        {
            get
            {
                return price;
            }
            set
            {
                price = value;
            }
        }

        // Method for getting the display text
        public string GetDisplayText()
        {
            return itemNo.ToString() + "    " + description + " (" + price.ToString("c") + ")";
        }
    }
}
