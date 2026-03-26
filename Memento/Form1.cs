using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Memento
{
    public partial class Form1 : Form
    {
        GraphicEditor editor = new GraphicEditor();
        History history = new History();

        public Form1()
        {
            InitializeComponent();
            UpdateList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            if (int.TryParse(txtX.Text, out int x) && int.TryParse(txtY.Text, out int y))
            {
                history.Save(editor);
                editor.AddShape(name, x, y);
                UpdateList();
            }
        }

        private void btnMove_Click(object sender, EventArgs e)
        {
            if (lstShapes.SelectedIndex >= 0 &&
                int.TryParse(txtX.Text, out int x) &&
                int.TryParse(txtY.Text, out int y))
            {
                history.Save(editor);
                editor.MoveShape(lstShapes.SelectedIndex, x, y);
                UpdateList();
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstShapes.SelectedIndex >= 0)
            {
                history.Save(editor);
                editor.RemoveShape(lstShapes.SelectedIndex);
                UpdateList();
            }
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            history.Undo(editor);
            UpdateList();
        }

        private void UpdateList()
        {
            lstShapes.Items.Clear();
            foreach (var shape in editor.shapes)
                lstShapes.Items.Add($"{shape.name} ({shape.x},{shape.y})");
        }

        private void lstShapes_SelectedIndexChanged(object sender, EventArgs e)
        {

            int index = lstShapes.SelectedIndex;
            if (index >= 0 && index < editor.shapes.Count)
            {
                var shape = editor.shapes[index];
                txtName.Text = shape.name;
                txtX.Text = shape.x.ToString();
                txtY.Text = shape.y.ToString();
            }
        }
    }
}
