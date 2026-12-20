using OpenTK.Mathematics;

static class ObjLoader
{
    public static float[] Load(string filename)
    {
        var positions = new List<Vector3>();
        var texCoords = new List<Vector2>();
        var result = new List<float>();
        foreach (string raw in File.ReadLines(filename))
        {
            string line = raw.Trim();
            if (line.StartsWith("v "))
            {
                string[] p = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                positions.Add(new(float.Parse(p[1], System.Globalization.CultureInfo.InvariantCulture), float.Parse(p[2], System.Globalization.CultureInfo.InvariantCulture), float.Parse(p[3], System.Globalization.CultureInfo.InvariantCulture)));
            }
            else if (line.StartsWith("vt "))
            {
                string[] p = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                texCoords.Add(new(float.Parse(p[1], System.Globalization.CultureInfo.InvariantCulture), float.Parse(p[2], System.Globalization.CultureInfo.InvariantCulture)));
            }
            else if (line.StartsWith("f "))
            {
                string[] face = line.Split(' ', StringSplitOptions.RemoveEmptyEntries)[1..];
                for (int i = 1; i < face.Length - 1; i++)
                {
                    AddVertex(result, face[0], positions, texCoords);
                    AddVertex(result, face[i], positions, texCoords);
                    AddVertex(result, face[i + 1], positions, texCoords);
                }
            }
        }
        return result.ToArray();
    }

    private static void AddVertex(List<float> result, string value, List<Vector3> positions, List<Vector2> texCoords)
    {
        string[] parts = value.Split('/');
        Vector3 p = positions[int.Parse(parts[0]) - 1];
        Vector2 uv = parts.Length > 1 && parts[1].Length > 0 ? texCoords[int.Parse(parts[1]) - 1] : Vector2.Zero;
        result.AddRange(new[] { p.X, p.Y, p.Z, uv.X, uv.Y });
    }
}
