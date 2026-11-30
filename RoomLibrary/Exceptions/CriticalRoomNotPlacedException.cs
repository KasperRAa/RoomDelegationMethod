using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary.Exceptions
{
    /// <summary>
    /// Exception for when a Floor has finished constructing without a critical room being placed
    /// </summary>
    public class CriticalRoomNotPlacedException : RoomLibraryException
    {
        /// <summary>
        /// Parameterless constructor
        /// </summary>
        public CriticalRoomNotPlacedException() : base("Construction finished without placing all required rooms")
        {
        }
    }
}
