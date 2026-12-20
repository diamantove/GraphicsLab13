using OpenTK.Graphics.OpenGL4;

sealed partial class SolarSystemWindow
{
    private void InitModel()
    {
        float[] vertices = ObjLoader.Load(Path.Combine(AppContext.BaseDirectory, "Assets", "gear.obj"));
        _vertexCount = vertices.Length / 5;
        for (int i = 0; i < _objectVbos.Length; i++)
        {
            _objectVbos[i] = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, _objectVbos[i]);
            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.StaticDraw);
            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
        }
    }
}
