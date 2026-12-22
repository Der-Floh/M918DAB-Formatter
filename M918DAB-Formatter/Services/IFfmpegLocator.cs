using M918DAB_Formatter.Models;

namespace M918DAB_Formatter.Services;

public interface IFfmpegLocator
{
    /// <returns>FFmpeg from the app's own folder or the PATH, or <see langword="null"/> if it isn't installed.</returns>
    FfmpegTools? Find();
}
