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
            //  Shallow Copy creates a new object and copies all fields. Value types are copied by value, while reference types share the same referenced objects

            // // b) What is a Deep Copy?

            //  Deep Copy creates a new object and independent copies of all nested objects

            //  //c) What happens to reference-type members when a Shallow Copy is created?

            //  Shallow Copy creates a new object, but both objects share the same nested objects

            ////d) What happens to reference-type members when a Deep Copy is created?


            //  It creates a new object and new independent nested objects. Changes made to the copy do not affect the original object

            //  //e) Give one situation where Deep Copy would be safer than Shallow Copy.

            //  I have a Customer object that contains:
            //   Name
            //   Address
            //   Balance
            //  I want to create a copy of the customer and modify its data without affecting the original customer

            //  Therefore => you should use Deep Copy

            #endregion


            #region Question3

            // a) What is a static field, and how is it different from an instance field ?

            //   Static Field: Belongs to the class, and one copy is shared among all objects
            //   Instance Field: Belongs to each object, and each object has its own separate copy

            //   //b) What is a static method? Can a static method directly access instance members?


            //   Static members belong to the class not to any instance
            //   static method cannot directly access instance members

            //   //c) What is a static constructor, and when is it executed?

            //   A Static Constructor is a special constructor declared using the static keyword It is executed only once, automatically, before the class is used for the first time
            //  // d) What is a static class? Can you create an object from a static class?
            //a static class is a class declared using the static keyword.You cannot create an object from a static class
            #endregion

            #region Question4

            //a) What is an Extension Method?

            //   add a new method to an existing type without modifying the original type or creating a new derived type

            //  //b) What keyword must be used in the first parameter of an extension method?


            //  The first parameter must use the this

            ////  c) Where must an extension method be declared?

            //  extension method must be declared inside a static class.

            //  //Can not an exception method access private members of the class?

            //  An extension method cannot access private members of the class.
            #endregion

            #region Quesyion5

            //a) What is a Partial Class?


            Partial Class allows to split the definition of one class into multiple parts.
            Each part can be in a different file.During compilation, the compiler combines all parts and treats them as one class
            #endregion


            //b) Why would a developer split one class into multiple files?

            To organize large classes across multiple files, separate generated code from custom code, and improve maintainability and readability

          //c) What is a Partial Method?

            A Partial Method is a method declaration without an implementation in one part of a partial class. It can be optionally implemented in another part of the same partial class

           //d) What happens if a declared partial method has no implementation?


           The compiler removes the method declaration and all its calls during compilation, and no compilation error occurs.
       }

    }
}

