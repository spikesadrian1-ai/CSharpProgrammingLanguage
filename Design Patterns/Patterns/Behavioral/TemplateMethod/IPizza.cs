using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patterns.Behavioral.TemplateMethod
{
    public interface IPizza
    {
        /*  

        */
        void Bake(/*List<string> ingredients*/);
        void Cut();
        void Box();
    }
}
