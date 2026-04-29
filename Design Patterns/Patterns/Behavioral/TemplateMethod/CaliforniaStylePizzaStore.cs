using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patterns.Behavioral.TemplateMethod
{
    internal class CaliforniaStylePizzaStore : BasePizzaStore
    {
        public override void CookPizza()
        {
            throw new NotImplementedException();
        }

        public override void MakePizza()
        {
            throw new NotImplementedException();
        }

        public override void TakeOrder()
        {
            throw new NotImplementedException();
        }
    }
}
