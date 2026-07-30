namespace VisionStudio.Common;

/// <summary>
/// ID 生成器。
/// </summary>
public sealed class IdGenerator
{
    /// <summary>
    /// 生成唯一 UUID。
    /// </summary>
    /// <returns></returns>
    public static string New() => Guid.CreateVersion7().ToString("N");
}
