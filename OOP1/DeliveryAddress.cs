using System;
using System.Collections.Generic;
using System.Text;

namespace OOP1
{
    public struct DeliveryAddress
    {
        private string City;
        private string Street;
        private int BuildingNumber;

        public DeliveryAddress(string city, string street,int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }
        public string GetFullAddress()
        {
            return ($"Address >> city is {City},street is {Street}, building number is {BuildingNumber}");
        }
        public void SetBuildingNumber(int buildingNumber)
        {
            BuildingNumber = buildingNumber;
        }
       

    }
}
