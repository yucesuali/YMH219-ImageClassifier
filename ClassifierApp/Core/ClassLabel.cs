namespace ClassifierApp.Core;

/// <summary>Bir sınıfın model adı, Türkçe adı ve el simgesi.</summary>
public sealed record ClassLabel(string Key, string Name, string Symbol)
{
    /// <summary>Ekranda gösterilecek ad: "Taş ✊".</summary>
    public string DisplayName => string.IsNullOrEmpty(Symbol) ? Name : $"{Name} {Symbol}";

    private static readonly Dictionary<string, ClassLabel> Known = new(StringComparer.OrdinalIgnoreCase)
    {
        ["rock"] = new("rock", "Taş", "✊"),       // ✊
        ["paper"] = new("paper", "Kağıt", "✋"),    // ✋
        ["scissors"] = new("scissors", "Makas", "✌"), // ✌
    };

    /// <summary>Model anahtarına karşılık gelen etiketi verir; bilinmeyen sınıf adı olduğu gibi gösterilir.</summary>
    public static ClassLabel From(string key) =>
        Known.TryGetValue(key, out ClassLabel? label) ? label : new ClassLabel(key, key, string.Empty);
}
