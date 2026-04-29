using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patterns.Behavioral.Command
{
    public abstract class TextManipulationBaseCommand : ITextManipulationCommand
    {
        public StringBuilder Sb { get; set; }   //public StringBuilder Sb { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        protected readonly List<string> Entries = new List<string>();

        // MAKE COMMANDS ABSTRACT IN TO FORCE IMPLIMENTATION DOWN THE RECEPIENT
        public abstract void Execute(string text);
        public abstract void UnExecute();
    }
}
