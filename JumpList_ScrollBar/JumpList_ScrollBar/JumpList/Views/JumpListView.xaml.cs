using JumpList_ScrollBar.JumpList.Models;
using JumpList_ScrollBar.JumpList.ViewModels;
using Maui.FreakyControls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using SkiaSharp;
using SkiaSharp.Views.Maui;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;


namespace JumpList_ScrollBar.JumpList;


public partial class JumpListView : ContentPage
{
    public static readonly IAlphabetProvider AlphabetProvider
       = new EnglishAlphabetProvider();

    private string CurrentAlphabet = string.Empty;

    private CursorViewModel _viewModel;
    private double _contentHeight;
    private double _scrollViewHeight;
    private bool _isPanning;
    private CancellationTokenSource _holdCancellationTokenSource;



    public JumpListView()
    {
        InitializeComponent();
        BindingContext = new JumpListViewModel();
        ContactList.Scrolled += ContactList_Scrolled;
    }

    private void SkiaJumpList_OnSelectedCharacterChanged(object sender, FreakyCharacterChangedEventArgs e)
    {
        if (e.SelectedCharacter == CurrentAlphabet)
        {
            return;
        }

        var viewModel = BindingContext as JumpListViewModel;
        var firstItem = viewModel?.data.FirstOrDefault(x => x.CustomerName.StartsWith(e.SelectedCharacter));
        if (firstItem is not null)
        {
            var index = viewModel.data.IndexOf(firstItem);
            ContactList.ScrollTo(index, position: ScrollToPosition.Start);
        }
        CurrentAlphabet = e.SelectedCharacter;
    }

    private async void JumpList_OnTouch(object sender, SKTouchEventArgs e)
    {
        switch (e.ActionType)
        {
            case SKTouchAction.Pressed:
                jumplistIdentifier.IsVisible = true;
                await Task.WhenAny<bool>
                (
                     jumplistIdentifier.FadeTo(1, length: 500, easing: Easing.BounceIn),
                     jumplistIdentifier.ScaleTo(1, length: 500, easing: Easing.BounceIn)
                );
                break;

            case SKTouchAction.Released:
            case SKTouchAction.Cancelled:
                await Task.WhenAny<bool>
                (
                    jumplistIdentifier.FadeTo(0.7, length: 500, easing: Easing.Linear),
                    jumplistIdentifier.ScaleTo(0.9, length: 500, easing: Easing.Linear)
                );
                jumplistIdentifier.IsVisible = false;
                break;

            default:
            case SKTouchAction.Moved:
            case SKTouchAction.Entered:
            case SKTouchAction.Exited:
            case SKTouchAction.WheelChanged:
                break;
        }
    }





    private void OnPanUpdated(object sender, PanUpdatedEventArgs e)
    {
        var thumb = sender as BoxView;
        var parent = (AbsoluteLayout)thumb.Parent;
        var viewModel = BindingContext as JumpListViewModel;
        var totalItemCount = ContactList.ItemsSource.Cast<object>().Count();
        var alphabets = JumpList.AlphabetProvider.GetAlphabet();
        var count = alphabets.Count();

        switch (e.StatusType)
        {
            case GestureStatus.Started:
                _isPanning = true;
                jumplistIdentifier.IsVisible = true;
                break;

            case GestureStatus.Running:
                ScrollThumb.WidthRequest = 10;
                ScrollThumb.CornerRadius = 50;

                // Calculate the new Y position for the thumb
                var currentBounds = AbsoluteLayout.GetLayoutBounds(thumb);
                var y = currentBounds.Y + e.TotalY;
                y = Math.Max(0, Math.Min(y, parent.Height - thumb.Height));
                AbsoluteLayout.SetLayoutBounds(thumb, new Rect(currentBounds.X, y, currentBounds.Width, currentBounds.Height));

                // Calculate the index of the character based on the thumb position
                var index = (int)((y / parent.Height) * count);
                index = Math.Max(0, Math.Min(index, count - 1));
                var character = alphabets.ElementAt(index);

                // Set the selected character in the jump list
                JumpList.SelectedCharacter = character.ToString();

                // Scroll to the first item starting with the selected character
                var firstItem = viewModel?.data.FirstOrDefault(x => x.CustomerName.StartsWith(character));
                if (firstItem != null)
                {
                    jumplistIdentifier.IsVisible = true;
                    var itemIndex = viewModel.data.IndexOf(firstItem);
                    ContactList.ScrollTo(itemIndex, position: ScrollToPosition.Start);
                }

                // Update the position of the identifier
                double relativeY = y / parent.Height;
                double identifierY = y + (thumb.Height / 2) - (jumplistIdentifier.Height / 2);
                double relativeIdentifierY = identifierY / parent.Height;
                AbsoluteLayout.SetLayoutBounds(jumplistIdentifier, new Rect(-0.9, relativeIdentifierY, 0, 0));
                break;

            case GestureStatus.Completed:
                _isPanning = false;
                jumplistIdentifier.IsVisible = false;
                ScrollThumb.WidthRequest = 6;
                break;
        }
    }

    private async void ContactList_Scrolled(object sender, ItemsViewScrolledEventArgs e)
    {
        if (_isPanning) return;
        ScrollThumb.IsVisible = true;
        var totalItemCount = ContactList.ItemsSource.Cast<object>().Count();
        var contentHeight = totalItemCount * 84; // Assuming each item is 85 units tall
        var collectionViewHeight = ContactList.Height;

        var parentHeight = (ContactList.Parent as AbsoluteLayout).Height;

        double scrollRatio = e.VerticalOffset / (contentHeight - collectionViewHeight);
        double thumbPosition = scrollRatio * (parentHeight - ScrollThumb.HeightRequest);
        thumbPosition = Math.Max(0, Math.Min(thumbPosition, parentHeight - ScrollThumb.HeightRequest));


        var currentBounds = AbsoluteLayout.GetLayoutBounds(ScrollThumb);
        AbsoluteLayout.SetLayoutBounds(ScrollThumb, new Rect(currentBounds.X, thumbPosition, currentBounds.Width, currentBounds.Height));


        // await HideScrollThumbWithDelay();
    }

    private async Task HideScrollThumbWithDelay()
    {
        await Task.Delay(8000);
        ScrollThumb.IsVisible = false;
    }


  


}