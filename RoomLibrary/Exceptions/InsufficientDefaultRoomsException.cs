using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary.Exceptions
{
    public class InsufficientDefaultRoomsException : RoomLibraryException
    {
        public readonly IReadOnlyDictionary<string, bool> DefaultRooms;
        public InsufficientDefaultRoomsException(Dictionary<string, bool> defaultRooms) : base($"There were insufficient default rooms ({defaultRooms.Values.Count(value => value)}/{defaultRooms.Count})")
        {
            DefaultRooms = defaultRooms;
        }
    }
}
