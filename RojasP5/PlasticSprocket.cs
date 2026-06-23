// =======================================================
// Name: Randall Rojas
// Email: rrojas5@student.cnm.edu
// Program: RojasP5
// File: PlasticSprocket.cs
// Purpose: Child class for plastic sprockets.
// =======================================================

namespace RojasP5
{
    public class PlasticSprocket : Sprocket
    {
        public PlasticSprocket()
            : base()
        {
        }

        public PlasticSprocket(int itemID, int numItems, int numTeeth)
            : base(itemID, numItems, numTeeth)
        {
        }

        protected override void Calculate()
        {
            Price = NumItems * NumTeeth * 0.02M;
        }

        public override string ToString()
        {
            return base.ToString() + " Material: plastic.";
        }
    }
}