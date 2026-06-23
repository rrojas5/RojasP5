// =======================================================
// Name: Randall Rojas
// Email: rrojas5@student.cnm.edu
// Program: RojasP5
// File: SprocketOrder.cs
// Purpose: Holds customer order information and a list of
// sprockets.
// =======================================================

using System.Collections.Generic;
using System.Globalization;

namespace RojasP5
{
    public class SprocketOrder
    {
        public List<Sprocket> Items { get; private set; }

        public string CustomerName { get; set; }
        public Address Address { get; set; }
        public decimal TotalPrice { get; private set; }

        public SprocketOrder()
        {
            Items = new List<Sprocket>();
            CustomerName = "";
            Address = null;
            TotalPrice = 0.0M;
        }

        public SprocketOrder(string customerName, Address address, List<Sprocket> items, decimal totalPrice)
        {
            CustomerName = customerName;
            Address = address;
            Items = items;
            TotalPrice = totalPrice;

            Calculate();
        }

        public void Add(Sprocket sprocket)
        {
            Items.Add(sprocket);
            Calculate();
        }

        public void Remove(Sprocket sprocket)
        {
            Items.Remove(sprocket);
            Calculate();
        }

        private void Calculate()
        {
            TotalPrice = 0.0M;

            foreach (Sprocket sprocket in Items)
            {
                TotalPrice += sprocket.Price;
            }
        }

        public override string ToString()
        {
            string orderString = CustomerName + ": " +
                                 Items.Count + " items, Total Price: " +
                                 TotalPrice.ToString("C", CultureInfo.CurrentCulture);

            if (Address == null)
            {
                orderString += "\nLocal Pickup";
            }
            else
            {
                orderString += "\nShip to: " + Address.ToString();
            }

            return orderString;
        }
    }
}