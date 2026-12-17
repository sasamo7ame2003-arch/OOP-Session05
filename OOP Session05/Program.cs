using System.Net;
using System.Runtime.Intrinsics.X86;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OOP_Session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1

            ////What happens when you assign one object variable to another object variable?

            //Both variables refer to the same object in memory

            ////  b) Does assigning one object to another create a new object? Explain.

            // No, assigning an object variable to another object variable does not create a new object.Both variables refer to the same object in memory


            //// c) What is the difference between copying an object and copying its reference?

            //Copying an object creates a new object, while copying a reference makes two variables refer to the same object in memory
            #endregion

            #region Question2

            //a) What is a Shallow Copy?
            Shallow Copy creates a new object and copies all fields. Value types are copied by value, while reference types share the same referenced objects

           // b) What is a Deep Copy?

            Deep Copy creates a new object and independent copies of all nested objects

            //c) What happens to reference-type members when a Shallow Copy is created?

            Shallow Copy creates a new object, but both objects share the same nested objects

          //d) What happens to reference-type members when a Deep Copy is created?


            It creates a new object and new independent nested objects. Changes made to the copy do not affect the original object

            //e) Give one situation where Deep Copy would be safer than Shallow Copy.

            I have a Customer object that contains:
             Name
             Address
             Balance
            I want to create a copy of the customer and modify its data without affecting the original customer

            Therefore => you should use Deep Copy

            #endregion

        }
    }
}
