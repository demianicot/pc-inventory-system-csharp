using System;

namespace G3FinalProject
{
    internal class InvalidFloat : Exception
    {
        public InvalidFloat(String errFloat) : base(errFloat)
        { }
    }
}
