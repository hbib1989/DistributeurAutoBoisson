using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DistributeurAutoBoisson.Domain
{
    public class Ingredient
    {
        public string Nom { get; set; }
        public double PrixParDose { get; set; }

        public double CoutIngredient()
        {
            return PrixParDose ;
        }
    }
}
