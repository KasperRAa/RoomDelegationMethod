using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary.Regulations
{
    public class Regulation<Blueprint, Placement, Building>
        where Blueprint : RoomBlueprint
        where Placement : RoomPlacement<Blueprint>
        where Building : Floor<Blueprint, Placement, Building>
    {
        private List<Rule<Blueprint, Placement, Building>> _rules = new();
        private List<Scale<Blueprint, Placement, Building>> _scales = new();

        public void AddRule(Rule<Blueprint, Placement, Building> rule) => _rules.Add(rule);
        public void AddScale(Scale<Blueprint, Placement, Building> scale) => _scales.Add(scale);

        public void Regulate(Placement placement, Building building, Settings settings)
        {
            foreach (var rule in _rules)
            {
                placement.IsLegal = rule.CheckLegality(placement, building);
                if (!placement.IsLegal) return;
            }

            foreach (var scale in _scales)
            {
                placement.Weight += scale.CheckWeight(placement, building);
            }
            if (placement.Weight < 1)
            {
                if (settings.WeightsLessThan1AreLegal)
                {
                    placement.Weight = 1;
                }
                else
                {
                    placement.IsLegal = false;
                }
            }
        }
    }
}
