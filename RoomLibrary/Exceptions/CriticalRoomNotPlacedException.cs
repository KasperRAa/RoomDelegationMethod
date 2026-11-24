using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary.Exceptions
{
    public class CriticalRoomNotPlacedException : RoomLibraryException
    {
        public CriticalRoomNotPlacedException() : base("Construction finished without placing all required rooms")
        {
        }
    }
}
