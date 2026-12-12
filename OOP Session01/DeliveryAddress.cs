using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Session01
{
    internal struct DeliveryAddress
    {
        public string Street { get; set; }
        public string City { get; set; }
        public int BuildingNumber { get; set; }

        public DeliveryAddress(string street, string city, int buildingNumber)
        {
            Street = street;
            City = city;
            BuildingNumber = buildingNumber;
        }
        public void GetFullAddress()
        {
            Console.WriteLine($"city: {City}, street: {Street}, building number: {BuildingNumber}");
        }
    }
}
