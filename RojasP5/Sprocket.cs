// =======================================================
// Name: Randall Rojas
// Email: rrojas5@student.cnm.edu
// Program: RojasP5
// File: Sprocket.cs
// Purpose: Abstract base class for sprocket items.
// =======================================================

using System.Globalization;

namespace RojasP5
{
    public abstract class Sprocket
    {
        // ---------------------------------------------------
        // Fields
        // ---------------------------------------------------
        private int numItems;
        private int numTeeth;

        // ---------------------------------------------------
        // Properties
        // ---------------------------------------------------
        public int ItemID { get; private set; }

        public int NumItems
        {
            get { return numItems; }
            set
            {
                numItems = value;
                Calculate();
            }
        }

        public int NumTeeth
        {
            get { return numTeeth; }
            set
            {
                numTeeth = value;
                Calculate();
            }
        }

        public decimal Price { get; protected set; }

        // ---------------------------------------------------
        // Constructors
        // ---------------------------------------------------
        public Sprocket()
        {
            ItemID = 0;
            numItems = 0;
            numTeeth = 0;
            Price = 0.0M;
        }

        public Sprocket(int itemID, int numItems, int numTeeth)
        {
            ItemID = itemID;
            this.numItems = numItems;
            this.numTeeth = numTeeth;
            Calculate();
        }

        // ---------------------------------------------------
        // Abstract calculate method
        // Child classes must implement this.
        // ---------------------------------------------------
        protected abstract void Calculate();

        // ---------------------------------------------------
        // ToString
        // ---------------------------------------------------
        public override string ToString()
        {
            return "Order num: " + ItemID +
                   " Number: " + NumItems +
                   " Teeth: " + NumTeeth +
                   " Price: " + Price.ToString("C", CultureInfo.CurrentCulture);
        }
    }
}