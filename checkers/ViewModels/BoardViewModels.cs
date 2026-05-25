using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using CheckersGame.Models;
using CheckersGame.Models.Enums;
using CheckersGame.ViewModels.Base;

namespace CheckersGame.ViewModels
{
    public class CellViewModel : ViewModelBase
    {
        public Address Address { get; }
        public bool    IsDark  { get; }

        private Piece _piece;
        public Piece Piece
        {
            get => _piece;
            set { if (SetField(ref _piece, value)) { OnPropertyChanged(nameof(HasPiece)); OnPropertyChanged(nameof(IsWhitePiece)); OnPropertyChanged(nameof(IsKing)); } }
        }

        public bool HasPiece    => Piece != null;
        public bool IsWhitePiece => Piece?.Color == PlayerColor.White;
        public bool IsKing      => Piece?.IsKing == true;

        private bool _isSelected;
        public bool IsSelected { get => _isSelected; set => SetField(ref _isSelected, value); }

        private bool _isAvailableMove;
        public bool IsAvailableMove { get => _isAvailableMove; set => SetField(ref _isAvailableMove, value); }

        private bool _isCaptureMove;
        public bool IsCaptureMove { get => _isCaptureMove; set => SetField(ref _isCaptureMove, value); }

        public ICommand ClickCommand { get; }

        public CellViewModel(Cell cell, Action<Address> onClick)
        {
            Address      = cell.Address;
            IsDark       = cell.IsDark;
            Piece        = cell.Piece;
            ClickCommand = new RelayCommand(() => onClick(Address));
        }

        public void SyncPiece(Cell cell) => Piece = cell.Piece;

        public void ClearHighlight()
        {
            IsSelected = false; IsAvailableMove = false; IsCaptureMove = false;
        }
    }

    public class BoardViewModel : ViewModelBase
    {
        public ObservableCollection<CellViewModel> Cells { get; } = new ObservableCollection<CellViewModel>();

        /// <summary>
        /// Порядок: y от 7 до 0 (ряд 8 сверху), x от 0 до 7 (колонка A слева).
        /// Белые — внизу.
        /// </summary>
        public void Initialize(Board board, Action<Address> onClick)
        {
            Cells.Clear();
            for (int y = 7; y >= 0; y--)
                for (int x = 0; x < 8; x++)
                    Cells.Add(new CellViewModel(board.GetCell(x, y), onClick));
        }

        public void SyncWithBoard(Board board)
        {
            foreach (var vm in Cells) vm.SyncPiece(board.GetCell(vm.Address));
        }

        public void ClearHighlights() { foreach (var vm in Cells) vm.ClearHighlight(); }

        public void SelectCell(Address a)
        {
            ClearHighlights();
            var vm = Get(a); if (vm != null) vm.IsSelected = true;
        }

        public void HighlightMoves(IEnumerable<Address> addrs)
        {
            foreach (var a in addrs) { var vm = Get(a); if (vm != null) vm.IsAvailableMove = true; }
        }

        public void HighlightCaptures(IEnumerable<Address> addrs)
        {
            foreach (var a in addrs) { var vm = Get(a); if (vm != null) vm.IsCaptureMove = true; }
        }

        public bool IsHighlightedDest(Address a)
        {
            var vm = Get(a);
            return vm != null && (vm.IsAvailableMove || vm.IsCaptureMove);
        }

        private CellViewModel Get(Address a) => Cells.FirstOrDefault(c => c.Address == a);
    }
}
