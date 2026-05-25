using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using CheckersGame.ViewModels;

namespace CheckersGame.Views
{
    public partial class GameWindow : Window
    {
        public GameWindow() { InitializeComponent(); DataContextChanged += OnDcChanged; }

        private void OnDcChanged(object s, DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue is GameViewModel vm)
                vm.MoveHistory.CollectionChanged += ScrollToBottom;
        }

        private void ScrollToBottom(object s, NotifyCollectionChangedEventArgs e)
        {
            if (HistoryList.Items.Count > 0)
                HistoryList.ScrollIntoView(HistoryList.Items[HistoryList.Items.Count - 1]);
        }
    }
}
