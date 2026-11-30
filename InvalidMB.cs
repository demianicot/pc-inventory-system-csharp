using System;

namespace G3FinalProject
{
    internal class InvalidMB: Exception
    {
        public InvalidMB(String errMB) : base(errMB)
        { }
    }
}
