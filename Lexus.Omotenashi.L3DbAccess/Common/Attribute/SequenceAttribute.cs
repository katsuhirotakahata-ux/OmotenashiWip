using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

/// <summary>
/// 自動採番列指定用属性
/// </summary>
public class SequenceAttribute : CommonSequenceAttribute
{
    /// <summary>SEQUENCE指定属性</summary>
    /// <param name="name">SEQUENCE名</param>
    public SequenceAttribute(string name)
        : base(name)
    {
    }
}