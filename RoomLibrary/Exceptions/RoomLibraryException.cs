using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary.Exceptions
{
    public abstract class RoomLibraryException : Exception
    {
        public RoomLibraryException(string message) : base(message) { }
    }
}
