namespace oop_session02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question1
            //a) What is the difference between a class and a struct?
            // ..struct placed in stack stores the actual value ,does not allow inheritance 
            // ..class placed in heap and the box carries the address to this reference ,stores a  reference for the value , allows inheritance.
            //<-------------------------------------------------------------------------------->

            //b) Why are classes more suitable than structs for large applications?
            // because it allows inheritance => code reusablity
            // it is reference type => sharing objects without coping the data every time.



            #endregion

            #region question2
            // a) Which class is the parent class?
            // Shipment

            //----------->
            //b) Which class is the child class?
            // ExpressShipment

            //----------->
            //c) What members are inherited by ExpressShipment?
            //The TrackingCode property

            //----------->
            //d) Why is inheritance better than duplicating the same code in multiple classes?
                // increase Code Reusablity.
                // easy to maintain the code.






            #endregion
        }
    }
}
