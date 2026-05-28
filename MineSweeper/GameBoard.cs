using System;
using System.Collections.Generic;

namespace MineSweeper
{
    public enum CellState
    {
        Hidden,
        Revealed,
        Flagged
    }

    public enum GameState
    {
        Playing,
        GameOver,
        Clear
    }

    public class Cell
    {
        public bool IsMine { get; set; }
        public CellState State { get; set; }
        public int AdjacentMines { get; set; }

        public Cell()
        {
            State = CellState.Hidden;
        }
    }

    public class GameBoard
    {
        public const int Rows = 9;
        public const int Cols = 9;
        public const int TotalMines = 10;

        private readonly Cell[,] _cells;
        private GameState _gameState;
        private bool _firstClick;
        private int _flagCount;
        private DateTime _startTime;
        private DateTime _endTime;

        public GameState State => _gameState;
        public int FlagCount => _flagCount;
        public int RemainingMines => TotalMines - _flagCount;
        public TimeSpan Elapsed => _gameState == GameState.Playing
            ? DateTime.Now - _startTime
            : _endTime - _startTime;

        public GameBoard()
        {
            _cells = new Cell[Rows, Cols];
            Reset();
        }

        public void Reset()
        {
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols; c++)
                    _cells[r, c] = new Cell();

            _gameState = GameState.Playing;
            _firstClick = true;
            _flagCount = 0;
            _startTime = DateTime.Now;
            _endTime = DateTime.Now;
        }

        public Cell GetCell(int row, int col) => _cells[row, col];

        private void PlaceMines(int safeRow, int safeCol)
        {
            var rng = new Random();
            var excluded = new HashSet<(int, int)>();

            // Protect the first-click cell and its neighbors
            for (int dr = -1; dr <= 1; dr++)
                for (int dc = -1; dc <= 1; dc++)
                {
                    int nr = safeRow + dr, nc = safeCol + dc;
                    if (nr >= 0 && nr < Rows && nc >= 0 && nc < Cols)
                        excluded.Add((nr, nc));
                }

            int placed = 0;
            while (placed < TotalMines)
            {
                int r = rng.Next(Rows);
                int c = rng.Next(Cols);
                if (!_cells[r, c].IsMine && !excluded.Contains((r, c)))
                {
                    _cells[r, c].IsMine = true;
                    placed++;
                }
            }

            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols; c++)
                    _cells[r, c].AdjacentMines = CountAdjacentMines(r, c);
        }

        private int CountAdjacentMines(int row, int col)
        {
            int count = 0;
            for (int dr = -1; dr <= 1; dr++)
                for (int dc = -1; dc <= 1; dc++)
                {
                    if (dr == 0 && dc == 0) continue;
                    int nr = row + dr, nc = col + dc;
                    if (nr >= 0 && nr < Rows && nc >= 0 && nc < Cols && _cells[nr, nc].IsMine)
                        count++;
                }
            return count;
        }

        public void LeftClick(int row, int col)
        {
            if (_gameState != GameState.Playing) return;
            var cell = _cells[row, col];
            if (cell.State == CellState.Flagged || cell.State == CellState.Revealed) return;

            if (_firstClick)
            {
                _firstClick = false;
                _startTime = DateTime.Now;
                PlaceMines(row, col);
            }

            if (cell.IsMine)
            {
                cell.State = CellState.Revealed;
                _gameState = GameState.GameOver;
                _endTime = DateTime.Now;
                RevealAllMines();
                return;
            }

            RevealCell(row, col);
            CheckClear();
        }

        private void RevealCell(int row, int col)
        {
            var cell = _cells[row, col];
            if (cell.State != CellState.Hidden) return;

            cell.State = CellState.Revealed;

            if (cell.AdjacentMines == 0)
            {
                for (int dr = -1; dr <= 1; dr++)
                    for (int dc = -1; dc <= 1; dc++)
                    {
                        if (dr == 0 && dc == 0) continue;
                        int nr = row + dr, nc = col + dc;
                        if (nr >= 0 && nr < Rows && nc >= 0 && nc < Cols)
                            RevealCell(nr, nc);
                    }
            }
        }

        private void RevealAllMines()
        {
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols; c++)
                    if (_cells[r, c].IsMine && _cells[r, c].State == CellState.Hidden)
                        _cells[r, c].State = CellState.Revealed;
        }

        public void RightClick(int row, int col)
        {
            if (_gameState != GameState.Playing) return;
            var cell = _cells[row, col];
            if (cell.State == CellState.Revealed) return;

            if (cell.State == CellState.Hidden)
            {
                cell.State = CellState.Flagged;
                _flagCount++;
            }
            else if (cell.State == CellState.Flagged)
            {
                cell.State = CellState.Hidden;
                _flagCount--;
            }
        }

        private void CheckClear()
        {
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols; c++)
                    if (!_cells[r, c].IsMine && _cells[r, c].State != CellState.Revealed)
                        return;

            _gameState = GameState.Clear;
            _endTime = DateTime.Now;
        }
    }
}
