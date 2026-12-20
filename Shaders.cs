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
        _vertexShader = Compile(ShaderType.VertexShader, VertexSource);
        _fragmentShader = Compile(ShaderType.FragmentShader, FragmentSource);
        _program = GL.CreateProgram();
        GL.AttachShader(_program, _vertexShader);
        GL.AttachShader(_program, _fragmentShader);
        GL.LinkProgram(_program);
        GL.GetProgram(_program, GetProgramParameterName.LinkStatus, out int linked);
        if (linked == 0) throw new Exception(GL.GetProgramInfoLog(_program));
        _model = GL.GetUniformLocation(_program, "model");
        _view = GL.GetUniformLocation(_program, "view");
        _projection = GL.GetUniformLocation(_program, "projection");
        _textureUnit = GL.GetUniformLocation(_program, "planetTexture");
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
