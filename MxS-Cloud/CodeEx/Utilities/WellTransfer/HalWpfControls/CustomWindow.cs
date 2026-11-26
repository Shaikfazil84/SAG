using System;
using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Windows.Threading;
using System.Windows.Shapes;
using System.Windows.Input;
namespace Halliburton.Visualization
{
    public class CustomWindow:Window
    {
        private Control _customFrame;
        private Point _ptCursorOffset;

        private FrameworkElement _sizingBorderLeft;
        private FrameworkElement _sizingBorderTopLeft;
        private FrameworkElement _sizingBorderTop;
        private FrameworkElement _sizingBorderTopRight;
        private FrameworkElement _sizingBorderRight;
        private FrameworkElement _sizingBorderBottomRight;
        private FrameworkElement _sizingBorderBottom;
        private FrameworkElement _sizingBorderBottomLeft;

        static CustomWindow()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(CustomWindow), new FrameworkPropertyMetadata(typeof(CustomWindow)));
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

           //  Handle TitleBar button commands (min/restore/close)
            CommandBindings.Add(new CommandBinding(CustomWindowCommands.MinimizeWindow, OnCommand));
            CommandBindings.Add(new CommandBinding(CustomWindowCommands.MaximizeWindow, OnCommand));
            CommandBindings.Add(new CommandBinding(ApplicationCommands.Close, OnCommand));
            
            _customFrame = (Control)Template.FindName("PART_CustomFrame", this);           
            if (_customFrame != null)
                UpdateFrameSettings();
        }
        private void UpdateFrameSettings()
        {
            Style style = (Style)TryFindResource(new ComponentResourceKey(typeof(CustomWindow), "HalWindowStyle"));
            if (style != null)
                _customFrame.Style = style;
           
                // Make ASYNCHRONOUS call to method that can react to new style
                // (new settings are NOT detected when you call the method directly) 
                new Thread(() => { UpdateFrameBehavior(); }).Start();
            
        }
        private void UpdateFrameBehavior()
        {
            // Attach handlers to events in updated template (CaptionBar dragging, sizing borders...)
            // (because we were called from a different thread, we must also marshall back to the UI thread)

            Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle, (ThreadStart)delegate
            {
                FrameworkElement titleBar = (FrameworkElement)_customFrame.Template.FindName("PART_TitleBar", _customFrame);

                // Support window dragging via caption bar...
                if (titleBar != null)
                    titleBar.MouseLeftButtonDown += (sender, args) => { DragMove(); };

                _sizingBorderLeft = GetSizableBorder("PART_ResizeBorderLeft");
                _sizingBorderTopLeft = GetSizableBorder("PART_ResizeBorderTopLeft");
                _sizingBorderTop = GetSizableBorder("PART_ResizeBorderTop");
                _sizingBorderTopRight = GetSizableBorder("PART_ResizeBorderTopRight");
                _sizingBorderRight = GetSizableBorder("PART_ResizeBorderRight");
                _sizingBorderBottomRight = GetSizableBorder("PART_ResizeBorderBottomRight");
                _sizingBorderBottom = GetSizableBorder("PART_ResizeBorderBottom");
                _sizingBorderBottomLeft = GetSizableBorder("PART_ResizeBorderBottomLeft");

            });
        }

        private void OnCommand(object sender, ExecutedRoutedEventArgs args)
        {
            if (args.Command == CustomWindowCommands.MinimizeWindow)
             WindowState = WindowState.Minimized;
            

            else if (args.Command == CustomWindowCommands.MaximizeWindow)
            {
                if (WindowState == WindowState.Maximized)
                    WindowState = WindowState.Normal;
                else
                    WindowState = WindowState.Maximized;

            }

            else if (args.Command == ApplicationCommands.Close)
                Close();
        }


        private Path GetSizableBorder(string borderSegmentID)
        {
            Path sizingBorderSegment = (Path)_customFrame.Template.FindName(borderSegmentID, _customFrame);

            if (sizingBorderSegment != null)
            {
                sizingBorderSegment.MouseLeftButtonDown += (sender, args) =>
                {
                    if (WindowState != WindowState.Maximized)
                    {
                        Path borderSegment = (Path)sender;
                        _ptCursorOffset = GetCursorOffset(args.GetPosition(this), borderSegment);
                        borderSegment.CaptureMouse();
                    }
                };

                sizingBorderSegment.MouseLeftButtonUp += (sender, args) =>
                {
                    Path borderSegment = (Path)sender;
                    borderSegment.ReleaseMouseCapture();
                };

                sizingBorderSegment.MouseMove += (sender, args) =>
                {
                    Path borderSegment = (Path)sender;

                    if (borderSegment.IsMouseCaptured)
                    {
                        PerformResize(args.GetPosition(this), borderSegment);
                    }
                };
            }

            return sizingBorderSegment;
        }


        private Point GetCursorOffset(Point ptMousePosition, Path borderSegment)
        {
            Point ptOffset = new Point(0, 0);

            if (borderSegment == _sizingBorderLeft)
                ptOffset.X = ptMousePosition.X;

            else if (borderSegment == _sizingBorderTopLeft)
            {
                ptOffset.Y = ptMousePosition.Y;
                ptOffset.X = ptMousePosition.X;
            }

            else if (borderSegment == _sizingBorderTop)
                ptOffset.Y = ptMousePosition.Y;

            else if (borderSegment == _sizingBorderTopRight)
            {
                ptOffset.Y = ptMousePosition.Y;
                ptOffset.X = (Width - ptMousePosition.X);
            }

            else if (borderSegment == _sizingBorderRight)
                ptOffset.X = (Width - ptMousePosition.X);

            else if (borderSegment == _sizingBorderBottomRight)
            {
                ptOffset.X = (Width - ptMousePosition.X);
                ptOffset.Y = (Height - ptMousePosition.Y);
            }

            else if (borderSegment == _sizingBorderBottom)
                ptOffset.Y = Height - ptMousePosition.Y;

            else if (borderSegment == _sizingBorderBottomLeft)
            {
                ptOffset.Y = (Height - ptMousePosition.Y);
                ptOffset.X = ptMousePosition.X;
            }

            return ptOffset;
        }


        private void PerformResize(Point ptMousePosition, Path borderSegment)
        {
            if (borderSegment == _sizingBorderLeft)
            {
                Left += (ptMousePosition.X - _ptCursorOffset.X);
                if (Width <= ptMousePosition.X - _ptCursorOffset.X)
                    Width = 0;
                else
                    Width -= (ptMousePosition.X - _ptCursorOffset.X);
            }

            else if (borderSegment == _sizingBorderTopLeft)
            {
                Left += (ptMousePosition.X - _ptCursorOffset.X);
                if (Width <= ptMousePosition.X - _ptCursorOffset.X)
                    Width = 0;
                else
                    Width -= (ptMousePosition.X - _ptCursorOffset.X);
                Top += (ptMousePosition.Y - _ptCursorOffset.Y);
                if (Height <= ptMousePosition.Y - _ptCursorOffset.Y)
                    Height = 0;
                else
                    Height -= (ptMousePosition.Y - _ptCursorOffset.Y);
            }

            else if (borderSegment == _sizingBorderTop)
            {
                Top += (ptMousePosition.Y - _ptCursorOffset.Y);
                if (Height <= ptMousePosition.Y - _ptCursorOffset.Y)
                    Height = 0;
                else
                    Height -= (ptMousePosition.Y - _ptCursorOffset.Y);
            }

            else if (borderSegment == _sizingBorderTopRight)
            {
                 if (ptMousePosition.X - _ptCursorOffset.X <= 0)
                    Width = 0;
                else
                    Width = ptMousePosition.X - _ptCursorOffset.X;
                
                Top += (ptMousePosition.Y - _ptCursorOffset.Y);
                if (Height <= ptMousePosition.Y - _ptCursorOffset.Y)
                    Height = 0;
                else
                    Height -= (ptMousePosition.Y - _ptCursorOffset.Y);
            }

            else if (borderSegment == _sizingBorderRight)
            {
                if (ptMousePosition.X - _ptCursorOffset.X <= 0)
                    Width = 0;
                else
                    Width = ptMousePosition.X - _ptCursorOffset.X;
            }

            else if (borderSegment == _sizingBorderBottomRight)
            {
                if (ptMousePosition.X - _ptCursorOffset.X <= 0)
                    Width = 0;
                else
                    Width = ptMousePosition.X - _ptCursorOffset.X;
                if (ptMousePosition.Y - _ptCursorOffset.Y <= 0)
                    Height = 0;
                else
                    Height = ptMousePosition.Y - _ptCursorOffset.Y;
            }

            else if (borderSegment == _sizingBorderBottom)
            {
                if (ptMousePosition.Y - _ptCursorOffset.Y <= 0)
                    Height = 0;
                else
                    Height = ptMousePosition.Y - _ptCursorOffset.Y;
            }

            else if (borderSegment == _sizingBorderBottomLeft)
            {
                Left += (ptMousePosition.X - _ptCursorOffset.X);
                if (Width <= ptMousePosition.X - _ptCursorOffset.X)
                    Width = 0;
                else
                    Width -= (ptMousePosition.X - _ptCursorOffset.X);

                if (ptMousePosition.Y - _ptCursorOffset.Y <= 0)
                    Height = 0;
                else
                    Height = ptMousePosition.Y - _ptCursorOffset.Y;
            }
        }
    }
}
