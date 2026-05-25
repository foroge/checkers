using System.Windows;
using CheckersGame.Models;
using CheckersGame.ViewModels;

namespace CheckersGame.Views
{
    public partial class MainMenuWindow : Window
    {
        public MainMenuWindow()
        {
            InitializeComponent();
            var vm = new MainMenuViewModel();
            vm.StartGameRequested += OpenGame;
            DataContext = vm;
        }

        private void OpenGame(GameState state)
        {
            var gameVm = new GameViewModel(state);
            var gameWin = new GameWindow { DataContext = gameVm };
            gameVm.BackToMenuRequested += () => { gameWin.Close(); new MainMenuWindow().Show(); };
            gameWin.Show();
            Close();
        }
    }
}
