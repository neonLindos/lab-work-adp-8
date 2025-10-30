using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_work_adp_8.Task1.decorators
{
   public class ChocolateDecorator : BeverageDecorator
    {
        public ChocolateDecorator(IBeverage b) : base(b) { }

        public override double GetCost() => base.GetCost() + 15.0;
        public override string GetDescription() => base.GetDescription() + ", Шоколад";
    }
}
