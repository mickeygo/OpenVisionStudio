namespace VisionStudio.Common;

/// <summary>
/// 表示结果接口。
/// </summary>
public interface IResult
{
    /// <summary>
    /// 是否成功。
    /// </summary>
    bool IsSuccess { get; }

    /// <summary>
    /// 获取错误消息集合。
    /// </summary>
    IReadOnlyList<string> Errors { get; }
}

/// <summary>
/// 表示带有值的结果接口。
/// </summary>
/// <typeparam name="T"></typeparam>
public interface IResult<T> : IResult
{
    IReadOnlyList<T> Values { get; }
}

/// <summary>
/// 表示带有值的结果。
/// </summary>
/// <typeparam name="T"></typeparam>
public class Result<T> : IResult<T>
{
    public bool IsSuccess => Errors.Count == 0;

    public IReadOnlyList<T> Values { get; }

    public IReadOnlyList<string> Errors { get; }

    protected internal Result()
    {
        Values = [];
        Errors = [];
    }

    protected internal Result(IEnumerable<T> values)
    {
        Values = [.. values];
        Errors = [];
    }

    protected internal Result(IEnumerable<string> errorMessages)
    {
        Values = [];
        Errors = [.. errorMessages];
    }
}

/// <summary>
/// 表示带有无效值的结果。
/// </summary>
public sealed class Result : Result<Void>
{
    private Result()
    {
    }

    private Result(IEnumerable<string> errorMessages) : base(errorMessages)
    {
    }

    /// <summary>
    /// 成功
    /// </summary>
    /// <returns></returns>
    public static Result Ok()
    {
        return new Result();
    }

    /// <summary>
    /// 成功
    /// </summary>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="value"></param>
    /// <returns></returns>
    public static Result<TValue> Ok<TValue>(TValue value)
    {
        return new Result<TValue>([value]);
    }

    /// <summary>
    /// 失败
    /// </summary>
    /// <param name="errorMessage">错误消息</param>
    /// <returns></returns>
    public static Result Fail(string errorMessage)
    {
        return new Result([errorMessage]);
    }

    /// <summary>
    /// 失败
    /// </summary>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="errorMessage">错误消息</param>
    /// <returns></returns>
    public static Result<TValue> Fail<TValue>(string errorMessage)
    {
        return new Result<TValue>([errorMessage]);
    }
}