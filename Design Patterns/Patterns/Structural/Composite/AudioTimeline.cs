using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patterns.Structural.Composite
{
    public class AudioTimeline
    {
        private readonly List<TimeSpan> _cuts;

        public string Title { get; set; }
        public TimeSpan StartTime { get; set; } = TimeSpan.Zero;
        public TimeSpan EndTime { get; set; }

        public IEnumerable<TimeSpan> Cuts => _cuts; //public IEnumerable<TimeSpan> Cuts { get { return _cuts; } }
        public AudioTimeline(TimeSpan startTime, TimeSpan EndTime)
        {
            this.StartTime = startTime;
            this.EndTime = EndTime;
        }

        public void AddCut(TimeSpan cut) 
        {
            _cuts.Add(cut);
        }

        public void RemoveCut(TimeSpan cut)
        {
            _cuts.Remove(cut);
        }

        public IEnumerable<string> ToOutputLines()
        {
            List<string> outputLines = new List<string>();
            outputLines.Add(Title);
            outputLines.Add(StartTime.ToString());
            outputLines.Add(EndTime.ToString());

            return outputLines;
        }

        public void Clear() { }

        //public bool Contains(TimeSpan cut)
        //{

        //}

        //public bool Intersects(TimeSpan cut) { }

        //public int Count => _cuts.Count;
        //public bool IsReadOnly => true;
        //public bool Remove(TimeSpan cut) { }
        //public override string ToString() { }
        //public TimeSpan ToTimeSpan() { }
        //public TimeSpan ToTimeSpan(TimeSpan cut) { }

    }
}
