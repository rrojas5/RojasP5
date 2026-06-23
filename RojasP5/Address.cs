// =======================================================
// Name: Randall Rojas
// Email: rrojas5@student.cnm.edu
// Program: RojasP5
// File: Address.cs
// Purpose: Holds customer shipping address information.
// =======================================================

namespace RojasP5
{
    public class Address
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }

        public Address()
        {
            Street = "";
            City = "";
            State = "";
            Zip = "";
        }

        public Address(string street, string city, string state, string zip)
        {
            Street = street;
            City = city;
            State = state;
            Zip = zip;
        }

        public override string ToString()
        {
            return Street + "\n" +
                   City + " " + State + " " + Zip;
        }
    }
}