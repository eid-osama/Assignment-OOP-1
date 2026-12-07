namespace Assignment_OOP_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            // a) since DeliveryAddress is a struct which is a value type, only the copy will be changed and the original will be the same 
            // b)  Customer is a class whic is a reference type , so when you modifie one the other also will be modified 
            #endregion
            #region Question 2
            // a) you can access the fields from anywhere 
            // -- you can assign invalid value such as weight in negative values
            // -- someone could change the weight without recalculating the delivery fee
            // b) you can make all fields private and provide public methode to validate before assigning and decide whic can be read only or write/read
            #endregion


            #region Part 02



            #region Question 3
            //DeliveryAddress address = new DeliveryAddress("Cairo","Shaltoan",7);
            //DeliveryAddress copyAddress = address;
            //copyAddress.City = "Alex";
            //copyAddress.Street = "smoha";
            //copyAddress.BuildingNumber = 15;
            //Console.WriteLine(address.GetFullAddress());
            //Console.WriteLine(copyAddress.GetFullAddress());
            #endregion
            #region Question 4
            //in shipment file 
            #endregion
            #endregion
        }

    }
}
