using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Memento
{
    public class GraphicEditor
    {
        public List<(string name, int x, int y)> shapes = new List<(string name, int x, int y)>();

        public void AddShape(string name, int x, int y)
        {
            shapes.Add((name, x, y));
        }

        public void RemoveShape(int index)
        {
            if (index >= 0 && index < shapes.Count)
                shapes.RemoveAt(index);
        }

        public void MoveShape(int index, int x, int y)
        {
            if (index >= 0 && index < shapes.Count)
                shapes[index] = (shapes[index].name, x, y);
        }

        public Memento Save()
        {
            return new Memento(shapes);
        }

        public void Restore(Memento memento)
        {
            shapes = new List<(string name, int x, int y)>(memento.ShapesState);
        }

        public string GetShapesInfo()
        {
            if (shapes.Count == 0) return "Список порожній";
            string info = "";
            for (int i = 0; i < shapes.Count; i++)
                info += $"{i + 1}. {shapes[i].name} ({shapes[i].x},{shapes[i].y})\n";
            return info;
        }
    }
}
