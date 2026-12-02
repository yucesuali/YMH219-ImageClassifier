namespace Trainer;

/// <summary>Kullanıcıya doğrudan gösterilebilecek, anlaşılır eğitim hatası.</summary>
public sealed class TrainerException : Exception
{
    public TrainerException(string message, Exception? inner = null) : base(message, inner)
    {
    }
}
