using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_work_adp_8.Task1
{
    public class Coffee : IBeverage
    {
        public double GetCost() => 50.0;
        public string GetDescription() => "Кофе";
    }
}
