using System;
using System.IO;
using System.Windows.Forms;

namespace Colors
{
    public partial class Form1 : Form
    {
        public Color[] Colors = new Parser(Path.Combine(AppContext.BaseDirectory, "Colors.txt")).GetColors;
        public Form1()
        {
            InitializeComponent();
        }
    }

    public class Color
    {
        public readonly string Name;
        public readonly byte Red;
        public readonly byte Green;
        public readonly byte Blue;
        public override string ToString()
        {
            return $"{Name} {Red}.{Green}.{Blue}";
        }
        public Color(string name, byte red, byte green, byte blue)
        {
            Name = name;
            Red = red;
            Green = green;
            Blue = blue;
        }
    }
}
