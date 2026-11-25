using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace TaxiCarManagement_Api.Services;


public static class ResizeImageService
{
    public record DriverImageResizingDto(byte[] Profile, byte[] Avatar);

    public static async Task<DriverImageResizingDto> ProcessAsync(
        byte[] source,
        System.Drawing.Size sProfile,
        System.Drawing.Size sAvatar)
    {
        var msrc = new MemoryStream(source);
        var imgrgb = await Image.LoadAsync<Rgb24>(msrc);
        
        var bProfil = await ResizeAsync(
            imgrgb,
            sProfile);
        var bAvatar = await ResizeAsync(
            imgrgb,
            sAvatar);

        return new DriverImageResizingDto(bProfil, bAvatar);
    }


    private static async Task<byte[]> ResizeAsync(
        Image<Rgb24> original,
        System.Drawing.Size size,
        CancellationToken cancellationToken = default)
    {
        using Image<Rgb24> resized = original.Clone(
            Configuration.Default,
            context => context.Resize(new ResizeOptions
            {
                Size = new Size(size.Width, size.Height),
                Mode = ResizeMode.Crop,
                Position = AnchorPositionMode.Center
            })
        );

        using var output = new MemoryStream();

        await resized.SaveAsJpegAsync(
            output,
            new JpegEncoder
            {
                Quality = 100
            },
            cancellationToken
        );

        return output.ToArray();
    }

}