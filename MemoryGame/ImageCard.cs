namespace MemoryGame.Models
{
    public class ImageCard : CardBase
    {
        public string ImagePath { get; private set; }

        public ImageCard(int id, string path) : base(id)
        {
            ImagePath = path;
        }

        public override string GetDisplayContent()
        {
            return ImagePath;
        }
    }
}
