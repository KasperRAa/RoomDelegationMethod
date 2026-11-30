using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary.Exceptions
{
    /// <summary>
    /// A unique type of exception for RoomLibrary
    /// </summary>
    public abstract class RoomLibraryException : Exception
    {
        /// <summary>
        /// Constructor for RoomLibraryException
        /// </summary>
        /// <param name="message">The message passed along to the base-Exception class</param>
        public RoomLibraryException(string message) : base(message) { }
    }
}
