using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Game.SudokuSolver.GUI.Models;

namespace Game.SudokuSolver.GUI.Controls
{
    /// <summary>
    /// SudokuBoardCellControl.xaml の相互作用ロジック
    /// </summary>
    internal sealed partial class SudokuBoardCellControl
        : UserControl
    {
        public SudokuBoardCellControl()
        {
            InitializeComponent();

            InitializeUserControl(this, DataContext);
        }

        private static void InitializeUserControl(SudokuBoardCellControl c, object oldDataContext)
        {
            c.DataContextChanged -= OnDataContextChanged;
            c.DataContextChanged += OnDataContextChanged;
            if (oldDataContext is SudokuBoardCellModel oldModel)
                oldModel.PropertyChanged -= OnModelPropertyChanged;
            if (c.DataContext is SudokuBoardCellModel model)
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

        private static void InitializeUserControlByModel(SudokuBoardCellControl c, SudokuBoardCellModel model)
        {
            switch (model.BackgroundEffect)
            {
                case SudokuBoardCellBackgroundEffect.Normal:
                    c.CellContainer.Background = Brushes.Transparent;
                    c.PanelOfBlinkingBetweenType1AndType2.Visibility = Visibility.Collapsed;
                    c.PanelOfBlinkingBetweenType2AndType3.Visibility = Visibility.Collapsed;
                    break;
                case SudokuBoardCellBackgroundEffect.PositivelyHighlightedType1:
                    c.CellContainer.Background = Brushes.Lime;
                    c.PanelOfBlinkingBetweenType1AndType2.Visibility = Visibility.Collapsed;
                    c.PanelOfBlinkingBetweenType2AndType3.Visibility = Visibility.Collapsed;
                    break;
                case SudokuBoardCellBackgroundEffect.PositivelyHighlightedType2:
                    c.CellContainer.Background = Brushes.GreenYellow;
                    c.PanelOfBlinkingBetweenType1AndType2.Visibility = Visibility.Collapsed;
                    c.PanelOfBlinkingBetweenType2AndType3.Visibility = Visibility.Collapsed;
                    break;
                case SudokuBoardCellBackgroundEffect.PositivelyHighlightedType3:
                    c.CellContainer.Background = Brushes.Cyan;
                    c.PanelOfBlinkingBetweenType1AndType2.Visibility = Visibility.Collapsed;
                    c.PanelOfBlinkingBetweenType2AndType3.Visibility = Visibility.Collapsed;
                    break;
                case SudokuBoardCellBackgroundEffect.PositivelyHighlightedType4:
                    c.CellContainer.Background = Brushes.LightSkyBlue;
                    c.PanelOfBlinkingBetweenType1AndType2.Visibility = Visibility.Collapsed;
                    c.PanelOfBlinkingBetweenType2AndType3.Visibility = Visibility.Collapsed;
                    break;
                case SudokuBoardCellBackgroundEffect.PositivelyHighlightedType5:
                    c.CellContainer.Background = Brushes.Brown;
                    c.PanelOfBlinkingBetweenType1AndType2.Visibility = Visibility.Collapsed;
                    c.PanelOfBlinkingBetweenType2AndType3.Visibility = Visibility.Collapsed;
                    break;
                case SudokuBoardCellBackgroundEffect.PositivelyHighlightedType6:
                    c.CellContainer.Background = Brushes.Orange;
                    c.PanelOfBlinkingBetweenType1AndType2.Visibility = Visibility.Collapsed;
                    c.PanelOfBlinkingBetweenType2AndType3.Visibility = Visibility.Collapsed;
                    break;
                case SudokuBoardCellBackgroundEffect.PositivelyHighlightedType7:
                    c.CellContainer.Background = Brushes.MediumPurple;
                    c.PanelOfBlinkingBetweenType1AndType2.Visibility = Visibility.Collapsed;
                    c.PanelOfBlinkingBetweenType2AndType3.Visibility = Visibility.Collapsed;
                    break;
                case SudokuBoardCellBackgroundEffect.PositivelyHighlightedType8:
                    c.CellContainer.Background = Brushes.Yellow;
                    c.PanelOfBlinkingBetweenType1AndType2.Visibility = Visibility.Collapsed;
                    c.PanelOfBlinkingBetweenType2AndType3.Visibility = Visibility.Collapsed;
                    break;
                case SudokuBoardCellBackgroundEffect.PositivelyHighlightedBlinkingType1AndType2:
                    c.CellContainer.Background = Brushes.Transparent;
                    c.PanelOfBlinkingBetweenType1AndType2.Visibility = Visibility.Visible;
                    c.PanelOfBlinkingBetweenType2AndType3.Visibility = Visibility.Collapsed;
                    break;
                case SudokuBoardCellBackgroundEffect.PositivelyHighlightedBlinkingType2AndType3:
                    c.CellContainer.Background = Brushes.Transparent;
                    c.PanelOfBlinkingBetweenType1AndType2.Visibility = Visibility.Collapsed;
                    c.PanelOfBlinkingBetweenType2AndType3.Visibility = Visibility.Visible;
                    break;
                case SudokuBoardCellBackgroundEffect.NegativelyHighlighted:
                    c.CellContainer.Background = Brushes.MistyRose;
                    c.PanelOfBlinkingBetweenType1AndType2.Visibility = Visibility.Collapsed;
                    c.PanelOfBlinkingBetweenType2AndType3.Visibility = Visibility.Collapsed;
                    break;
                default:
                    throw new ApplicationException();
            }

            switch (model.ForegroundEffect)
            {
                case SudokuBoardCellForegroundEffect.NotDetermined:
                    c.CellNotesContainer.Visibility = Visibility.Visible;
                    c.CellDeterminedDigitContainer.Visibility = Visibility.Hidden;
                    break;
                case SudokuBoardCellForegroundEffect.Normal:
                    c.CellNotesContainer.Visibility = Visibility.Hidden;
                    c.CellDeterminedDigitContainer.Visibility = Visibility.Visible;
                    c.NormalCellDeterminedDigitTextBlock.Visibility = Visibility.Visible;
                    c.UpdatedCellDeterminedDigitTextBlock.Visibility = Visibility.Hidden;
                    c.EffectedCellDeterminedDigitTextBlock.Visibility = Visibility.Hidden;
                    c.CellDeterminedDigitBackgroundRectangle.Fill = Brushes.Transparent;
                    break;
                case SudokuBoardCellForegroundEffect.Updated:
                    c.CellNotesContainer.Visibility = Visibility.Hidden;
                    c.CellDeterminedDigitContainer.Visibility = Visibility.Visible;
                    c.NormalCellDeterminedDigitTextBlock.Visibility = Visibility.Hidden;
                    c.UpdatedCellDeterminedDigitTextBlock.Visibility = Visibility.Visible;
                    c.EffectedCellDeterminedDigitTextBlock.Visibility = Visibility.Hidden;
                    c.CellDeterminedDigitBackgroundRectangle.Fill = Brushes.Transparent;
                    break;
                case SudokuBoardCellForegroundEffect.PositivelyHighlighted:
                    c.CellNotesContainer.Visibility = Visibility.Hidden;
                    c.CellDeterminedDigitContainer.Visibility = Visibility.Visible;
                    c.NormalCellDeterminedDigitTextBlock.Visibility = Visibility.Hidden;
                    c.UpdatedCellDeterminedDigitTextBlock.Visibility = Visibility.Hidden;
                    c.EffectedCellDeterminedDigitTextBlock.Visibility = Visibility.Visible;
                    c.CellDeterminedDigitBackgroundRectangle.Fill = Brushes.Green;
                    break;
                case SudokuBoardCellForegroundEffect.NegativelyHighlighted:
                    c.CellNotesContainer.Visibility = Visibility.Hidden;
                    c.CellDeterminedDigitContainer.Visibility = Visibility.Visible;
                    c.NormalCellDeterminedDigitTextBlock.Visibility = Visibility.Hidden;
                    c.UpdatedCellDeterminedDigitTextBlock.Visibility = Visibility.Hidden;
                    c.EffectedCellDeterminedDigitTextBlock.Visibility = Visibility.Visible;
                    c.CellDeterminedDigitBackgroundRectangle.Fill = Brushes.Red;
                    break;
                default:
                    throw new ApplicationException();
            }
        }

        private static void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (sender is SudokuBoardCellControl c)
                InitializeUserControl(c, e.OldValue);
        }

        private static void OnModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (sender is SudokuBoardCellControl c && c.DataContext is SudokuBoardCellModel model)
            {
                switch (e.PropertyName)
                {
                    case nameof(model.ForegroundEffect):
                        InitializeUserControl(c, model);
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
