using OpenTK.Graphics.OpenGL4;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace Terr3D.Client.Resources;

public class Texture : GPU_Resource
{
    public Texture(string path)
    {
        using Image<Rgba32> image = Image.Load<Rgba32>(path);
        _resHandle = GL.GenTexture();
        GL.BindTexture(TextureTarget.Texture2D, this);

        image.ProcessPixelRows(accessor =>
        {
            byte[] pixels = new byte[image.Width * image.Height * 4];
            for (int y = 0; y < image.Height; y++)
            {
                var row = accessor.GetRowSpan(y);
                System.Runtime.InteropServices.MemoryMarshal.AsBytes(row).CopyTo(pixels.AsSpan(y * image.Width * 4));
            }

            GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba,
                          image.Width, image.Height, 0,
                          PixelFormat.Rgba, PixelType.UnsignedByte, pixels);
        });
        
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
    }

    public override void Dispose()
    {
        if (_resHandle != 0)
        {
            GL.DeleteTexture(_resHandle);
        }
        base.Dispose();
    }
}