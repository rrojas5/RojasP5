// =======================================================
// Name: Randall Rojas
// Email: rrojas5@student.cnm.edu
// Program: RojasP5
// File: AluminumSprocket.cs
// Purpose: Child class for aluminum sprockets.
// =======================================================

namespace RojasP5
{
    public class AluminumSprocket : Sprocket
    {
        public AluminumSprocket()
            : base()
        {
        }

        public AluminumSprocket(int itemID, int numItems, int numTeeth)
            : base(itemID, numItems, numTeeth)
        {
        }

        protected override void Calculate()
        {
            Price = NumItems * NumTeeth * 0.04M;
        }

        public override string ToString()
        {
            return base.ToString() + " Material: aluminum.";
        }
    }
}