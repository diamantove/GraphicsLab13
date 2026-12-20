using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

sealed partial class SolarSystemWindow : GameWindow
{
    private int program, vertexShader, fragmentShader, texture;
    private readonly int[] _objectVbos = new int[6];
    private int projection, model, _view, textureUnit;
    private int vertexCount;
    private float time;
    private Vector3 cameraPosition = new(0, 2.5f, 13);
    private float yaw = -MathHelper.PiOver2;
    private float pitch = -0.12f;

    public SolarSystemWindow() : base(GameWindowSettings.Default, new NativeWindowSettings
    {
        ClientSize = new Vector2i(1000, 700),
        Title = "Solar system - OBJ instances",
        APIVersion = new Version(3, 3),
        Profile = ContextProfile.Compatability
    }) { VSync = VSyncMode.On; }

    protected override void OnLoad()
    {
        base.OnLoad();
        InitShaders();
        InitModel();
        texture = CreateTexture(Path.Combine(AppContext.BaseDirectory, "Assets", "space.jpg"));
        GL.Enable(EnableCap.DepthTest);
        GL.ClearColor(0.015f, 0.02f, 0.05f, 1f);
        GL.Viewport(0, 0, FramebufferSize.X, FramebufferSize.Y);
    }

    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);
        time += (float)args.Time;
        var input = KeyboardState;
        if (input.IsKeyDown(Keys.Escape)) Close();

        Vector3 forward = CameraForward();
        Vector3 right = Vector3.Cross(forward, Vector3.UnitY).Normalized();
        float speed = 5f * (float)args.Time;
        if (input.IsKeyDown(Keys.W)) cameraPosition += forward * speed;
        if (input.IsKeyDown(Keys.S)) cameraPosition -= forward * speed;
        if (input.IsKeyDown(Keys.A)) cameraPosition -= right * speed;
        if (input.IsKeyDown(Keys.D)) cameraPosition += right * speed;
        if (input.IsKeyDown(Keys.Space)) cameraPosition.Y += speed;
        if (input.IsKeyDown(Keys.LeftShift)) cameraPosition.Y -= speed;
        if (input.IsKeyDown(Keys.Left)) yaw -= 1.8f * (float)args.Time;
        if (input.IsKeyDown(Keys.Right)) yaw += 1.8f * (float)args.Time;
        if (input.IsKeyDown(Keys.Up)) pitch = MathHelper.Clamp(pitch + 1.5f * (float)args.Time, -1.45f, 1.45f);
        if (input.IsKeyDown(Keys.Down)) pitch = MathHelper.Clamp(pitch - 1.5f * (float)args.Time, -1.45f, 1.45f);
    }

    private Vector3 CameraForward() => new(
        MathF.Cos(pitch) * MathF.Cos(yaw),
        MathF.Sin(pitch),
        MathF.Cos(pitch) * MathF.Sin(yaw));

    protected override void OnFramebufferResize(FramebufferResizeEventArgs args) => GL.Viewport(0, 0, args.Width, args.Height);

    protected override void OnUnload()
    {
        GL.DeleteTexture(texture);
        foreach (int vbo in _objectVbos)
            if (vbo != 0) GL.DeleteBuffer(vbo);
        GL.DeleteProgram(program);
        GL.DeleteShader(vertexShader);
        GL.DeleteShader(fragmentShader);
        base.OnUnload();
    }
}
