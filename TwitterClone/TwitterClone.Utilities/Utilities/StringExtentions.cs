using System;
using System.Collections.Generic;
using System.Text;

namespace TwitterClone.Utilities.Utilities
{
    public static class StringExtentions
    {
        public static bool IsLong(this string value)
        {
            return value.Length > 10;
        }
    }
}
