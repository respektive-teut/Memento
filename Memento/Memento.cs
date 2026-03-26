using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Memento
{
    public class Memento
    {
        public List<(string name, int x, int y)> ShapesState { get; private set; }

        public Memento(List<(string name, int x, int y)> shapes)
        {
            ShapesState = new List<(string name, int x, int y)>(shapes);
        }
    }
}
