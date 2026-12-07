using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_1
{
    /*
    City of type string.
• Street of type string.
• BuildingNumber of type int.
• A constructor that initializes all fields.
• A GetFullAddress() method that returns the complete address as one string.
Create one DeliveryAddress
    */
    internal struct DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;

        }
        public string GetFullAddress()
        {
            return $"{BuildingNumber}, {Street}, {City}";
        }
    }
}
