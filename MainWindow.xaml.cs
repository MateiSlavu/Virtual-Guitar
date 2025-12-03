using System;
using System.Media;
using System.Threading;
using System.Windows;
using System.Windows.Controls;

namespace VirtualGuitarGUI
{
    public partial class MainWindow : Window
    {
        // Standard tuning frequencies
        private readonly double[] OpenStringFrequencies =
        {
            82.41,   // 6th string - E2
            110.00,  // 5th string - A2
            146.83,  // 4th string - D3
            196.00,  // 3rd string - G3
            246.94,  // 2nd string - B3
            329.63   // 1st string - E4
        };

        private const int MaxFrets = 22;

        public MainWindow()
        {
            InitializeComponent();
            BuildFretboard();
        }

        private void BuildFretboard()
        {
            int strings = 6;

            FretboardGrid.RowDefinitions.Clear();
            FretboardGrid.ColumnDefinitions.Clear();

            // Create columns (1 label + 22 frets = 23 columns)
            for (int col = 0; col <= MaxFrets + 1; col++)
            {
                FretboardGrid.ColumnDefinitions.Add(new ColumnDefinition());
            }

            // Create rows (6 strings)
            for (int row = 0; row < strings; row++)
            {
                FretboardGrid.RowDefinitions.Add(new RowDefinition());
            }

            // Add buttons
            for (int s = 0; s < strings; s++)
            {
                int stringNumber = strings - s;

                // Label (String 6, String 5, ...)
                TextBlock label = new TextBlock
                {
                    Text = $"String {stringNumber}",
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(5)
                };

                Grid.SetRow(label, s);
                Grid.SetColumn(label, 0);
                FretboardGrid.Children.Add(label);

                // Frets 0–22
                for (int f = 0; f <= MaxFrets; f++)
                {
                    Button btn = new Button
                    {
                        Content = $"{f}",
                        Width = 55,
                        Height = 35,
                        Margin = new Thickness(3),
                        Tag = new Tuple<int, int>(stringNumber, f)
                    };

                    btn.Click += FretButtonClick;

                    Grid.SetRow(btn, s);
                    Grid.SetColumn(btn, f + 1);
                    FretboardGrid.Children.Add(btn);
                }
            }
        }

        private void FretButtonClick(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn?.Tag is Tuple<int, int> info)
            {
                int stringNumber = info.Item1;
                int fret = info.Item2;

                int stringIndex = 6 - stringNumber;
                double freq = GetNoteFrequency(stringIndex, fret);

                PlayTone(freq, 180);
            }
        }

        private double GetNoteFrequency(int stringIndex, int fret)
        {
            double openFreq = OpenStringFrequencies[stringIndex];
            return openFreq * Math.Pow(2, fret / 12.0);
        }

        private void PlayTone(double frequency, int durationMs)
        {
            int freqInt = (int)Math.Round(frequency);
            freqInt = Math.Max(37, Math.Min(32767, freqInt));

            try
            {
                Console.Beep(freqInt, durationMs);
            }
            catch
            {
                MessageBox.Show("Your system does not support Console.Beep.");
            }
        }
    }
}
