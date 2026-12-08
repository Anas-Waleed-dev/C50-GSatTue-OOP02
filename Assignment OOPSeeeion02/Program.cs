namespace Assignment_OOPSeeeion02
{
    internal class Program
    {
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


            #endregion

        }
    }
}
