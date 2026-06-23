// =======================================================
// Name: Randall Rojas
// Email: rrojas5@student.cnm.edu
// Program: RojasP5
// File: SteelSprocket.cs
// Purpose: Child class for steel sprockets.
// =======================================================

namespace RojasP5
{
    public class SteelSprocket : Sprocket
    {
        public SteelSprocket()
            : base()
        {
        }

        public SteelSprocket(int itemID, int numItems, int numTeeth)
            : base(itemID, numItems, numTeeth)
        {
        }

        protected override void Calculate()
        {
            Price = NumItems * NumTeeth * 0.05M;
        }

        public override string ToString()
        {
            return base.ToString() + " Material: steel.";
        }
    }
}