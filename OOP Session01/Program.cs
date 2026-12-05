using System.IO;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OOP_Session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1
            //the oreginal value does not change and will modefie in the copy(value type -> store in stack)
            //the oreginal value will change when modified(reference type -> store in heap)
            #endregion

            #region Question2
            //Public fields: All fields are public, so any part of the program can access and modify them directly.
            //No data validation: We can assign invalid values, such as a negative weight or delivery fee.
            //No control over data: The struct cannot control how its data is accessed or modified.
            //---------------------------------------
            //Private fields: Hide the internal data and prevent direct access from outside the struct.
            //Public properties: Provide controlled access to the private fields using get and set.
            //Validation: Properties allow us to check values before assigning them.
            #endregion

        }
    }
}
