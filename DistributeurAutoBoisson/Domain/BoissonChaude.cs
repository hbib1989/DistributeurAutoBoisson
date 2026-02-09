using DistributeurAutoBoisson.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DistributeurAutoBoisson.Domain
{
    public class BoissonChaude : Boisson
    {
        public BoissonChaude() 
        {
            TypeBoisson = EnumTypeBoisson.BoissonChaude;
        }
    }
}
