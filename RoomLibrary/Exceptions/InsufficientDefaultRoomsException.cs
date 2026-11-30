using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary.Exceptions
{
    /// <summary>
    /// Exception for when the Floor is being constructed without the basic rooms needed in the default list
    /// </summary>
    public class InsufficientDefaultRoomsException : RoomLibraryException
    {
        /// <summary>
        /// A dictionary listing whether default rooms are present
        /// </summary>
        public readonly IReadOnlyDictionary<string, bool> DefaultRooms;
        internal InsufficientDefaultRoomsException(Dictionary<string, bool> defaultRooms) : base($"There were insufficient default rooms ({defaultRooms.Values.Count(value => value)}/{defaultRooms.Count})")
        {
            DefaultRooms = defaultRooms;
        }
    }
}
