namespace MemoryGame.Models
{
    public interface ICard
    {
        bool IsFlipped { get; }
        bool IsMatched { get; }

        void Flip();
        void SetMatched();
        string GetDisplayContent();
    }
}
