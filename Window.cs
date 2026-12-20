using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

sealed partial class SolarSystemWindow : GameWindow
{
    private int _program, _vertexShader, _fragmentShader, _texture;
    private readonly int[] _objectVbos = new int[6];
    private int _projection, _model, _view, _textureUnit;
    private int _vertexCount;
    private float _time;
    private Vector3 _cameraPosition = new(0, 2.5f, 13);
    private float _yaw = -MathHelper.PiOver2;
    private float _pitch = -0.12f;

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
        _texture = CreateTexture(Path.Combine(AppContext.BaseDirectory, "Assets", "space.jpg"));
        GL.Enable(EnableCap.DepthTest);
        GL.ClearColor(0.015f, 0.02f, 0.05f, 1f);
        GL.Viewport(0, 0, FramebufferSize.X, FramebufferSize.Y);
    }

    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);
        _time += (float)args.Time;
        var input = KeyboardState;
        if (input.IsKeyDown(Keys.Escape)) Close();

        Vector3 forward = CameraForward();
        Vector3 right = Vector3.Cross(forward, Vector3.UnitY).Normalized();
        float speed = 5f * (float)args.Time;
        if (input.IsKeyDown(Keys.W)) _cameraPosition += forward * speed;
        if (input.IsKeyDown(Keys.S)) _cameraPosition -= forward * speed;
        if (input.IsKeyDown(Keys.A)) _cameraPosition -= right * speed;
        if (input.IsKeyDown(Keys.D)) _cameraPosition += right * speed;
        if (input.IsKeyDown(Keys.Space)) _cameraPosition.Y += speed;
        if (input.IsKeyDown(Keys.LeftShift)) _cameraPosition.Y -= speed;
        if (input.IsKeyDown(Keys.Left)) _yaw -= 1.8f * (float)args.Time;
        if (input.IsKeyDown(Keys.Right)) _yaw += 1.8f * (float)args.Time;
        if (input.IsKeyDown(Keys.Up)) _pitch = MathHelper.Clamp(_pitch + 1.5f * (float)args.Time, -1.45f, 1.45f);
        if (input.IsKeyDown(Keys.Down)) _pitch = MathHelper.Clamp(_pitch - 1.5f * (float)args.Time, -1.45f, 1.45f);
    }

    private Vector3 CameraForward() => new(
        MathF.Cos(_pitch) * MathF.Cos(_yaw),
        MathF.Sin(_pitch),
        MathF.Cos(_pitch) * MathF.Sin(_yaw));

    protected override void OnFramebufferResize(FramebufferResizeEventArgs args) => GL.Viewport(0, 0, args.Width, args.Height);

    protected override void OnUnload()
    {
        GL.DeleteTexture(_texture);
        foreach (int vbo in _objectVbos)
            if (vbo != 0) GL.DeleteBuffer(vbo);
        GL.DeleteProgram(_program);
        GL.DeleteShader(_vertexShader);
        GL.DeleteShader(_fragmentShader);
        base.OnUnload();
    }
}
