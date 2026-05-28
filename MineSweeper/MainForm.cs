using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MineSweeper
{
    public class MainForm : Form
    {
        private const int CellSize = 56;
        private const int HeaderHeight = 70;
        private const int Padding = 12;
        private const int BoardLeft = Padding;
        private const int BoardTop = HeaderHeight;

        private readonly GameBoard _board;
        private readonly Timer _timer;
        private Button _resetButton;
        private Panel _boardPanel;

        // Number colors per digit
        private static readonly Color[] NumberColors =
        {
            Color.Transparent,   // 0 - not used
            Color.Blue,          // 1
            Color.Green,         // 2
            Color.Red,           // 3
            Color.DarkBlue,      // 4
            Color.DarkRed,       // 5
            Color.Teal,          // 6
            Color.Black,         // 7
            Color.Gray           // 8
        };

        public MainForm()
        {
            _board = new GameBoard();
            _timer = new Timer { Interval = 500 };
            _timer.Tick += (s, e) => UpdateHeader();
            _timer.Start();

            InitializeForm();
        }

        private void InitializeForm()
        {
            int boardWidth  = GameBoard.Cols * CellSize;
            int boardHeight = GameBoard.Rows * CellSize;
            int formWidth   = boardWidth  + Padding * 2;
            int formHeight  = boardHeight + HeaderHeight + Padding;

            Text = "MineSweeper";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            ClientSize = new Size(formWidth, formHeight);
            BackColor = Color.FromArgb(240, 240, 240);
            Font = new Font("Segoe UI", 9f);

            // Header panel
            var header = new Panel
            {
                Bounds = new Rectangle(0, 0, formWidth, HeaderHeight),
                BackColor = Color.FromArgb(50, 50, 60)
            };
            Controls.Add(header);
            header.Paint += DrawHeader;

            // Reset button
            _resetButton = new Button
            {
                Text = "Reset",
                Bounds = new Rectangle(formWidth - 80, 18, 68, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(80, 130, 200),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _resetButton.FlatAppearance.BorderSize = 0;
            _resetButton.Click += (s, e) => ResetGame();
            header.Controls.Add(_resetButton);

            // Board panel
            _boardPanel = new Panel
            {
                Bounds = new Rectangle(BoardLeft, BoardTop, boardWidth, boardHeight),
                BackColor = Color.FromArgb(200, 200, 210)
            };
            _boardPanel.Paint += DrawBoard;
            _boardPanel.MouseClick += BoardMouseClick;
            Controls.Add(_boardPanel);
        }

        private void DrawHeader(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Game state text
            string stateText;
            Color stateColor;
            switch (_board.State)
            {
                case GameState.GameOver:
                    stateText = "Game Over";
                    stateColor = Color.FromArgb(255, 80, 80);
                    break;
                case GameState.Clear:
                    stateText = "CLEAR!";
                    stateColor = Color.FromArgb(80, 220, 120);
                    break;
                default:
                    stateText = "Playing";
                    stateColor = Color.FromArgb(200, 220, 255);
                    break;
            }

            var stateFont = new Font("Segoe UI", 16f, FontStyle.Bold);
            g.DrawString(stateText, stateFont, new SolidBrush(stateColor), new PointF(12, 12));
            stateFont.Dispose();

            // Mine count
            string mineText = $"Mines: {_board.RemainingMines}";
            var infoFont = new Font("Segoe UI", 10f);
            g.DrawString(mineText, infoFont, Brushes.LightGray, new PointF(12, 42));

            // Timer
            var elapsed = _board.Elapsed;
            string timeText = $"Time: {(int)elapsed.TotalSeconds}s";
            var timeSize = g.MeasureString(timeText, infoFont);
            g.DrawString(timeText, infoFont, Brushes.LightGray,
                new PointF(_resetButton.Left - timeSize.Width - 8, 42));
            infoFont.Dispose();
        }

        private void UpdateHeader()
        {
            if (Controls.Count > 0)
                Controls[0].Invalidate(); // redraw header panel
        }

        private void DrawBoard(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var coordFont  = new Font("Segoe UI", 6.5f);
            var numFont    = new Font("Segoe UI", 14f, FontStyle.Bold);
            var symbolFont = new Font("Segoe UI", 16f);

            for (int r = 0; r < GameBoard.Rows; r++)
            {
                for (int c = 0; c < GameBoard.Cols; c++)
                {
                    int x = c * CellSize;
                    int y = r * CellSize;
                    var rect = new Rectangle(x + 1, y + 1, CellSize - 2, CellSize - 2);
                    var cell = _board.GetCell(r, c);

                    DrawCell(g, rect, cell, r, c, coordFont, numFont, symbolFont);
                }
            }

            coordFont.Dispose();
            numFont.Dispose();
            symbolFont.Dispose();
        }

        private void DrawCell(Graphics g, Rectangle rect, Cell cell,
            int row, int col, Font coordFont, Font numFont, Font symbolFont)
        {
            string colLetter = ((char)('A' + col)).ToString();
            string coordLabel = $"{colLetter}{row + 1}";

            switch (cell.State)
            {
                case CellState.Hidden:
                    DrawHiddenCell(g, rect, coordLabel, coordFont);
                    break;

                case CellState.Flagged:
                    DrawFlaggedCell(g, rect, coordLabel, coordFont, symbolFont);
                    break;

                case CellState.Revealed:
                    if (cell.IsMine)
                        DrawMineCell(g, rect, symbolFont);
                    else
                        DrawRevealedCell(g, rect, cell.AdjacentMines, coordLabel, coordFont, numFont);
                    break;
            }
        }

        private void DrawHiddenCell(Graphics g, Rectangle rect, string coord, Font coordFont)
        {
            // Background with 3D bevel look
            var baseColor = Color.FromArgb(210, 210, 220);
            using (var br = new SolidBrush(baseColor))
                g.FillRectangle(br, rect);

            // Highlight top-left
            g.DrawLine(new Pen(Color.FromArgb(240, 240, 250), 2),
                rect.Left, rect.Bottom, rect.Left, rect.Top);
            g.DrawLine(new Pen(Color.FromArgb(240, 240, 250), 2),
                rect.Left, rect.Top, rect.Right, rect.Top);

            // Shadow bottom-right
            g.DrawLine(new Pen(Color.FromArgb(140, 140, 155), 1),
                rect.Right, rect.Top, rect.Right, rect.Bottom);
            g.DrawLine(new Pen(Color.FromArgb(140, 140, 155), 1),
                rect.Left, rect.Bottom, rect.Right, rect.Bottom);

            DrawCoordLabel(g, rect, coord, coordFont, Color.FromArgb(170, 170, 185));
        }

        private void DrawFlaggedCell(Graphics g, Rectangle rect, string coord,
            Font coordFont, Font symbolFont)
        {
            var baseColor = Color.FromArgb(210, 210, 220);
            using (var br = new SolidBrush(baseColor))
                g.FillRectangle(br, rect);

            g.DrawLine(new Pen(Color.FromArgb(240, 240, 250), 2),
                rect.Left, rect.Bottom, rect.Left, rect.Top);
            g.DrawLine(new Pen(Color.FromArgb(240, 240, 250), 2),
                rect.Left, rect.Top, rect.Right, rect.Top);
            g.DrawLine(new Pen(Color.FromArgb(140, 140, 155), 1),
                rect.Right, rect.Top, rect.Right, rect.Bottom);
            g.DrawLine(new Pen(Color.FromArgb(140, 140, 155), 1),
                rect.Left, rect.Bottom, rect.Right, rect.Bottom);

            // Flag symbol
            var flagStr = "🚩";
            var sz = g.MeasureString(flagStr, symbolFont);
            g.DrawString(flagStr, symbolFont, Brushes.OrangeRed,
                rect.Left + (rect.Width - sz.Width) / 2f,
                rect.Top  + (rect.Height - sz.Height) / 2f - 2);

            DrawCoordLabel(g, rect, coord, coordFont, Color.FromArgb(170, 170, 185));
        }

        private void DrawRevealedCell(Graphics g, Rectangle rect, int adjMines,
            string coord, Font coordFont, Font numFont)
        {
            using (var br = new SolidBrush(Color.FromArgb(230, 230, 238)))
                g.FillRectangle(br, rect);

            g.DrawRectangle(new Pen(Color.FromArgb(190, 190, 200)), rect);

            if (adjMines > 0)
            {
                var color = NumberColors[adjMines < NumberColors.Length ? adjMines : NumberColors.Length - 1];
                var numStr = adjMines.ToString();
                var sz = g.MeasureString(numStr, numFont);
                g.DrawString(numStr, numFont, new SolidBrush(color),
                    rect.Left + (rect.Width - sz.Width) / 2f,
                    rect.Top  + (rect.Height - sz.Height) / 2f - 2);
            }

            DrawCoordLabel(g, rect, coord, coordFont, Color.FromArgb(180, 180, 195));
        }

        private void DrawMineCell(Graphics g, Rectangle rect, Font symbolFont)
        {
            // Red background for triggered mine
            using (var br = new SolidBrush(Color.FromArgb(255, 100, 100)))
                g.FillRectangle(br, rect);

            g.DrawRectangle(new Pen(Color.FromArgb(200, 60, 60)), rect);

            var mineStr = "💣";
            var sz = g.MeasureString(mineStr, symbolFont);
            g.DrawString(mineStr, symbolFont, Brushes.Black,
                rect.Left + (rect.Width - sz.Width) / 2f,
                rect.Top  + (rect.Height - sz.Height) / 2f - 2);
        }

        private void DrawCoordLabel(Graphics g, Rectangle rect, string text,
            Font font, Color color)
        {
            g.DrawString(text, font, new SolidBrush(color),
                rect.Left + 2, rect.Top + 2);
        }

        private void BoardMouseClick(object sender, MouseEventArgs e)
        {
            if (_board.State != GameState.Playing) return;

            int col = e.X / CellSize;
            int row = e.Y / CellSize;

            if (row < 0 || row >= GameBoard.Rows || col < 0 || col >= GameBoard.Cols) return;

            if (e.Button == MouseButtons.Left)
                _board.LeftClick(row, col);
            else if (e.Button == MouseButtons.Right)
                _board.RightClick(row, col);

            _boardPanel.Invalidate();
            Controls[0].Invalidate(); // header
        }

        private void ResetGame()
        {
            _board.Reset();
            _boardPanel.Invalidate();
            Controls[0].Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _timer?.Dispose();
            base.Dispose(disposing);
        }
    }
}
