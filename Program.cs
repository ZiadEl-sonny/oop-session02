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
                // because it allows inheritance => code reuseablity
                // it is reference type => sharing objects without coping the data every time.



            #endregion
        }
    }
}
