namespace XeniaManager.BigScreen.Models.Settings;

/// <summary>
/// A displayable XConfig enum option for settings dropdowns.
/// </summary>
public class XConfigOption<T>(T value, string displayName)
{
    /// <summary>
    /// The underlying enum value.
    /// </summary>
    public T Value { get; } = value;

    /// <summary>
    /// Human-readable label shown in the dropdown.
    /// </summary>
    public string DisplayName { get; } = displayName;
}
