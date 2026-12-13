using System;
using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;

class Converter
{
    static readonly Color DefaultAccent = Color.FromRgb(50, 121, 182);
    static readonly Color CompletedAccent = Color.FromRgb(61, 143, 82);
    static readonly Color InputErrorAccent = Color.FromRgb(183, 118, 32);

    static Color ReadAccent(string[] args)
    {
        const string prefix = "--accent=#";
        foreach (var arg in args) {
            uint rgb;
            if (arg.StartsWith(prefix, StringComparison.Ordinal) && arg.Length == prefix.Length + 6
                && uint.TryParse(arg.Substring(prefix.Length), NumberStyles.AllowHexSpecifier,
                                 CultureInfo.InvariantCulture, out rgb)) {
                return Color.FromRgb((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb);
            }
        }
        return DefaultAccent;
    }

    static Color Tint(Color accent, double white)
    {
        return Color.FromRgb((byte)Math.Round(accent.R + (255 - accent.R) * white),
                             (byte)Math.Round(accent.G + (255 - accent.G) * white),
                             (byte)Math.Round(accent.B + (255 - accent.B) * white));
    }

    static void SetAccent(Window window, Border strip, TextBlock status, Color accent, bool highContrast)
    {
        if (highContrast) {
            strip.SetResourceReference(Border.BackgroundProperty, SystemColors.ControlBrushKey);
            status.SetResourceReference(TextBlock.ForegroundProperty, SystemColors.ControlTextBrushKey);
            return;
        }
        var brush = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(0, 1) };
        brush.GradientStops.Add(new GradientStop(Tint(accent, .91), 0));
        brush.GradientStops.Add(new GradientStop(Tint(accent, .82), .48));
        brush.GradientStops.Add(new GradientStop(Tint(accent, .71), .51));
        brush.GradientStops.Add(new GradientStop(Tint(accent, .82), 1));
        brush.Freeze();
        window.Resources["AeroAccentBrush"] = brush;
        strip.SetResourceReference(Border.BackgroundProperty, "AeroAccentBrush");
        status.Foreground = Brushes.Black;
    }

    [STAThread]
    static int Main(string[] args)
    {
        var application = new Application();
        Window window;
        using (var stream = typeof(Converter).Assembly.GetManifestResourceStream("Converter.xaml"))
            window = (Window)XamlReader.Load(stream);
        var aero = new ResourceDictionary();
        var strip = (Border)window.FindName("CommandStrip");
        var status = (TextBlock)window.FindName("Status");
        var preferredAccent = ReadAccent(args);
        Color effectiveAccent = preferredAccent;
        Action applyTheme = delegate {
            bool highContrast = SystemParameters.HighContrast;
            if (highContrast) {
                window.Resources.MergedDictionaries.Remove(aero);
            } else if (!window.Resources.MergedDictionaries.Contains(aero)) {
                if (aero.Source == null)
                    aero.Source = new Uri("/PresentationFramework.Aero;v4.0.0.0;31bf3856ad364e35;component/themes/Aero.NormalColor.xaml", UriKind.Relative);
                window.Resources.MergedDictionaries.Add(aero);
            }
            SetAccent(window, strip, status, effectiveAccent, highContrast);
        };
        Action<string, Color> setStatus = (message, accent) => {
            status.Text = message;
            effectiveAccent = accent;
            applyTheme();
        };
        setStatus("Ready", preferredAccent);

        var amount = (TextBox)window.FindName("Amount");
        var from = (ComboBox)window.FindName("FromUnit");
        var to = (ComboBox)window.FindName("ToUnit");
        var result = (TextBox)window.FindName("Result");
        var problem = (TextBlock)window.FindName("Problem");
        var convert = (Button)window.FindName("ConvertButton");
        string[] units = { "Meters", "Kilometers", "Feet", "Miles" };
        double[] meters = { 1, 1000, 0.3048, 1609.344 };
        from.ItemsSource = to.ItemsSource = units;
        from.SelectedIndex = 0;
        to.SelectedIndex = 2;
        Action reset = delegate {
            result.Clear();
            problem.Visibility = Visibility.Collapsed;
            AutomationProperties.SetHelpText(amount, "");
            setStatus("Ready", preferredAccent);
        };
        amount.TextChanged += delegate { reset(); };
        from.SelectionChanged += delegate { reset(); };
        to.SelectionChanged += delegate { reset(); };
        window.ContentRendered += delegate { amount.Focus(); };
        convert.Click += delegate {
            double value;
            var culture = CultureInfo.CurrentCulture;
            bool valid = double.TryParse(amount.Text, NumberStyles.Float, culture, out value);
            double answer = value * (meters[from.SelectedIndex] / meters[to.SelectedIndex]);
            if (!valid || value < 0 || double.IsNaN(answer) || double.IsInfinity(answer)) {
                result.Clear();
                problem.Text = "Enter a finite length of zero or more, such as " + 1.5.ToString(culture) + ".";
                problem.Visibility = Visibility.Visible;
                setStatus("Check the length", InputErrorAccent);
                AutomationProperties.SetHelpText(amount, problem.Text);
                amount.Focus();
                amount.SelectAll();
                return;
            }
            result.Text = answer.ToString("G12", culture);
            setStatus("Conversion complete", CompletedAccent);
        };
        if (Array.IndexOf(args, "--self-test") >= 0) {
            if (ReadAccent(new[] { "--accent=#8040c0" }) != Color.FromRgb(128, 64, 192) ||
                ReadAccent(new[] { "--accent=#invalid" }) != DefaultAccent) return 10;
            window.Measure(new Size(406, 600));
            window.Arrange(new Rect(window.DesiredSize));
            Action click = () => convert.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Brush ready = strip.Background;
            amount.Text = "-1";
            click();
            if (problem.Visibility != Visibility.Visible || result.Text != "") return 1;
            Brush invalid = strip.Background;
            if (status.Text != "Check the length" ||
                (!SystemParameters.HighContrast && invalid == ready)) return 5;
            amount.Text = 0.3048.ToString(CultureInfo.CurrentCulture);
            click();
            if (result.Text != "1" || problem.Visibility != Visibility.Collapsed) return 2;
            if (status.Text != "Conversion complete" ||
                (!SystemParameters.HighContrast && strip.Background == invalid)) return 6;
            to.SelectedIndex = 0;
            if (result.Text != "") return 3;
            if (status.Text != "Ready") return 7;
            if (!SystemParameters.HighContrast) {
                var gradient = (LinearGradientBrush)strip.Background;
                if (gradient.GradientStops[2].Color != Tint(preferredAccent, .71)) return 8;
            }
            from.SelectedIndex = 1;
            amount.Text = "2";
            click();
            if (result.Text != "2000") return 4;
            SetAccent(window, strip, status, effectiveAccent, true);
            return strip.Background is SolidColorBrush ? 0 : 9;
        }
        System.ComponentModel.PropertyChangedEventHandler systemChanged = (sender, e) => {
            if (e.PropertyName == "HighContrast") window.Dispatcher.Invoke(applyTheme);
        };
        SystemParameters.StaticPropertyChanged += systemChanged;
        try {
            window.ShowDialog();
        } finally {
            SystemParameters.StaticPropertyChanged -= systemChanged;
        }
        return 0;
    }
}
