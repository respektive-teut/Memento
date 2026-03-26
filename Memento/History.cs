using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Memento
{
    public class History
    {
        private Stack<Memento> _history = new Stack<Memento>();

        public void Save(GraphicEditor editor)
        {
            _history.Push(editor.Save());
        }

        public void Undo(GraphicEditor editor)
        {
            if (_history.Count > 0)
                editor.Restore(_history.Pop());
        }
    }
}
