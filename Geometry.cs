using OpenTK.Graphics.OpenGL4;

sealed partial class SolarSystemWindow
{
    private void InitModel()
    {
        float[] vertices = ObjLoader.Load(Path.Combine(AppContext.BaseDirectory, "Assets", "gear.obj"));
        vertexCount = vertices.Length / 5;
        for (int i = 0; i < objectVbos.Length; i++)
        {
            objectVbos[i] = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, objectVbos[i]);
            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.StaticDraw);
            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
        }
    }
}
