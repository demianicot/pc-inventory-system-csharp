using System;
namespace G3FinalProject
{
    internal class InvalidParts : Exception
    {
        public InvalidParts(String errParts) : base(errParts)
        { }
    }
}
