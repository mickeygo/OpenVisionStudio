namespace VisionStudio.Common;

public static class IResultExtensions
{
    extension<T>(IResult<T> result)
    {
        /// <summary>
        /// 获取默认的第一个值，集合为空时会抛出异常。
        /// </summary>
        public T Value => result.Values[0];

        /// <summary>
        /// 获取默认的第一个值，集合为空时会返回默认值。
        /// </summary>
        public T? ValueOrDefault => result.Values.Count > 0 ? result.Values[0] : default;
    }
}
