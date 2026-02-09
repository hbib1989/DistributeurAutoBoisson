using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DistributeurAutoBoisson.Domain
{
    public class Recette
    {
        public string Nom { get; set; }
        public List<Ingredient> Ingredients { get; set; } = new List<Ingredient>();

        public double CoutRecette()
        {
            return Ingredients.Sum(i => i.CoutIngredient());
        }

        public double PrixAvecMarge()
        {
            return CoutRecette() * 1.3;
        }
    }
}
