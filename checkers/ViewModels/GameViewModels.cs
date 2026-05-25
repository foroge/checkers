using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using CheckersGame.Models;
using CheckersGame.Models.Enums;
using CheckersGame.Services;
using CheckersGame.Services.GameLogic;
using CheckersGame.ViewModels.Base;

namespace CheckersGame.ViewModels
{
    // Главное меню
    public class MainMenuViewModel : ViewModelBase
    {
        private GameMode _mode = GameMode.Brazilian;
        private string   _whiteName = string.Empty;
        private string   _blackName = string.Empty;

        public GameMode SelectedMode  { get => _mode;      set => SetField(ref _mode,      value); }
        public string   WhitePlayerName { get => _whiteName; set => SetField(ref _whiteName, value); }
        public string   BlackPlayerName { get => _blackName; set => SetField(ref _blackName, value); }

        public event System.Action<GameState> StartGameRequested;
        public ICommand StartGameCommand { get; }
        public ICommand ExitCommand      { get; }

        public MainMenuViewModel()
        {
            StartGameCommand = new RelayCommand(Start);
            ExitCommand      = new RelayCommand(() => Application.Current.Shutdown());
        }

        private void Start()
        {
            var state = new GameState(
                SelectedMode,
                new PlayerInfo(WhitePlayerName, PlayerColor.White),
                new PlayerInfo(BlackPlayerName, PlayerColor.Black));
            StartGameRequested?.Invoke(state);
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // Игровой экран
    // ════════════════════════════════════════════════════════════════════════
    public class GameViewModel : ViewModelBase
    {
        private GameState   _state;
        private MoveService _svc;
        private Address     _selected;

        // ── Публичные свойства ───────────────────────────────────────────────
        public BoardViewModel Board { get; } = new BoardViewModel();
        public ObservableCollection<MoveRecord> MoveHistory { get; } = new ObservableCollection<MoveRecord>();

        private string _status;      public string StatusText      { get => _status;      set => SetField(ref _status,      value); }
        private string _whiteCnt;    public string WhitePieceCount { get => _whiteCnt;    set => SetField(ref _whiteCnt,    value); }
        private string _blackCnt;    public string BlackPieceCount { get => _blackCnt;    set => SetField(ref _blackCnt,    value); }

        public GameState GameState => _state;

        // ── Команды ──────────────────────────────────────────────────────────
        public ICommand SurrenderCommand  { get; }
        public ICommand OfferDrawCommand  { get; }
        public ICommand NewGameCommand    { get; }
        public ICommand BackToMenuCommand { get; }
        public event System.Action BackToMenuRequested;

        // ── Конструктор ──────────────────────────────────────────────────────
        public GameViewModel(GameState state)
        {
            SurrenderCommand  = new RelayCommand(OnSurrender,  () => !_state.IsFinished);
            OfferDrawCommand  = new RelayCommand(OnOfferDraw,  () => !_state.IsFinished);
            NewGameCommand    = new RelayCommand(OnNewGame);
            BackToMenuCommand = new RelayCommand(() => BackToMenuRequested?.Invoke());
            Init(state);
        }

        private void Init(GameState state)
        {
            _state    = state;
            _svc      = new MoveService(RuleSetFactory.Create(state.Mode));
            _selected = null;
            Board.Initialize(state.Board, OnCellClick);
            MoveHistory.Clear();
            Refresh();
        }

        // ── Клик по клетке ───────────────────────────────────────────────────
        private void OnCellClick(Address addr)
        {
            if (_state.IsFinished) return;

            var cell = _state.Board.GetCell(addr);

            // Клик на подсвеченную клетку → выполнить ход
            if (_selected != null && Board.IsHighlightedDest(addr))
            {
                DoMove(_selected, addr);
                return;
            }

            // Клик на свою шашку → выбрать (или переключить)
            if (!cell.IsEmpty && cell.Piece.Color == _state.CurrentPlayer)
            {
                var dests = _svc.GetDestinations(_state, addr).ToListSafe();
                if (dests.Count == 0) { Deselect(); return; }

                _selected = addr;
                Board.SelectCell(addr);

                bool mustCapture = CombatService.PlayerHasCaptures(_state.Board, _state.CurrentPlayer);
                if (mustCapture) Board.HighlightCaptures(dests);
                else             Board.HighlightMoves(dests);
                return;
            }

            Deselect();
        }

        private void Deselect() { _selected = null; Board.ClearHighlights(); }

        // ── Выполнение хода ──────────────────────────────────────────────────
        private void DoMove(Address from, Address to)
        {
            var move = _svc.ExecuteMove(_state, from, to);
            if (move == null) return;

            var record = new MoveRecord
            {
                PlayerColor  = _state.CurrentPlayer,
                From         = from, To = to,
                CaptureCount = move.CapturedPieces.Count,
                IsPromotion  = move.IsPromotion
            };
            _state.AddMoveRecord(record);
            MoveHistory.Add(record);

            Board.SyncWithBoard(_state.Board);
            Board.ClearHighlights();
            _selected = null;

            // Победа?
            if (_svc.CheckWin(_state, out var wr))
            {
                _state.Status    = GameStatus.Finished;
                _state.WinReason = wr;
                _state.Winner    = _state.CurrentPlayer;
                Refresh(); EndDialog(); return;
            }

            // Авто-ничья?
            if (_svc.CheckAutoDraw(_state, out var dr))
            {
                _state.Status    = GameStatus.Draw;
                _state.WinReason = dr;
                Refresh(); EndDialog(); return;
            }

            _state.SwitchPlayer();
            Refresh();
        }

        // ── Диалоги ──────────────────────────────────────────────────────────
        private void OnSurrender()
        {
            if (Confirm($"«{_state.CurrentPlayerInfo.Name}» сдаётся?")) {
                _state.Winner = _state.Opponent; _state.WinReason = WinReason.Surrender;
                _state.Status = GameStatus.Finished; Board.ClearHighlights();
                Refresh(); EndDialog();
            }
        }

        private void OnOfferDraw()
        {
            if (!Confirm($"«{_state.CurrentPlayerInfo.Name}» предлагает ничью?")) return;
            if (!Confirm($"«{_state.OpponentInfo.Name}», принять ничью?"))  return;
            _state.Status = GameStatus.Draw; _state.WinReason = WinReason.DrawAgreement;
            Board.ClearHighlights(); Refresh(); EndDialog();
        }

        private void EndDialog()
        {
            string msg = _state.Status == GameStatus.Draw
                ? DrawText(_state.WinReason)
                : $"🏆 Победа: «{(_state.Winner == PlayerColor.White ? _state.WhitePlayer.Name : _state.BlackPlayer.Name)}»!\n{WinText(_state.WinReason)}";
            if (Confirm(msg + "\n\nНачать новую партию?")) OnNewGame();
        }

        private void OnNewGame()
        {
            Init(new GameState(_state.Mode, _state.WhitePlayer, _state.BlackPlayer));
            OnPropertyChanged(nameof(GameState));
        }

        // ── UI ───────────────────────────────────────────────────────────────
        private void Refresh()
        {
            if (_state.IsFinished)
                StatusText = _state.Status == GameStatus.Draw ? "Ничья" :
                    $"Победа: {(_state.Winner == PlayerColor.White ? _state.WhitePlayer.Name : _state.BlackPlayer.Name)}";
            else
                StatusText = $"Ход: {_state.CurrentPlayerInfo.Name} ({(_state.CurrentPlayer == PlayerColor.White ? "⬜" : "⬛")})";

            WhitePieceCount = $"⬜ {_state.WhitePlayer.Name}: {_state.Board.CountPieces(PlayerColor.White)}";
            BlackPieceCount = $"⬛ {_state.BlackPlayer.Name}: {_state.Board.CountPieces(PlayerColor.Black)}";
        }

        private static bool Confirm(string msg) =>
            MessageBox.Show(msg, "Шашки", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;

        private static string WinText(WinReason r)
        {
            switch (r)
            {
                case WinReason.NoPieces:  return "(нет шашек у соперника)";
                case WinReason.NoMoves:   return "(нет ходов у соперника)";
                case WinReason.Surrender: return "(соперник сдался)";
                default: return string.Empty;
            }
        }

        private static string DrawText(WinReason r)
        {
            switch (r)
            {
                case WinReason.AutoDrawMoves:  return "Ничья: 15 ходов дамками без боя.";
                case WinReason.AutoDrawRepeat: return "Ничья: троекратное повторение позиции.";
                default:                        return "Ничья по соглашению.";
            }
        }
    }

    // Хелпер для IEnumerable → List без using System.Linq в namespace
    internal static class EnumerableHelper
    {
        public static System.Collections.Generic.List<T> ToListSafe<T>(this System.Collections.Generic.IEnumerable<T> src) =>
            new System.Collections.Generic.List<T>(src);
    }
}
