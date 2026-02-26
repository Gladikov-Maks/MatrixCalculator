using System;
using UIKit;
using CoreGraphics;
using Foundation;
using MatrixLibrary;

namespace MatrixCalculator
{
    public class ViewController : UIViewController
    {
        private UITextView matrixATextView;
        private UITextView matrixBTextView;
        private UITextView resultTextView;
        private UIButton addButton, subtractButton, multiplyButton, transposeButton;
        private UILabel statusLabel;
        
        private MatrixLibrary.MatrixLibrary _matrixLibraryA;
        private MatrixLibrary.MatrixLibrary _matrixLibraryB;

        public ViewController()
        {
        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            
            SetupUI();
            SetupEventHandlers();
            InitializeMatrices();
        }

        private void SetupUI()
        {
            View.BackgroundColor = UIColor.White;
            
            // Title
            var titleLabel = new UILabel
            {
                Frame = new CGRect(20, 40, View.Bounds.Width - 40, 40),
                Text = "Matrix Calculator",
                Font = UIFont.BoldSystemFontOfSize(24),
                TextAlignment = UITextAlignment.Center,
                TextColor = UIColor.Black
            };
            
            // Matrix A Section
            var matrixALabel = new UILabel
            {
                Frame = new CGRect(20, 90, 100, 30),
                Text = "Matrix A:",
                Font = UIFont.BoldSystemFontOfSize(16),
                TextColor = UIColor.Black
            };
            
            matrixATextView = new UITextView
            {
                Frame = new CGRect(20, 130, View.Bounds.Width/2 - 25, 120),
                BackgroundColor = UIColor.FromWhiteAlpha(0.95f, 1.0f),
                Font = UIFont.SystemFontOfSize(14),
                TextColor = UIColor.Black,
                KeyboardType = UIKeyboardType.NumbersAndPunctuation,
                ReturnKeyType = UIReturnKeyType.Done,
                Layer = { CornerRadius = 8, BorderWidth = 1, BorderColor = UIColor.LightGray.CGColor }
            };
            
            // Matrix B Section
            var matrixBLabel = new UILabel
            {
                Frame = new CGRect(View.Bounds.Width/2 + 5, 90, 100, 30),
                Text = "Matrix B:",
                Font = UIFont.BoldSystemFontOfSize(16),
                TextColor = UIColor.Black
            };
            
            matrixBTextView = new UITextView
            {
                Frame = new CGRect(View.Bounds.Width/2 + 5, 130, View.Bounds.Width/2 - 25, 120),
                BackgroundColor = UIColor.FromWhiteAlpha(0.95f, 1.0f),
                Font = UIFont.SystemFontOfSize(14),
                TextColor = UIColor.Black,
                KeyboardType = UIKeyboardType.NumbersAndPunctuation,
                ReturnKeyType = UIReturnKeyType.Done,
                Layer = { CornerRadius = 8, BorderWidth = 1, BorderColor = UIColor.LightGray.CGColor }
            };
            
            // Buttons Row 1
            addButton = CreateButton("A + B", 270, 20, UIColor.FromRGB(0, 122, 255));
            subtractButton = CreateButton("A - B", 270, View.Bounds.Width/2 + 10, UIColor.FromRGB(0, 122, 255));
            
            // Buttons Row 2
            multiplyButton = CreateButton("A × B", 320, 20, UIColor.FromRGB(255, 149, 0));
            transposeButton = CreateButton("Transpose A", 320, View.Bounds.Width/2 + 10, UIColor.FromRGB(255, 149, 0));
            
            // Result Section
            var resultLabel = new UILabel
            {
                Frame = new CGRect(20, 380, 100, 30),
                Text = "Result:",
                Font = UIFont.BoldSystemFontOfSize(16),
                TextColor = UIColor.Black
            };
            
            resultTextView = new UITextView
            {
                Frame = new CGRect(20, 420, View.Bounds.Width - 40, 120),
                BackgroundColor = UIColor.FromWhiteAlpha(0.9f, 1.0f),
                Font = UIFont.SystemFontOfSize(14),
                TextColor = UIColor.Black,
                Editable = false,
                Layer = { CornerRadius = 8, BorderWidth = 1, BorderColor = UIColor.LightGray.CGColor }
            };
            
            // Status Label
            statusLabel = new UILabel
            {
                Frame = new CGRect(20, 560, View.Bounds.Width - 40, 60),
                Text = "Enter matrices (comma/space separated, rows separated by semicolon)\nExample: 1,2,3;4,5,6",
                Font = UIFont.SystemFontOfSize(12),
                TextColor = UIColor.Gray,
                Lines = 0,
                LineBreakMode = UILineBreakMode.WordWrap
            };
            
            // Add all views
            View.AddSubviews(titleLabel, matrixALabel, matrixATextView,
                           matrixBLabel, matrixBTextView, resultLabel,
                           resultTextView, addButton, subtractButton,
                           multiplyButton, transposeButton, statusLabel);
        }

        private UIButton CreateButton(string title, nfloat y, nfloat x, UIColor color)
        {
            var button = new UIButton(UIButtonType.System)
            {
                Frame = new CGRect(x, y, View.Bounds.Width/2 - 30, 40),
                BackgroundColor = color,
            };
            button.SetTitle(title, UIControlState.Normal);
            button.SetTitleColor(UIColor.White, UIControlState.Normal);
            button.TitleLabel.Font = UIFont.BoldSystemFontOfSize(14);
            button.Layer.CornerRadius = 8;
            button.ClipsToBounds = true;

            return button;
        }

        private void SetupEventHandlers()
        {
            addButton.TouchUpInside += (s, e) => PerformOperation("add");
            subtractButton.TouchUpInside += (s, e) => PerformOperation("subtract");
            multiplyButton.TouchUpInside += (s, e) => PerformOperation("multiply");
            transposeButton.TouchUpInside += (s, e) => PerformOperation("transpose");
            
            matrixATextView.Changed += (sender, e) => ParseMatrixA();
            matrixBTextView.Changed += (sender, e) => ParseMatrixB();
        }

        private void InitializeMatrices()
        {
            matrixATextView.Text = "1, 2, 3;\n4, 5, 6";
            matrixBTextView.Text = "7, 8, 9;\n10, 11, 12";
            ParseMatrixA();
            ParseMatrixB();
        }

        private void ParseMatrixA()
        {
            try
            {
                _matrixLibraryA = ParseMatrix(matrixATextView.Text);
                UpdateStatus("✓ Matrix A parsed successfully", UIColor.FromRGB(0, 200, 0));
            }
            catch (Exception ex)
            {
                UpdateStatus($"✗ Error parsing Matrix A: {ex.Message}", UIColor.Red);
            }
        }

        private void ParseMatrixB()
        {
            try
            {
                _matrixLibraryB = ParseMatrix(matrixBTextView.Text);
                UpdateStatus("✓ Matrix B parsed successfully", UIColor.FromRGB(0, 200, 0));
            }
            catch (Exception ex)
            {
                UpdateStatus($"✗ Error parsing Matrix B: {ex.Message}", UIColor.Red);
            }
        }

        private MatrixLibrary.MatrixLibrary ParseMatrix(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Matrix text cannot be empty");

            var rows = text.Split(';', StringSplitOptions.RemoveEmptyEntries);
            var rowCount = rows.Length;
            var colCount = 0;

            var firstRow = rows[0].Split(new[] { ',', ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            colCount = firstRow.Length;

            var data = new double[rowCount, colCount];

            for (int i = 0; i < rowCount; i++)
            {
                var values = rows[i].Split(new[] { ',', ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                
                if (values.Length != colCount)
                    throw new ArgumentException($"Row {i + 1} has different number of columns");
                
                for (int j = 0; j < colCount; j++)
                {
                    // Используем инвариантную культуру для парсинга чисел с точкой
                    if (!double.TryParse(values[j], System.Globalization.NumberStyles.Any, 
                        System.Globalization.CultureInfo.InvariantCulture, out double value))
                        throw new ArgumentException($"Invalid number at position ({i + 1},{j + 1})");
                    
                    data[i, j] = value;
                }
            }

            return new MatrixLibrary.MatrixLibrary(data);
        }

        private void PerformOperation(string operation)
        {
            try
            {
                MatrixLibrary.MatrixLibrary result = null;
                
                switch (operation)
                {
                    case "add":
                        if (_matrixLibraryA == null || _matrixLibraryB == null)
                            throw new InvalidOperationException("Both matrices must be set");
                        result = _matrixLibraryA.Add(_matrixLibraryB);
                        break;
                        
                    case "subtract":
                        if (_matrixLibraryA == null || _matrixLibraryB == null)
                            throw new InvalidOperationException("Both matrices must be set");
                        result = _matrixLibraryA.Subtract(_matrixLibraryB);
                        break;
                        
                    case "multiply":
                        if (_matrixLibraryA == null || _matrixLibraryB == null)
                            throw new InvalidOperationException("Both matrices must be set");
                        result = _matrixLibraryA.Multiply(_matrixLibraryB);
                        break;
                        
                    case "transpose":
                        if (_matrixLibraryA == null)
                            throw new InvalidOperationException("Matrix A must be set");
                        result = _matrixLibraryA.Transpose();
                        break;
                }
                
                if (result != null)
                {
                    resultTextView.Text = MatrixToString(result);
                    UpdateStatus($"✓ Operation '{operation}' completed successfully", UIColor.FromRGB(0, 200, 0));
                }
            }
            catch (Exception ex)
            {
                resultTextView.Text = $"Error: {ex.Message}";
                UpdateStatus($"✗ Operation failed: {ex.Message}", UIColor.Red);
            }
        }

        private string MatrixToString(MatrixLibrary.MatrixLibrary matrixLibrary)
        {
            var result = "";
            var invariantCulture = System.Globalization.CultureInfo.InvariantCulture;
            
            for (int i = 0; i < matrixLibrary.Rows; i++)
            {
                for (int j = 0; j < matrixLibrary.Columns; j++)
                {
                    // Используем инвариантную культуру для форматирования с точкой
                    result += matrixLibrary[i, j].ToString("0.00", invariantCulture);
                    if (j < matrixLibrary.Columns - 1) result += "\t";
                }
                result += "\n";
            }
            return result;
        }

        private void UpdateStatus(string message, UIColor color)
        {
            statusLabel.Text = message;
            statusLabel.TextColor = color;
        }
    }
}