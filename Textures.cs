using OpenTK.Graphics.OpenGL4;
using StbImageSharp;

sealed partial class SolarSystemWindow
{
    private static int CreateTexture(string filename)
    {
        StbImage.stbi_set_flip_vertically_on_load(1);
        using var stream = File.OpenRead(filename);
        var image = ImageResult.FromStream(stream, ColorComponents.RedGreenBlueAlpha);
        int id = GL.GenTexture();
        GL.BindTexture(TextureTarget.Texture2D, id);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
        GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba, image.Width, image.Height, 0, PixelFormat.Rgba, PixelType.UnsignedByte, image.Data);
        GL.BindTexture(TextureTarget.Texture2D, 0);
        return id;
    }
}
