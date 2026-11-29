using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;

namespace VyntherrClient;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed) DragMove();
    }

    private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    private void Close_Click(object sender, RoutedEventArgs e) => Close();

    private void Play_Click(object sender, RoutedEventArgs e)
    {
        PlayBtn.IsEnabled = false;
        StatusText.Text = "Launching Vyntherr...";
        ProgressTrack.Opacity = 1;
        ProgressFill.Width = 0;

        var anim = new DoubleAnimation(0, ProgressTrack.Width, TimeSpan.FromSeconds(2.5))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
        };
        anim.Completed += (_, _) =>
        {
            StatusText.Text = "Ready!";
            PlayBtn.IsEnabled = true;
            // TODO: start your game / app here, e.g.
            // System.Diagnostics.Process.Start("path\\to\\program.exe");
        };
        ProgressFill.BeginAnimation(WidthProperty, anim);
    }
}
