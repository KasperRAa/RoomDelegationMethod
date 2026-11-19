using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary.InternalOnly
{
    internal sealed class PriorityBlueprint<Blueprint> : IComparable<PriorityBlueprint<Blueprint>> where Blueprint : RoomBlueprint
    {

        public Blueprint TheBlueprint { get; set; }
        public int Priority { get; set; }

        public PriorityBlueprint(Blueprint blueprint, int priority)
        {
            TheBlueprint = blueprint;
            Priority = priority;
        }

        public int CompareTo(PriorityBlueprint<Blueprint>? other) => other?.Priority.CompareTo(Priority) ?? 0;
    }
}
