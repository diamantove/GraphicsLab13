using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;

sealed partial class SolarSystemWindow
{
    protected override void OnRenderFrame(FrameEventArgs args)
    {
        base.OnRenderFrame(args);
        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
        GL.UseProgram(program);
        GL.ActiveTexture(TextureUnit.Texture0);
        GL.BindTexture(TextureTarget.Texture2D, texture);
        GL.Uniform1(textureUnit, 0);

        float aspect = Math.Max(1, FramebufferSize.X) / (float)Math.Max(1, FramebufferSize.Y);
        Matrix4 projection = Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(45), aspect, 0.1f, 100f);
        Matrix4 view = Matrix4.LookAt(cameraPosition, cameraPosition + CameraForward(), Vector3.UnitY);
        GL.UniformMatrix4(this.projection, false, ref projection);
        GL.UniformMatrix4(_view, false, ref view);

        DrawInstance(0, Vector3.Zero, 1.55f, time * 0.45f);
        float[] distances = { 3.2f, 4.8f, 6.4f, 8.0f, 9.6f };
        float[] sizes = { .42f, .62f, .82f, .52f, .72f };
        for (int i = 0; i < distances.Length; i++)
        {
            float angle = time * (0.25f + i * 0.055f) + i * MathHelper.TwoPi / distances.Length;
            Vector3 position = new(MathF.Cos(angle) * distances[i], 0, MathF.Sin(angle) * distances[i]);
            DrawInstance(i + 1, position, sizes[i], time * (0.8f + i * 0.1f));
        }
        SwapBuffers();
    }

    private void DrawInstance(int objectIndex, Vector3 position, float size, float rotation)
    {
        Matrix4 model = Matrix4.CreateScale(size) * Matrix4.CreateRotationY(rotation) * Matrix4.CreateTranslation(position);
        GL.UniformMatrix4(this.model, false, ref model);

        GL.BindBuffer(BufferTarget.ArrayBuffer, _objectVbos[objectIndex]);
        GL.EnableVertexAttribArray(0);
        GL.EnableVertexAttribArray(1);
        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 5 * sizeof(float), 0);
        GL.VertexAttribPointer(1, 2, VertexAttribPointerType.Float, false, 5 * sizeof(float), 3 * sizeof(float));
        GL.DrawArrays(PrimitiveType.Triangles, 0, vertexCount);
        GL.DisableVertexAttribArray(0);
        GL.DisableVertexAttribArray(1);
        GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
    }
}
