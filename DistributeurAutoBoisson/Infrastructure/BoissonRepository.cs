using DistributeurAutoBoisson.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DistributeurAutoBoisson.Infrastructure
{   
    public class BoissonRepository
    {
        public List<Boisson> GetBoissons()
        {
            return new List<Boisson>
            {
                new BoissonChaude { Id = 1, Nom = "Café", Prix = 1.0 },
                new BoissonChaude { Id = 2, Nom = "Thé", Prix = 2.0 },
                new BoissonChaude { Id = 3, Nom = "Chocolat", Prix = 1.0 },
            };            
        }
        public List<Supplement> GetSupplements()
        {
            return new List<Supplement>
            {
                new Supplement { Id = 1, Nom = "Sucre", Prix = 0.1 },
                new Supplement { Id = 3, Nom = "Lait", Prix = 0.4 }
            };
        }
    }
}
