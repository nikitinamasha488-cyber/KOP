using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsControlLibrary1;

public class Exceptions
{
    public class RangeNotSetException : Exception
    {
        public RangeNotSetException(string message) : base(message) { }
    }

    public class DateOutOfRangeException : Exception
    {
        public DateOutOfRangeException(string message) : base(message) { }
    }
    public class HierarchyNotSetException : Exception
    {
        public HierarchyNotSetException(string message) : base(message) { }
    }
    public class PatternNotSetException : Exception
    {
        public PatternNotSetException(string message) : base(message) { }
    }

    public class PatternMismatchException : Exception
    {
        public PatternMismatchException(string message) : base(message) { }
    }
}
