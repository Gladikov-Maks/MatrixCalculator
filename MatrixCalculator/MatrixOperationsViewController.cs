using System;
using UIKit;
using CoreGraphics;
using MatrixLibrary;

namespace MatrixCalculator
{
    public class MatrixOperationsViewController : UIViewController
    {
        private UITextField sizeField;
        private UITextView matrixInputTextView;
        private UITextView resultTextView;
        private UIButton createButton, identityButton, zeroButton, traceButton, detButton, symmetricButton, diagonalButton;
        private UILabel statusLabel;
        
        private MatrixLibrary.MatrixLibrary _currentMatrixLibrary;

        public MatrixOperationsViewController()
        {
        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            SetupUI();
            SetupEventHandlers();
        }
        
        private void SetupUI()
        {
            View.BackgroundColor = UIColor.White;
            
            var titleLabel = new UILabel
            {
                Frame = new CGRect(20, 40, View.Bounds.Width - 40, 30),
                Text = "Advanced Matrix Operations",
                Font = UIFont.BoldSystemFontOfSize(20),
                TextAlignment = UITextAlignment.Center,
                TextColor = UIColor.Black
            };
            
            // Size input
            var sizeLabel = new UILabel
            {
                Frame = new CGRect(20, 90, 100, 30),
                Text = "Matrix Size:",
                Font = UIFont.SystemFontOfSize(16),
                TextColor = UIColor.Black
            };
            
            sizeField = new UITextField
            {
                Frame = new CGRect(130, 90, 80, 30),
                Placeholder = "n x n",
                BorderStyle = UITextBorderStyle.RoundedRect,
                KeyboardType = UIKeyboardType.NumberPad,
                TextAlignment = UITextAlignment.Center,
                Text = "3"
            };
            
            // Matrix input
            var matrixLabel = new UILabel
            {
                Frame = new CGRect(20, 140, 200, 30),
                Text = "Matrix Input:",
                Font = UIFont.BoldSystemFontOfSize(16),
                TextColor = UIColor.Black
            };
            
            matrixInputTextView = new UITextView
            {
                Frame = new CGRect(20, 180, View.Bounds.Width - 40, 120),
                BackgroundColor = UIColor.FromWhiteAlpha(0.95f, 1.0f),
                Font = UIFont.SystemFontOfSize(14),
                TextColor = UIColor.Black,
                KeyboardType = UIKeyboardType.NumbersAndPunctuation,
                ReturnKeyType = UIReturnKeyType.Done,
                Layer = { CornerRadius = 8, BorderWidth = 1, BorderColor = UIColor.LightGray.CGColor },
                Text = "1,0,0\n0,1,0\n0,0,1"
            };
            
            // Buttons - Row 1
            identityButton = CreateOperationButton("Identity", 320, 20, UIColor.FromRGB(52, 199, 89));
            zeroButton = CreateOperationButton("Zero Matrix", 320, View.Bounds.Width/2 + 10, UIColor.FromRGB(52, 199, 89));
            
            // Buttons - Row 2
            createButton = CreateOperationButton("Create", 370, 20, UIColor.FromRGB(0, 122, 255));
            traceButton = CreateOperationButton("Trace", 370, View.Bounds.Width/2 + 10, UIColor.FromRGB(255, 149, 0));
            
            // Buttons - Row 3
            detButton = CreateOperationButton("Determinant", 420, 20, UIColor.FromRGB(255, 149, 0));
            symmetricButton = CreateOperationButton("Symmetric", 420, View.Bounds.Width/2 + 10, UIColor.FromRGB(175, 82, 222));
            
            // Buttons - Row 4
            diagonalButton = CreateOperationButton("Diagonal", 470, 20, UIColor.FromRGB(175, 82, 222));
            
            // Result display
            var resultLabel = new UILabel
            {
                Frame = new CGRect(20, 520, 100, 30),
                Text = "Result:",
                Font = UIFont.BoldSystemFontOfSize(16),
                TextColor = UIColor.Black
            };
            
            resultTextView = new UITextView
            {
                Frame = new CGRect(20, 560, View.Bounds.Width - 40, 120),
                BackgroundColor = UIColor.FromWhiteAlpha(0.9f, 1.0f),
                Font = UIFont.SystemFontOfSize(14),
                TextColor = UIColor.Black,
                Editable = false,
                Layer = { CornerRadius = 8, BorderWidth = 1, BorderColor = UIColor.LightGray.CGColor }
            };
            
            // Status label
            statusLabel = new UILabel
            {
                Frame = new CGRect(20, 690, View.Bounds.Width - 40, 40),
                Text = "Enter matrix or use buttons to generate",
                Font = UIFont.SystemFontOfSize(12),
                TextColor = UIColor.Gray,
                Lines = 0,
                LineBreakMode = UILineBreakMode.WordWrap
            };
            
            View.AddSubviews(titleLabel, sizeLabel, sizeField, matrixLabel, 
                           matrixInputTextView, identityButton, zeroButton, 
                           createButton, traceButton, detButton, symmetricButton, 
                           diagonalButton, resultLabel, resultTextView, statusLabel);
        }
        
        private UIButton CreateOperationButton(string title, nfloat y, nfloat x, UIColor color)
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
            identityButton.TouchUpInside += CreateIdentityMatrix;
            zeroButton.TouchUpInside += CreateZeroMatrix;
            createButton.TouchUpInside += CreateCustomMatrix;
            traceButton.TouchUpInside += CalculateTrace;
            detButton.TouchUpInside += CalculateDeterminant;
            symmetricButton.TouchUpInside += CheckSymmetric;
            diagonalButton.TouchUpInside += CheckDiagonal;
        }
        
        private void CreateIdentityMatrix(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(sizeField.Text, out int size) || size <= 0)
                {
                    ShowError("Please enter a valid positive integer for size");
                    return;
                }
                
                _currentMatrixLibrary = MatrixLibrary.MatrixLibrary.Identity(size);
                matrixInputTextView.Text = MatrixToString(_currentMatrixLibrary);
                UpdateStatus($"✓ Created identity matrix {size}x{size}", UIColor.FromRGB(0, 200, 0));
                resultTextView.Text = $"Identity matrix {size}x{size} created";
            }
            catch (Exception ex)
            {
                ShowError($"Error creating identity matrix: {ex.Message}");
            }
        }
        
        private void CreateZeroMatrix(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(sizeField.Text, out int size) || size <= 0)
                {
                    ShowError("Please enter a valid positive integer for size");
                    return;
                }
                
                _currentMatrixLibrary = MatrixLibrary.MatrixLibrary.Zero(size, size);
                matrixInputTextView.Text = MatrixToString(_currentMatrixLibrary);
                UpdateStatus($"✓ Created zero matrix {size}x{size}", UIColor.FromRGB(0, 200, 0));
                resultTextView.Text = $"Zero matrix {size}x{size} created";
            }
            catch (Exception ex)
            {
                ShowError($"Error creating zero matrix: {ex.Message}");
            }
        }
        
        private void CreateCustomMatrix(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(matrixInputTextView.Text))
                {
                    ShowError("Please enter matrix data");
                    return;
                }
                
                _currentMatrixLibrary = ParseMatrix(matrixInputTextView.Text);
                UpdateStatus($"✓ Matrix created successfully ({_currentMatrixLibrary.Rows}x{_currentMatrixLibrary.Columns})", 
                           UIColor.FromRGB(0, 200, 0));
                resultTextView.Text = $"Matrix {_currentMatrixLibrary.Rows}x{_currentMatrixLibrary.Columns} created";
            }
            catch (Exception ex)
            {
                ShowError($"Error creating matrix: {ex.Message}");
            }
        }
        
        private void CalculateTrace(object sender, EventArgs e)
        {
            try
            {
                if (_currentMatrixLibrary == null)
                {
                    ShowError("Please create a matrix first");
                    return;
                }
                
                var trace = _currentMatrixLibrary.Trace();
                resultTextView.Text = $"Trace = {trace:F4}";
                UpdateStatus($"✓ Trace calculated: {trace:F4}", UIColor.FromRGB(0, 200, 0));
            }
            catch (Exception ex)
            {
                ShowError($"Error calculating trace: {ex.Message}");
            }
        }
        
        private void CalculateDeterminant(object sender, EventArgs e)
        {
            try
            {
                if (_currentMatrixLibrary == null)
                {
                    ShowError("Please create a matrix first");
                    return;
                }
                
                if (!_currentMatrixLibrary.IsSquare)
                {
                    ShowError("Determinant is only defined for square matrices");
                    return;
                }
                
                if (_currentMatrixLibrary.Rows > 10)
                {
                    ShowError("Determinant calculation is recommended for matrices up to 10x10");
                    return;
                }
                
                var det = _currentMatrixLibrary.Determinant();
                resultTextView.Text = $"Determinant = {det:F4}";
                UpdateStatus($"✓ Determinant calculated: {det:F4}", UIColor.FromRGB(0, 200, 0));
            }
            catch (Exception ex)
            {
                ShowError($"Error calculating determinant: {ex.Message}");
            }
        }
        
        private void CheckSymmetric(object sender, EventArgs e)
        {
            try
            {
                if (_currentMatrixLibrary == null)
                {
                    ShowError("Please create a matrix first");
                    return;
                }
                
                bool isSymmetric = MatrixOperations.IsSymmetric(_currentMatrixLibrary);
                resultTextView.Text = isSymmetric ? 
                    "Matrix is symmetric ✓" : 
                    "Matrix is NOT symmetric ✗";
                UpdateStatus(isSymmetric ? 
                    "✓ Matrix is symmetric" : 
                    "✗ Matrix is not symmetric", 
                    isSymmetric ? UIColor.FromRGB(0, 200, 0) : UIColor.Orange);
            }
            catch (Exception ex)
            {
                ShowError($"Error checking symmetry: {ex.Message}");
            }
        }
        
        private void CheckDiagonal(object sender, EventArgs e)
        {
            try
            {
                if (_currentMatrixLibrary == null)
                {
                    ShowError("Please create a matrix first");
                    return;
                }
                
                bool isDiagonal = MatrixOperations.IsDiagonal(_currentMatrixLibrary);
                resultTextView.Text = isDiagonal ? 
                    "Matrix is diagonal ✓" : 
                    "Matrix is NOT diagonal ✗";
                UpdateStatus(isDiagonal ? 
                    "✓ Matrix is diagonal" : 
                    "✗ Matrix is not diagonal", 
                    isDiagonal ? UIColor.FromRGB(0, 200, 0) : UIColor.Orange);
            }
            catch (Exception ex)
            {
                ShowError($"Error checking diagonal: {ex.Message}");
            }
        }
        
        private MatrixLibrary.MatrixLibrary ParseMatrix(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Matrix text cannot be empty");

            var rows = text.Split(new[] { ';', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            var rowCount = rows.Length;
            var colCount = 0;

            var firstRow = rows[0].Split(new[] { ',', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            colCount = firstRow.Length;

            var data = new double[rowCount, colCount];

            for (int i = 0; i < rowCount; i++)
            {
                var values = rows[i].Split(new[] { ',', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                
                if (values.Length != colCount)
                    throw new ArgumentException($"Row {i + 1} has different number of columns");
                
                for (int j = 0; j < colCount; j++)
                {
                    if (!double.TryParse(values[j], out double value))
                        throw new ArgumentException($"Invalid number at position ({i + 1},{j + 1})");
                    
                    data[i, j] = value;
                }
            }

            return new MatrixLibrary.MatrixLibrary(data);
        }
        
        private string MatrixToString(MatrixLibrary.MatrixLibrary matrixLibrary)
        {
            var result = "";
            for (int i = 0; i < matrixLibrary.Rows; i++)
            {
                for (int j = 0; j < matrixLibrary.Columns; j++)
                {
                    result += $"{matrixLibrary[i, j]:F2}";
                    if (j < matrixLibrary.Columns - 1) result += "\t";
                }
                if (i < matrixLibrary.Rows - 1) result += "\n";
            }
            return result;
        }
        
        private void UpdateStatus(string message, UIColor color)
        {
            statusLabel.Text = message;
            statusLabel.TextColor = color;
        }
        
        private void ShowError(string message)
        {
            resultTextView.Text = $"Error: {message}";
            UpdateStatus($"✗ {message}", UIColor.Red);
        }
    }
}