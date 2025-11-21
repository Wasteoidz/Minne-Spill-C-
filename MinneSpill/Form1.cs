using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MinneSpill
{
    public partial class Form1 : Form
    {
        private GameManager gameManager = new GameManager();
        private List<PictureBox> cardControls = new List<PictureBox>();
        private bool isAnimating = false;
        private Label movesLabel;
        private Label pairsLabel;
        private MenuStrip gameMenu;
        private Panel currentScreen;
        private Panel startScreenPanel;
        private Panel gameScreenPanel;
        private Panel victoryScreenPanel;
        private string currentDeck = "bluey";

        public Form1()
        {
            InitializeComponent();
            this.Size = new Size(900, 700);
            CreateStartScreen();
            CreateGameScreen();
            CreateVictoryScreen();
            ShowScreen(startScreenPanel);
        }

        private void StartGame(string deckName)
        {
            currentDeck = deckName;
            gameScreenPanel.Controls.Clear();
            cardControls.Clear();

            gameManager.GenerateBoard(deckName);
            gameManager.RandomizeCards();

            CreateGameMenu();
            CreateCardControls();
            ShowScreen(gameScreenPanel);
            CreateStatsDisplay();
        }

        private void CreateCardControls()
        {
            var cards = gameManager.GetCards();
            int cardWidth = 80;
            int cardHeight = 80;
            int margin = 5;
            int cardsPerRow = 8;

            for (int i = 0; i < cards.Count; i++)
            {
                PictureBox pictureBox = new PictureBox();
                pictureBox.Width = cardWidth;
                pictureBox.Height = cardHeight;

                int row = i / cardsPerRow;
                int col = i % cardsPerRow;
                pictureBox.Left = col * (cardWidth + margin) + margin;
                pictureBox.Top = row * (cardHeight + margin) + margin + 30;

                pictureBox.Image = cards[i].BackImage;
                pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                pictureBox.Click += CardPictureBox_Click;
                pictureBox.Tag = cards[i];

                gameScreenPanel.Controls.Add(pictureBox);
                cardControls.Add(pictureBox);
            }
        }

        private void CreateStatsDisplay()
        {
            int statsWidth = 120;

            movesLabel = new Label();
            movesLabel.Text = "Moves: 0";
            movesLabel.Font = new Font("Arial", 12, FontStyle.Bold);
            movesLabel.ForeColor = Color.DarkBlue;
            movesLabel.AutoSize = true;
            movesLabel.Location = new Point(gameScreenPanel.Width - statsWidth, 40);
            gameScreenPanel.Controls.Add(movesLabel);

            pairsLabel = new Label();
            pairsLabel.Text = "Pairs: 0/20";
            pairsLabel.Font = new Font("Arial", 12, FontStyle.Bold);
            pairsLabel.ForeColor = Color.DarkBlue;
            pairsLabel.AutoSize = true;
            pairsLabel.Location = new Point(gameScreenPanel.Width - statsWidth, 65);
            gameScreenPanel.Controls.Add(pairsLabel);

            movesLabel.BringToFront();
            pairsLabel.BringToFront();
        }

        private void UpdateStats()
        {
            if (movesLabel != null && pairsLabel != null)
            {
                movesLabel.Text = $"Moves: {gameManager.GetMoves()}";
                pairsLabel.Text = $"Pairs: {gameManager.GetMatchedPairs()}/20";
            }
        }

        private void CheckForVictory()
        {
            if (gameManager.IsGameComplete())
            {
                UpdateVictoryScreen();
                ShowScreen(victoryScreenPanel);
            }
        }

        private async Task AnimateCardFlip(PictureBox pictureBox, Card card)
        {
            int animationSteps = 10;
            int originalHeight = pictureBox.Height;
            int originalTop = pictureBox.Top;
            int originalWidth = pictureBox.Width;
            int originalLeft = pictureBox.Left;

            for (int i = animationSteps; i > 0; i--)
            {
                pictureBox.Height = originalHeight * i / animationSteps;
                pictureBox.Top = originalTop + (originalHeight - pictureBox.Height) / 2;
                await Task.Delay(10);
            }

            if (pictureBox.Image == card.BackImage)
            {
                pictureBox.Image = card.FrontImage;
            }
            else
            {
                pictureBox.Image = card.BackImage;
            }

            for (int i = 0; i <= animationSteps; i++)
            {
                pictureBox.Height = originalHeight * i / animationSteps;
                pictureBox.Top = originalTop + (originalHeight - pictureBox.Height) / 2;
                await Task.Delay(10);
            }

            pictureBox.Height = originalHeight;
            pictureBox.Top = originalTop;
            pictureBox.Width = originalWidth;
            pictureBox.Left = originalLeft;
        }

        private async void CardPictureBox_Click(object sender, EventArgs e)
        {
            if (isAnimating) return;

            PictureBox clickedPictureBox = (PictureBox)sender;
            Card clickedCard = (Card)clickedPictureBox.Tag;

            if (clickedCard.IsFlipped) return;

            isAnimating = true;
            await AnimateCardFlip(clickedPictureBox, clickedCard);
            var result = await gameManager.CardClicked(clickedCard);

            if (!result.isMatch && result.card1 != null && result.card2 != null)
            {
                await Task.Delay(1000);
                PictureBox pictureBox1 = cardControls.Find(pb => pb.Tag == result.card1);
                PictureBox pictureBox2 = cardControls.Find(pb => pb.Tag == result.card2);
                if (pictureBox1 != null && pictureBox2 != null)
                {
                    var flipTask1 = AnimateCardFlip(pictureBox1, result.card1);
                    var flipTask2 = AnimateCardFlip(pictureBox2, result.card2);
                    await Task.WhenAll(flipTask1, flipTask2);
                }
                result.card1.IsFlipped = false;
                result.card2.IsFlipped = false;
            }

            UpdateStats();
            CheckForVictory();
            isAnimating = false;
        }

        private void CreateGameMenu()
        {
            gameMenu = new MenuStrip();
            ToolStripMenuItem restartItem = new ToolStripMenuItem("Restart");
            restartItem.Click += (s, e) => RestartGame();
            gameMenu.Items.Add(restartItem);

            ToolStripMenuItem mainMenuItem = new ToolStripMenuItem("Main Menu");
            mainMenuItem.Click += (s, e) => ShowScreen(startScreenPanel);
            gameMenu.Items.Add(mainMenuItem);

            gameScreenPanel.Controls.Add(gameMenu);
            gameMenu.BringToFront();
        }

        private void RestartGame()
        {
            StartGame(currentDeck);
        }

        private void ShowScreen(Panel screen)
        {
            if (currentScreen != null)
                currentScreen.Visible = false;

            screen.Visible = true;
            currentScreen = screen;
            screen.BringToFront();
        }

        private void CreateStartScreen()
        {
            startScreenPanel = new Panel();
            startScreenPanel.Dock = DockStyle.Fill;
            startScreenPanel.BackColor = Color.LightCyan;

            Label titleLabel = new Label();
            titleLabel.Text = "🎮 Memory Game 🎮";
            titleLabel.Font = new Font("Arial", 20, FontStyle.Bold);
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(80, 50);
            titleLabel.BackColor = Color.Transparent;

            Label deckLabel = new Label();
            deckLabel.Text = "Select a Deck:";
            deckLabel.Font = new Font("Arial", 14, FontStyle.Regular);
            deckLabel.AutoSize = true;
            deckLabel.Location = new Point(50, 120);
            deckLabel.BackColor = Color.Transparent;

            string[] decks = { "bluey", "biler", "minions", "gabby", "emojiMovie" };
            int buttonY = 160;

            foreach (string deck in decks)
            {
                Button deckButton = new Button();
                deckButton.Text = char.ToUpper(deck[0]) + deck.Substring(1);
                deckButton.Font = new Font("Arial", 12, FontStyle.Bold);
                deckButton.Size = new Size(200, 40);
                deckButton.Location = new Point(100, buttonY);
                deckButton.Tag = deck;
                deckButton.BackColor = Color.LightYellow;
                deckButton.Click += (s, e) => StartGame((string)((Button)s).Tag);

                startScreenPanel.Controls.Add(deckButton);
                buttonY += 50;
            }

            startScreenPanel.Controls.Add(titleLabel);
            startScreenPanel.Controls.Add(deckLabel);
            this.Controls.Add(startScreenPanel);
        }

        private void CreateGameScreen()
        {
            gameScreenPanel = new Panel();
            gameScreenPanel.Dock = DockStyle.Fill;
            gameScreenPanel.Visible = false;
            gameScreenPanel.BackColor = Color.LightCyan;
            this.Controls.Add(gameScreenPanel);
        }

        private void CreateVictoryScreen()
        {
            victoryScreenPanel = new Panel();
            victoryScreenPanel.Dock = DockStyle.Fill;
            victoryScreenPanel.Visible = false;
            victoryScreenPanel.BackColor = Color.LightGreen;

            Label victoryLabel = new Label();
            victoryLabel.Text = "🎉 Congratulations! You Won! 🎉";
            victoryLabel.Font = new Font("Arial", 16, FontStyle.Bold);
            victoryLabel.AutoSize = true;
            victoryLabel.Location = new Point(50, 50);
            victoryLabel.BackColor = Color.Transparent;

            Label statsLabel = new Label();
            statsLabel.Text = "Moves: 0\nPairs: 0/20";
            statsLabel.Font = new Font("Arial", 12, FontStyle.Regular);
            statsLabel.AutoSize = true;
            statsLabel.Location = new Point(50, 100);
            statsLabel.Tag = "victoryStats";
            statsLabel.BackColor = Color.Transparent;

            Button playAgainButton = new Button();
            playAgainButton.Text = "Play Again";
            playAgainButton.Font = new Font("Arial", 12, FontStyle.Bold);
            playAgainButton.Size = new Size(120, 40);
            playAgainButton.Location = new Point(100, 150);
            playAgainButton.Click += (s, e) => StartGame(currentDeck);

            Button mainMenuButton = new Button();
            mainMenuButton.Text = "Main Menu";
            mainMenuButton.Font = new Font("Arial", 12, FontStyle.Bold);
            mainMenuButton.Size = new Size(120, 40);
            mainMenuButton.Location = new Point(100, 200);
            mainMenuButton.Click += (s, e) => ShowScreen(startScreenPanel);

            victoryScreenPanel.Controls.Add(victoryLabel);
            victoryScreenPanel.Controls.Add(statsLabel);
            victoryScreenPanel.Controls.Add(playAgainButton);
            victoryScreenPanel.Controls.Add(mainMenuButton);
            this.Controls.Add(victoryScreenPanel);
        }

        private void UpdateVictoryScreen()
        {
            foreach (Control control in victoryScreenPanel.Controls)
            {
                if (control.Tag?.ToString() == "victoryStats")
                {
                    control.Text = $"Moves: {gameManager.GetMoves()}\nPairs: {gameManager.GetMatchedPairs()}/20";
                    break;
                }
            }
        }
    }
}