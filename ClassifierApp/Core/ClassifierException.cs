namespace ClassifierApp.Core;

/// <summary>Kullanıcıya doğrudan gösterilebilecek, anlaşılır uygulama hatası.</summary>
public sealed class ClassifierException : Exception
{
    public ClassifierException(string title, string message, Exception? inner = null) : base(message, inner)
    {
        Title = title;
    }

    /// <summary>Mesaj kutusu başlığı (ör. "Model yüklenemedi").</summary>
    public string Title { get; }
}
