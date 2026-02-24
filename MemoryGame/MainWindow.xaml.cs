using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using MemoryGame.Logic;
using MemoryGame.Models;

namespace MemoryGame
{
    public partial class MainWindow : Window
    {
        private GameManager _gameManager = new GameManager();

        private System.Windows.Threading.DispatcherTimer _timer;
        private int _timeLeft = 120;

        public MainWindow()
        {
            InitializeComponent();

            _timer = new System.Windows.Threading.DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;

            StartNewGame();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _timeLeft--;
            TimerText.Text = $"Tempo: {_timeLeft}s";

            if (_timeLeft <= 0)
            {
                _timer.Stop();
                StatusText.Text = "Tempo scaduto!";

                foreach (var child in CardsGrid.Children)
                    if (child is Button btn)
                        btn.IsEnabled = false;
            }
        }

        private void StartNewGame()
        {
            _gameManager.InitializeGame();
            StatusText.Text = "Trova tutte le coppie!";

            _timeLeft = 120;
            TimerText.Text = $"Tempo: {_timeLeft}s";
            _timer.Start();

            RenderCards();
        }

        private void RenderCards()
        {
            CardsGrid.Children.Clear();

            foreach (var card in _gameManager.Cards)
            {
                var btn = new Button
                {
                    Tag = card,
                    Background = System.Windows.Media.Brushes.Black,
                    BorderBrush = System.Windows.Media.Brushes.Gray,
                    Foreground = System.Windows.Media.Brushes.White,
                    FontSize = 24,
                    Margin = new Thickness(5),
                    Padding = new Thickness(5),
                    BorderThickness = new Thickness(2)
                };

                btn.Click += CardButton_Click;

                UpdateButtonContent(btn, card);

                CardsGrid.Children.Add(btn);
            }
        }

        private async void CardButton_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var card = btn.Tag as ICard;

            if (!_gameManager.CanFlipCard(card))
                return;

            _gameManager.FlipCard(card);
            UpdateButtonContent(btn, card);

            if (_gameManager.Cards.Count(c => c.IsFlipped && !c.IsMatched) == 2)
            {
                await Task.Delay(800);

                var flipped = _gameManager.Cards
                    .Where(c => c.IsFlipped && !c.IsMatched)
                    .ToList();

                if (flipped.Count == 2)
                    foreach (var c in flipped)
                        c.Flip();

                _gameManager.ResetSelection();
                RefreshAllButtons();
            }

            if (_gameManager.IsGameFinished())
            {
                _timer.Stop();
                StatusText.Text = "Hai vinto!";
            }
        }

        private void RefreshAllButtons()
        {
            foreach (var child in CardsGrid.Children)
                if (child is Button btn && btn.Tag is ICard card)
                    UpdateButtonContent(btn, card);
        }

        private void UpdateButtonContent(Button btn, ICard card)
        {
            if (!card.IsFlipped && !card.IsMatched)
            {
                btn.Content = "❓";
            }
            else
            {
                
                string basePath = AppDomain.CurrentDomain.BaseDirectory;
                string relativePath = card.GetDisplayContent();
                string fullPath = System.IO.Path.Combine(basePath, relativePath);
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(fullPath, UriKind.Absolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();

                var img = new Image
                {
                    Source = bitmap,
                    Stretch = System.Windows.Media.Stretch.UniformToFill
                };

                btn.Content = img;
            }
        }



        private void NewGame_Click(object sender, RoutedEventArgs e)
        {
            StartNewGame();
        }
    }
}
