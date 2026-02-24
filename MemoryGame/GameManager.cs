using System;
using System.Collections.Generic;
using System.Linq;
using MemoryGame.Models;

namespace MemoryGame.Logic
{
    public class GameManager
    {
        public List<ICard> Cards { get; private set; } = new List<ICard>();

        private ICard _firstSelected;
        private ICard _secondSelected;
        private Random _rnd = new Random();

        public void InitializeGame()
        {
            Cards.Clear();

            var imagePaths = new List<string>
{
    @"foto\Screenshot_13-5-2025_8565_www.bing.com.jpeg",
    @"foto\Sim papa polyubila بصوت السناجب 🐿.png",
    @"foto\67 FUNK - SLOWED-Itz Daksh Music-KKBOX.jpg",
    @"foto\2025-06-05_b3c118d6858b18.webp",
    @"foto\222736802-car-after-accident-dirty-and-rusty-car-broken-and-ugly-car-high-quality-photo.jpg",
    @"foto\camion-pompieri-per-bambini-macchina-vigili-del-fuoco-con-cannone-d-acqua.jpg",
    @"foto\download (1).jpg",
    @"foto\download.jpg",
    @"foto\File multimediali (2).jpg",
    @"foto\File multimediali.png",
    @"foto\hq720.jpg",
    @"foto\hqdefault.jpg",
    @"foto\images.jpg",
    @"foto\ishowspeed-try.png",
    @"foto\pol-strada-masserano-brusnengo-004.paint"
};


            int id = 0;

            foreach (var path in imagePaths)
            {
                Cards.Add(new ImageCard(id++, path));
                Cards.Add(new ImageCard(id++, path));
            }

            Cards = Cards.OrderBy(c => _rnd.Next()).ToList();

            _firstSelected = null;
            _secondSelected = null;
        }

        public bool CanFlipCard(ICard card)
        {
            if (card == null) return false;
            if (card.IsMatched) return false;
            if (card.IsFlipped) return false;
            if (_firstSelected != null && _secondSelected != null) return false;
            return true;
        }

        public void FlipCard(ICard card)
        {
            if (!CanFlipCard(card)) return;

            card.Flip();

            if (_firstSelected == null)
                _firstSelected = card;
            else if (_secondSelected == null)
            {
                _secondSelected = card;
                CheckMatch();
            }
        }

        private void CheckMatch()
        {
            if (_firstSelected.GetDisplayContent() ==
                _secondSelected.GetDisplayContent())
            {
                _firstSelected.SetMatched();
                _secondSelected.SetMatched();
                ResetSelection();
            }
        }

        public void ResetSelection()
        {
            _firstSelected = null;
            _secondSelected = null;
        }

        public bool IsGameFinished()
        {
            return Cards.All(c => c.IsMatched);
        }
    }
}
