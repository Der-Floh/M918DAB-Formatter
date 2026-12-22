using System.ComponentModel;
using System.Globalization;
using System.Runtime.Serialization;
using System.Windows.Media;
using System.Windows.Media.Imaging;

using M918DAB_Formatter.Models;

namespace M918DAB_Formatter.Services;

public sealed class AudioReader(IProcessRunner processRunner) : IAudioReader
{
    private const int CoverPixelWidth = 288;

    private readonly IProcessRunner _processRunner = processRunner ?? throw new ArgumentNullException(nameof(processRunner));

    public AudioDetails? ReadDetails(FfmpegTools tools, string path, CancellationToken cancellationToken = default)
    {
        if (tools is null)
            throw new ArgumentNullException(nameof(tools));

        try
        {
            using var json = ReadOutput(tools.Ffprobe, ["-v", "error", "-show_format", "-show_streams", "-of", "json", path], cancellationToken);
            return FfprobeReport.Parse(json).ToDetails();
        }
        catch (Exception ex) when (ex is ProcessFailedException or SerializationException)
        {
            return null;
        }
    }

    public ImageSource? ReadCover(FfmpegTools tools, string path, int stream, CancellationToken cancellationToken = default)
    {
        if (tools is null)
            throw new ArgumentNullException(nameof(tools));

        var source = $"0:{stream.ToString(CultureInfo.InvariantCulture)}";
        try
        {
            using var image = ReadOutput(tools.Ffmpeg, ["-v", "error", "-nostdin", "-i", path, "-map", source, "-frames:v", "1", "-c", "copy", "-f", "image2pipe", "pipe:1"], cancellationToken);
            return Decode(image);
        }
        catch (Exception ex) when (ex is ProcessFailedException or Win32Exception or NotSupportedException or FileFormatException)
        {
            return null;
        }
    }

    private MemoryStream ReadOutput(string executablePath, IReadOnlyList<string> arguments, CancellationToken cancellationToken)
    {
        var buffer = new MemoryStream();
        _processRunner.Run(executablePath, arguments, output => output.CopyTo(buffer), cancellationToken);
        buffer.Position = 0;
        return buffer;
    }

    private static ImageSource Decode(Stream image)
    {
        var bitmap = new BitmapImage();
        bitmap.BeginInit();
        bitmap.CacheOption = BitmapCacheOption.OnLoad;
        bitmap.DecodePixelWidth = CoverPixelWidth;
        bitmap.StreamSource = image;
        bitmap.EndInit();
        bitmap.Freeze();
        return bitmap;
    }
}
