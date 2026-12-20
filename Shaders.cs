using OpenTK.Graphics.OpenGL4;

sealed partial class SolarSystemWindow
{
    private static readonly string VertexSource = @"
        #version 330 core
        layout(location = 0) in vec3 coord;
        layout(location = 1) in vec2 texCoord;
        uniform mat4 model;
        uniform mat4 view;
        uniform mat4 projection;
        out vec2 uv;
        void main() {
            gl_Position = projection * view * model * vec4(coord, 1.0);
            uv = texCoord;
        }
    ";

    private static readonly string FragmentSource = @"
        #version 330 core
        in vec2 uv;
        uniform sampler2D planetTexture;
        out vec4 result;
        void main() { result = texture(planetTexture, uv); }
    ";

    private void InitShaders()
    {
        vertexShader = Compile(ShaderType.VertexShader, VertexSource);
        fragmentShader = Compile(ShaderType.FragmentShader, FragmentSource);
        program = GL.CreateProgram();
        GL.AttachShader(program, vertexShader);
        GL.AttachShader(program, fragmentShader);
        GL.LinkProgram(program);
        GL.GetProgram(program, GetProgramParameterName.LinkStatus, out int linked);
        if (linked == 0) throw new Exception(GL.GetProgramInfoLog(program));
        model = GL.GetUniformLocation(program, "model");
        _view = GL.GetUniformLocation(program, "view");
        projection = GL.GetUniformLocation(program, "projection");
        textureUnit = GL.GetUniformLocation(program, "planetTexture");
    }

    private static int Compile(ShaderType type, string source)
    {
        int shader = GL.CreateShader(type);
        GL.ShaderSource(shader, source);
        GL.CompileShader(shader);
        GL.GetShader(shader, ShaderParameter.CompileStatus, out int ok);
        if (ok == 0) throw new Exception(GL.GetShaderInfoLog(shader));
        return shader;
    }
}
