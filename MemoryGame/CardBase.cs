namespace MemoryGame.Models
{
    public abstract class CardBase : ICard
    {
        public int Id { get; protected set; }
        public bool IsFlipped { get; protected set; }
        public bool IsMatched { get; protected set; }

        protected CardBase(int id)
        {
            Id = id;
        }

        public virtual void Flip()
        {
            if (!IsMatched)
                IsFlipped = !IsFlipped;
        }

        public virtual void SetMatched()
        {
            IsMatched = true;
            IsFlipped = true;
        }

        public abstract string GetDisplayContent();
    }
}
