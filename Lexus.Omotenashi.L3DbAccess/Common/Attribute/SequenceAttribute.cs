using System;

/// <summary>
/// 自動採番列指定用属性
/// </summary>
public class SequenceAttribute : Attribute
{
    private string _sequenceName = string.Empty;
    /// <summary>SEQUENCE名</summary>
    public string SequenceName {
        get {
            return _sequenceName;
        }
    }
    
    /// <summary>SEQUENCE指定属性</summary>
    /// <param name="name">SEQUENCE名</param>
    public SequenceAttribute(string name)
    {
        _sequenceName = name;
    }
}