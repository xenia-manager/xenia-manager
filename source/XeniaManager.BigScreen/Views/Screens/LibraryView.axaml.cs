using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using TweenAvalonia;
using XeniaManager.BigScreen.Constants;
using XeniaManager.BigScreen.Utilities;
using XeniaManager.BigScreen.ViewModels.Screens;
using XeniaManager.BigScreen.ViewModels.Items;

namespace XeniaManager.BigScreen.Views.Screens;

/// <summary>
/// Full-screen library carousel: all games as cards, iterated left/right.
/// </summary>
public partial class LibraryView : UserControl
{
    private Tween _scrollTween;

    private void AnimateScroll(ScrollViewer scrollViewer, double targetX, double targetY)
    {
        _scrollTween.Stop();
        Vector start = scrollViewer.Offset;
        Vector target = new Vector(targetX, targetY);
        if (Math.Abs(start.X - target.X) < 1 && Math.Abs(start.Y - target.Y) < 1)
        {
            scrollViewer.Offset = target;
            return;
        }

        _scrollTween = Tween.Custom(
            scrollViewer,
            0d,
            1d,
            (sv, t) =>
            {
                double eased = 1 - Math.Pow(1 - t, 3);
                sv.Offset = new Vector(
                    start.X + (target.X - start.X) * eased,
                    start.Y + (target.Y - start.Y) * eased);
            },
            TimingConstants.CardRowAnimationDuration);
    }

    /// <summary>
    /// Scrolls the carousel so the selected card stays visible (horizontal).
    /// </summary>
    private void ScrollCarouselToSelected(LibraryViewModel vm, int selectedIndex)
    {
        double viewport = SvCarousel.Viewport.Width;
        if (viewport <= 0)
        {
            return;
        }

        double cardWidth = LayoutConstants.LibraryCardDefaultWidth;
        double spacing = LayoutConstants.LibraryCardSpacing;
        if (GamesRow.ItemsPanelRoot is StackPanel panel)
        {
            if (panel.Children.Count > 0 && panel.Children[0].Bounds.Width > 0)
            {
                cardWidth = panel.Children[0].Bounds.Width;
            }

            spacing = panel.Spacing;
        }

        double offset = ScrollViewerHelper.CenterOnItem(
            selectedIndex, cardWidth, spacing, vm.Games.Count, viewport);
        AnimateScroll(SvCarousel, offset, 0);
    }

    /// <summary>
    /// Scrolls the list so the selected row stays visible (vertical).
    /// </summary>
    private void ScrollListToSelected(LibraryViewModel vm, int selectedIndex)
    {
        double viewport = SvList.Viewport.Height;
        if (viewport <= 0)
        {
            return;
        }

        double rowHeight = LayoutConstants.LibraryListRowHeight;
        double spacing = LayoutConstants.LibraryListRowSpacing;
        if (GamesList.ItemsPanelRoot is StackPanel panel)
        {
            if (panel.Children.Count > 0 && panel.Children[0].Bounds.Height > 0)
            {
                rowHeight = panel.Children[0].Bounds.Height;
            }

            spacing = panel.Spacing;
        }

        double offset = ScrollViewerHelper.CenterOnItem(
            selectedIndex, rowHeight, spacing, vm.Games.Count, viewport);
        AnimateScroll(SvList, 0, offset);
    }

    /// <summary>
    /// Scrolls the carousel or list so the selected card stays visible, scrolling
    /// once it passes the middle of the viewport (clamped at both ends).
    /// </summary>
    public void ScrollToSelected()
    {
        if (DataContext is not LibraryViewModel vm || vm.Games.Count == 0)
        {
            return;
        }

        int selectedIndex = SelectionHelper.IndexOfSelected(vm.Games);
        if (selectedIndex < 0)
        {
            return;
        }

        if (vm.IsListView)
        {
            ScrollListToSelected(vm, selectedIndex);
        }
        else
        {
            ScrollCarouselToSelected(vm, selectedIndex);
        }
    }

    private void OnViewModelPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(LibraryViewModel.IsListView))
        {
            Dispatcher.UIThread.Post(ScrollToSelected);
        }
    }

    /// <summary>
    /// Re-centers the selection when the view mode swaps while the library is
    /// open, so the newly shown layout starts on the selected game.
    /// </summary>
    private void OnDataContextChanged(object? sender, EventArgs e)
    {
        if (DataContext is LibraryViewModel vm)
        {
            vm.PropertyChanged += OnViewModelPropertyChanged;
        }
    }

    /// <summary>
    /// Updates the selection when a card gains focus (controller/keyboard/mouse).
    /// </summary>
    private void OnCardGotFocus(object? sender, FocusChangedEventArgs e)
    {
        if (e.Source is not Control { DataContext: GameCardViewModel card }
            || DataContext is not LibraryViewModel vm)
        {
            return;
        }

        SelectionHelper.SelectOnly(vm.Games, card);

        ScrollToSelected();
    }

    /// <summary>
    /// Updates the selection when a list row gains focus (controller/keyboard/mouse).
    /// </summary>
    private void OnListItemGotFocus(object? sender, FocusChangedEventArgs e)
    {
        if (e.Source is not Control { DataContext: GameCardViewModel card }
            || DataContext is not LibraryViewModel vm)
        {
            return;
        }

        SelectionHelper.SelectOnly(vm.Games, card);

        ScrollToSelected();
    }

    public LibraryView()
    {
        InitializeComponent();
        GamesRow.AddHandler(GotFocusEvent, OnCardGotFocus, RoutingStrategies.Bubble, true);
        GamesList.AddHandler(GotFocusEvent, OnListItemGotFocus, RoutingStrategies.Bubble, true);
        DataContextChanged += OnDataContextChanged;
    }
}