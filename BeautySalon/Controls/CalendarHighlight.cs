using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace BeautySalon.Controls
{
    public static class CalendarHighlight
    {
        public static readonly DependencyProperty HighlightedDatesProperty =
            DependencyProperty.RegisterAttached(
                "HighlightedDates",
                typeof(IEnumerable<DateTime>),
                typeof(CalendarHighlight),
                new PropertyMetadata(null, OnChanged));

        public static readonly DependencyProperty HighlightBrushProperty =
            DependencyProperty.RegisterAttached(
                "HighlightBrush",
                typeof(Brush),
                typeof(CalendarHighlight),
                new PropertyMetadata(Brushes.LightSkyBlue, OnChanged));

        public static IEnumerable<DateTime>? GetHighlightedDates(DependencyObject obj) =>
            (IEnumerable<DateTime>?)obj.GetValue(HighlightedDatesProperty);

        public static void SetHighlightedDates(DependencyObject obj, IEnumerable<DateTime>? value) =>
            obj.SetValue(HighlightedDatesProperty, value);

        public static Brush GetHighlightBrush(DependencyObject obj) =>
            (Brush)obj.GetValue(HighlightBrushProperty);

        public static void SetHighlightBrush(DependencyObject obj, Brush value) =>
            obj.SetValue(HighlightBrushProperty, value);

        private static void OnChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Calendar calendar)
            {
                calendar.Loaded -= OnCalendarLoaded;
                calendar.Loaded += OnCalendarLoaded;
                calendar.DisplayDateChanged -= OnDisplayDateChanged;
                calendar.DisplayDateChanged += OnDisplayDateChanged;
                ApplyHighlights(calendar, calendar);
                return;
            }

            if (d is DatePicker datePicker)
            {
                datePicker.CalendarOpened -= OnCalendarOpened;
                datePicker.CalendarOpened += OnCalendarOpened;
            }
        }

        private static void OnCalendarLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is Calendar calendar)
                ApplyHighlights(calendar, calendar);
        }

        private static void OnCalendarOpened(object sender, RoutedEventArgs e)
        {
            if (sender is not DatePicker datePicker)
                return;

            var calendar = FindVisualChild<Calendar>(datePicker);
            if (calendar is null)
                return;

            calendar.DisplayDateChanged -= OnDisplayDateChanged;
            calendar.DisplayDateChanged += OnDisplayDateChanged;
            calendar.Tag = datePicker;
            ApplyHighlights(datePicker, calendar);
        }

        private static void OnDisplayDateChanged(object? sender, CalendarDateChangedEventArgs e)
        {
            if (sender is not Calendar calendar)
                return;

            DependencyObject source = calendar.Tag is DatePicker datePicker
                ? datePicker
                : calendar;
            ApplyHighlights(source, calendar);
        }

        private static void ApplyHighlights(DependencyObject source, Calendar calendar)
        {
            var dates = GetHighlightedDates(source)?.Select(date => date.Date).ToHashSet();
            var brush = GetHighlightBrush(source);

            foreach (var dayButton in FindVisualChildren<CalendarDayButton>(calendar))
            {
                if (dayButton.DataContext is not DateTime date)
                    continue;

                if (dates is not null && dates.Contains(date.Date))
                {
                    dayButton.Background = brush;
                    dayButton.FontWeight = FontWeights.SemiBold;
                }
                else
                {
                    dayButton.ClearValue(Control.BackgroundProperty);
                    dayButton.ClearValue(Control.FontWeightProperty);
                }
            }
        }

        private static T? FindVisualChild<T>(DependencyObject parent) where T : DependencyObject =>
            FindVisualChildren<T>(parent).FirstOrDefault();

        private static IEnumerable<T> FindVisualChildren<T>(DependencyObject parent) where T : DependencyObject
        {
            var count = VisualTreeHelper.GetChildrenCount(parent);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T typed)
                    yield return typed;

                foreach (var nested in FindVisualChildren<T>(child))
                    yield return nested;
            }
        }
    }
}
