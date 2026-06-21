using System;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Calender;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        yearMonthText.Text = DateTime.Now.ToString("MMMM yyyy");
        dayText.Text = DateTime.Now.ToString("dd");
    }
    
}