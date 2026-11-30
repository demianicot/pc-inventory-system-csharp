using System;

namespace G3FinalProject
{
    internal class InvalidRAM : Exception
    {
        public InvalidRAM(String errRAM) : base(errRAM)
        { }
    }
}
