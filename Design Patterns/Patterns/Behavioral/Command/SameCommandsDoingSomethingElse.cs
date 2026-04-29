using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patterns.Behavioral.Command
{
    public class SameCommandsDoingSomethingElse : TextManipulationBaseCommand
    {
        public override void Execute(string value)
        {
            Sb.Append(value.ToString());
            Entries.Add(value.ToString());
        }

        public override void UnExecute()
        {
            var entryLength = Entries[Entries.Count - 1].Length;
            var totalLength = Sb.Length;

        }
    }
}
