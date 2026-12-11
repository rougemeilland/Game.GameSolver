using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Game.SudokuSolver.GUI.Models;

namespace Game.SudokuSolver.GUI.Controls
{
    /// <summary>
    /// SudokuBoardControl.xaml の相互作用ロジック
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1001:破棄可能なフィールドを所有する型は、破棄可能でなければなりません", Justification = "<保留中>")]
    internal sealed partial class SudokuBoardControl
        : UserControl
    {
        private CancellationTokenSource? _popupCts;

        public SudokuBoardControl()
        {
            InitializeComponent();

            InitializeUserControl(this, DataContext);
        }

        private static void InitializeUserControl(SudokuBoardControl c, object oldDataContext)
        {
            c.DataContextChanged -= OnDataContextChanged;
            c.DataContextChanged += OnDataContextChanged;
            if (oldDataContext is SudokuBoardModel oldModel)
                oldModel.PropertyChanged -= OnModelPropertyChanged;
            if (c.DataContext is SudokuBoardModel model)
            {
                InitializeUserControlByModel(c, model);
                model.PropertyChanged += OnModelPropertyChanged;
            }
            else if (c.DataContext is null)
            {
            }
            else
            {
                throw new ApplicationException();
            }
        }

        private static void InitializeUserControlByModel(SudokuBoardControl c, SudokuBoardModel model)
            => c.Tag = model.StepCount;

        private async Task ShowClipboardInformationBalloonAsync(TimeSpan duration)
        {
            var token =
                Dispatcher.Invoke(() =>
                {
                    // すでに表示中のタイマーがあればキャンセルしてリセットする。
                    _popupCts?.Cancel();
                    _popupCts?.Dispose();
                    _popupCts = new CancellationTokenSource();
                    ClipBoardInformationPopup.IsOpen = true;
                    return _popupCts.Token;
                });
            try
            {
                // 指定された時間だけ待機する。
                await Task.Delay(duration, token);

                // キャンセルされていなければポップアップを閉じる。
                _ = Dispatcher.Invoke(() => ClipBoardInformationPopup.IsOpen = false);
            }
            catch (TaskCanceledException)
            {
            }
            catch (ObjectDisposedException)
            {
            }
        }

        private static void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (sender is SudokuBoardControl c)
                InitializeUserControl(c, e.OldValue);
        }

        private static void OnModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
#if false
            if (sender is SudokuBoardCellControl c && c.DataContext is SudokuBoardModel model)
            {
                switch (e.PropertyName)
                {
                    default:
                        break;
                }
            }
#endif
        }

        private void CopyButtonHandler(object sender, RoutedEventArgs e)
        {
            if (sender is Button c)
            {
                if (c.DataContext is SudokuBoardModel model)
                {
                    var text = model.BoardLayoutTextGetter();
                    _ = Task.Run(async () =>
                       {
                           try
                           {
                               Application.Current.Dispatcher.Invoke(() => Clipboard.SetText(text));
                           }
                           catch (COMException ex) when ((uint)ex.ErrorCode == 0x800401D0)
                           {
                           }

                           await ShowClipboardInformationBalloonAsync(TimeSpan.FromSeconds(3));
                       });
                }
            }
        }
    }
}
