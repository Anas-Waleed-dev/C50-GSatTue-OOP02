namespace Assignment_OOPSeeeion02
{
    internal class Program
    {
        static int Readintnumber(string massega)
        {
            int value;
            while(true)
            {
                Console.Write(massega);
                if(int.TryParse(Console.ReadLine(),out value)&&value>0)
                {
                    return value;
                }
                Console.WriteLine("Invalied input ,Enter number greater than 0.");
            }
        }
        static string ReadCenterName(string massage)
        {
            string value;
            while (true)
            {
                Console.Write(massage);
                value = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value;
                }
                Console.WriteLine("Invalid Input Try Again.");

            }
        }

        static decimal ReadDecimal(string message)
        {
            decimal value;

            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(Console.ReadLine(), out value)
                    && value >0)
                {
                    return value;
                }

                Console.WriteLine("Invalid Input. Try Again.");
            }
        }

        static void Main(string[] args)
        {
            #region Part01: Theoretical Questions
            #region Question 1
            //a) What is the difference between a class and a struct?

            /*Class: is a Reference type stored in Heap Support the inheritance ,copies the reference,suitable for large applications 
             * Struct: is a value type stored in stack  not support the inheritance , Copies the value 
             */
            //b) Why are classes more suitable than structs for large applications?

            /*because the class support the inheritance and code reusability and relationship between the objects
             */
            #endregion
            #region Question 2
            //a) Which class is the parent class?

            //parent class: Shipment
            //b) Which class is the child class?

            //child class : ExpressShipment
            /*c) What members are inherited by ExpressShipment?
            Answer: The ExpressShipment class inherits the TrackingCode property from the Shipment class.
             */
            /*
             d) Why is inheritance better than duplicating the same code in multiple classes?
             Answer: inheritance is better because it code reusability and makes the application easier to maintain     
             */
            #endregion
            #endregion
            #region Part 02 : Practical 
            string centerName = ReadCenterName("Enter Delivery Center Name: ");

            DeliveryCenter D1 = new DeliveryCenter(centerName);
            Console.WriteLine("========================================");
            Console.WriteLine($"Delivery Center: {centerName}");
            Console.WriteLine("========================================");

            Console.WriteLine("Standard shipment\n");
            string trackingcode = ReadCenterName("Tracking code : ");
            string description = ReadCenterName("Description   : ");


            decimal weight = ReadDecimal("Weight        : ");
            decimal deliveryFee = ReadDecimal("Delivery Fee  : ");
            Console.WriteLine("\nEnter Destination Address : ");
            string city = ReadCenterName("Enter City name    : ");
            string street = ReadCenterName("Enter Street name  : ");
            int buildnumber = Readintnumber("Enter Bulid number : ");
            DeliveryAddress address = new DeliveryAddress(city,street, buildnumber);
            StandardShipment standardShipment = new StandardShipment(trackingcode,description,
                                                                    weight,deliveryFee,address);
            D1.AddShipment(standardShipment);
            Console.WriteLine("\n------------------------------------------\n");
            Console.WriteLine("Express shipment\n");
            string trackingcode2 = ReadCenterName("Tracking code : ");
            string description2 = ReadCenterName("Description   : ");
            decimal weight2 = ReadDecimal("Weight        : ");
            decimal deliveryFee2 = ReadDecimal("Delivery Fee  : ");
            decimal extraFee = ReadDecimal("Extra Fee    : ");
            Console.WriteLine("\nEnter Destination Address : ");
            string city2 = ReadCenterName("Enter City name    : ");
            string street2 = ReadCenterName("Enter Street name  : ");
            int buildnumber2 = Readintnumber("Enter Bulid number : ");
            DeliveryAddress address2 = new DeliveryAddress(city, street, buildnumber);
            ExpressShipment expressShipment = new ExpressShipment(trackingcode2,description2
                                                                 ,weight2,deliveryFee2,address2,extraFee);
            D1.AddShipment(expressShipment);
            Console.WriteLine("\n------------------------------------------\n");
            Console.WriteLine("International shipment\n");
            string trackingcode3 = ReadCenterName("Tracking code : ");
            string description3 = ReadCenterName("Description   : ");
            decimal weight3 = ReadDecimal("Weight        : ");
            decimal deliveryFee3 = ReadDecimal("Delivery Fee  : ");
            string country = ReadCenterName("Destination Country: ");
            Console.WriteLine("\nEnter Destination Address : ");
            string city3 = ReadCenterName("Enter City name    : ");
            string street3 = ReadCenterName("Enter Street name  : ");
            int buildnumber3 = Readintnumber("Enter Bulid number : ");
            DeliveryAddress address3 = new DeliveryAddress(city, street, buildnumber);
            decimal customsFee = ReadDecimal("Customs Fee : ");
            decimal cost = ReadDecimal("Estimated Cost : ");
            InternationalShipment internationalShipment = new InternationalShipment(trackingcode3,
                                                                                    description3,weight3,
                                                                                    deliveryFee3,address3
                                                                                    ,country,customsFee);

            D1.AddShipment(internationalShipment);
            //Print
            Console.WriteLine("\n====================================");
            Console.WriteLine("All Shipments");
            Console.WriteLine("====================================");

            D1.PrintAllShipments();
            //search of shipment

            Console.WriteLine("\n====================================");
            Console.WriteLine("Search Shipment");
            Console.WriteLine("====================================");

            string searchcode = ReadCenterName("Enter Tracking code to search : ");


            Shipment found = D1[searchcode];
            if(found != null)
            {
                Console.WriteLine("Shipment Found :");
                found.PrintShipment();

            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }
            Console.WriteLine("\n====================================");
            Console.WriteLine("Remove Shipment");
            Console.WriteLine("====================================");
            string removeCode =
               ReadCenterName("Enter Tracking Code to remove: ");
            bool removed = D1.RemoveShipment(removeCode);
            if(removed)
            {
                Console.WriteLine("Shipment removed successfull.");
            }
            else
            {
                Console.WriteLine("Shiment Not Found.");
            }
            //remain


            Console.WriteLine("\n====================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("====================================");
            D1.PrintAllShipments();

            #endregion

        }
    }
}
