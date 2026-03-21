using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace Terr3D.Server.WorldGen;

public static class WorldHelpers
{
    /// <summary>
    /// Samples an image using real numbers. Uses bilinear interpolation to interpolate the result
    /// </summary>
    public static Rgba32 SampleBilinear(Image<Rgba32> image, float x, float y)
    {
        x = Math.Clamp(x, 0, image.Width - 1);
        y = Math.Clamp(y, 0, image.Height - 1);

        int x1 = (int)Math.Floor(x);
        int y1 = (int)Math.Floor(y);

        int x2 = Math.Min(x1 + 1, image.Width - 1);
        int y2 = Math.Min(y1 + 1, image.Height - 1);

        float fx = x - x1;
        float fy = y - y1;

        Rgba32 c00 = image[x1, y1]; // Top-Left
        Rgba32 c10 = image[x2, y1]; // Top-Right
        Rgba32 c01 = image[x1, y2]; // Bottom-Left
        Rgba32 c11 = image[x2, y2]; // Bottom-Right

        float inverseFx = 1.0f - fx;
        float inverseFy = 1.0f - fy;

        float w00 = inverseFx * inverseFy;
        float w10 = fx * inverseFy;
        float w01 = inverseFx * fy;
        float w11 = fx * fy;

        byte r = (byte)(c00.R * w00 + c10.R * w10 + c01.R * w01 + c11.R * w11);
        byte g = (byte)(c00.G * w00 + c10.G * w10 + c01.G * w01 + c11.G * w11);
        byte b = (byte)(c00.B * w00 + c10.B * w10 + c01.B * w01 + c11.B * w11);
        byte a = (byte)(c00.A * w00 + c10.A * w10 + c01.A * w01 + c11.A * w11);

        return new Rgba32(r, g, b, a);
    }
}