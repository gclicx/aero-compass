using System;
using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Markup;

class Converter
{
    [STAThread]
    static int Main(string[] args)
    {
        var application = new Application();
        Window window;
        using (var stream = typeof(Converter).Assembly.GetManifestResourceStream("Converter.xaml"))
            window = (Window)XamlReader.Load(stream);
        if (!SystemParameters.HighContrast)
            window.Resources.MergedDictionaries.Add(new ResourceDictionary {
                Source = new Uri("/PresentationFramework.Aero;v4.0.0.0;31bf3856ad364e35;component/themes/Aero.NormalColor.xaml", UriKind.Relative)
            });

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
                AutomationProperties.SetHelpText(amount, problem.Text);
                amount.Focus();
                amount.SelectAll();
                return;
            }
            result.Text = answer.ToString("G12", culture);
        };
        if (args.Length == 1 && args[0] == "--self-test") {
            window.Measure(new Size(406, 600));
            window.Arrange(new Rect(window.DesiredSize));
            Action click = () => convert.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            amount.Text = "-1";
            click();
            if (problem.Visibility != Visibility.Visible || result.Text != "") return 1;
            amount.Text = 0.3048.ToString(CultureInfo.CurrentCulture);
            click();
            if (result.Text != "1" || problem.Visibility != Visibility.Collapsed) return 2;
            to.SelectedIndex = 0;
            if (result.Text != "") return 3;
            from.SelectedIndex = 1;
            amount.Text = "2";
            click();
            return result.Text == "2000" ? 0 : 4;
        }
        window.ShowDialog();
        return 0;
    }
}
