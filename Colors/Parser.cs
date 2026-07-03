using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Colors
{
    internal class Parser
    {
        private readonly string filePath;
        private readonly Color[][] content;
        public Color[][] GetColorsBySections => content;
        public Color[] GetColors => content.SelectMany(x => x).ToArray();

        public Parser(string filePath)
        {
            this.filePath = filePath;
            content = Parse();
        }

        private Color[][] Parse()
        {
            string[] lines = File.ReadAllLines(filePath);
            int numberOfSections = lines.Count((line) => line == "") + 1;
            int currentSection = 0;
            List<Color> list = new List<Color>();
            Color[][] result = new Color[numberOfSections][];
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                if (line == "")
                {
                    result[currentSection] = list.ToArray();
                    list.Clear();
                    currentSection += 1;
                    continue;
                }
                string[] parts = line.Split(' ');
                IEnumerable<byte> rgb = parts[1].Split('.').Select((el) => byte.Parse(el));
                list.Add(new Color(parts[0], rgb.ElementAt(0), rgb.ElementAt(1), rgb.ElementAt(2)));
            }
            result[currentSection] = list.ToArray();
            return result;
        }
    }
}
