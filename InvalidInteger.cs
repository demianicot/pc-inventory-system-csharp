using System;

namespace G3FinalProject
{
    internal class InvalidInteger : Exception
    {
        public InvalidInteger(String errInt) : base(errInt)
        { }
    }
}
