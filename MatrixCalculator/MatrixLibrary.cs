using System;

namespace MatrixLibrary
{
    /// <summary>
    /// Класс для работы с плотными матрицами размером до 100x100
    /// </summary>
    public class MatrixLibrary
    {
        private readonly double[,] _data;
        
        /// <summary>
        /// Количество строк матрицы
        /// </summary>
        public int Rows { get; }
        
        /// <summary>
        /// Количество столбцов матрицы
        /// </summary>
        public int Columns { get; }
        
        /// <summary>
        /// Максимально допустимый размер матрицы
        /// </summary>
        public const int MaxSize = 100;

        /// <summary>
        /// Создает нулевую матрицу указанного размера
        /// </summary>
        /// <param name="rows">Количество строк</param>
        /// <param name="columns">Количество столбцов</param>
        /// <exception cref="ArgumentException">Если размеры превышают допустимые</exception>
        public MatrixLibrary(int rows, int columns)
        {
            if (rows <= 0 || rows > MaxSize)
                throw new ArgumentException($"Количество строк должно быть от 1 до {MaxSize}");
            if (columns <= 0 || columns > MaxSize)
                throw new ArgumentException($"Количество столбцов должно быть от 1 до {MaxSize}");
            
            Rows = rows;
            Columns = columns;
            _data = new double[rows, columns];
        }

        /// <summary>
        /// Создает матрицу из двумерного массива
        /// </summary>
        /// <param name="data">Исходные данные</param>
        public MatrixLibrary(double[,] data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));
                
            Rows = data.GetLength(0);
            Columns = data.GetLength(1);
            
            if (Rows > MaxSize || Columns > MaxSize)
                throw new ArgumentException($"Размер матрицы не должен превышать {MaxSize}x{MaxSize}");
            
            _data = (double[,])data.Clone();
        }

        /// <summary>
        /// Индексатор для доступа к элементам матрицы
        /// </summary>
        public double this[int row, int column]
        {
            get
            {
                ValidateIndices(row, column);
                return _data[row, column];
            }
            set
            {
                ValidateIndices(row, column);
                _data[row, column] = value;
            }
        }

        private void ValidateIndices(int row, int column)
        {
            if (row < 0 || row >= Rows)
                throw new IndexOutOfRangeException($"Индекс строки должен быть от 0 до {Rows - 1}");
            if (column < 0 || column >= Columns)
                throw new IndexOutOfRangeException($"Индекс столбца должен быть от 0 до {Columns - 1}");
        }

        /// <summary>
        /// Сложение двух матриц
        /// </summary>
        /// <param name="other">Вторая матрица</param>
        /// <returns>Новая матрица - результат сложения</returns>
        public MatrixLibrary Add(MatrixLibrary other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));
            
            if (Rows != other.Rows || Columns != other.Columns)
                throw new ArgumentException("Матрицы должны иметь одинаковые размеры");
            
            var result = new MatrixLibrary(Rows, Columns);
            
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Columns; j++)
                {
                    result[i, j] = this[i, j] + other[i, j];
                }
            }
            
            return result;
        }

        /// <summary>
        /// Вычитание двух матриц
        /// </summary>
        /// <param name="other">Вычитаемая матрица</param>
        /// <returns>Новая матрица - результат вычитания</returns>
        public MatrixLibrary Subtract(MatrixLibrary other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));
            
            if (Rows != other.Rows || Columns != other.Columns)
                throw new ArgumentException("Матрицы должны иметь одинаковые размеры");
            
            var result = new MatrixLibrary(Rows, Columns);
            
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Columns; j++)
                {
                    result[i, j] = this[i, j] - other[i, j];
                }
            }
            
            return result;
        }

        /// <summary>
        /// Умножение матрицы на скаляр
        /// </summary>
        /// <param name="scalar">Скалярный множитель</param>
        /// <returns>Новая матрица - результат умножения</returns>
        public MatrixLibrary MultiplyByScalar(double scalar)
        {
            var result = new MatrixLibrary(Rows, Columns);
            
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Columns; j++)
                {
                    result[i, j] = this[i, j] * scalar;
                }
            }
            
            return result;
        }

        /// <summary>
        /// Умножение матриц
        /// </summary>
        /// <param name="other">Вторая матрица</param>
        /// <returns>Новая матрица - результат умножения</returns>
        public MatrixLibrary Multiply(MatrixLibrary other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));
            
            if (Columns != other.Rows)
                throw new ArgumentException(
                    $"Количество столбцов первой матрицы ({Columns}) должно совпадать с количеством строк второй матрицы ({other.Rows})");
            
            var result = new MatrixLibrary(Rows, other.Columns);
            
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < other.Columns; j++)
                {
                    double sum = 0;
                    for (int k = 0; k < Columns; k++)
                    {
                        sum += this[i, k] * other[k, j];
                    }
                    result[i, j] = sum;
                }
            }
            
            return result;
        }

        /// <summary>
        /// Транспонирование матрицы
        /// </summary>
        /// <returns>Транспонированная матрица</returns>
        public MatrixLibrary Transpose()
        {
            var result = new MatrixLibrary(Columns, Rows);
            
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Columns; j++)
                {
                    result[j, i] = this[i, j];
                }
            }
            
            return result;
        }

        /// <summary>
        /// Вычисление следа матрицы (суммы элементов главной диагонали)
        /// </summary>
        /// <returns>След матрицы</returns>
        public double Trace()
        {
            if (Rows != Columns)
                throw new InvalidOperationException("След определен только для квадратных матриц");
            
            double trace = 0;
            for (int i = 0; i < Rows; i++)
            {
                trace += this[i, i];
            }
            
            return trace;
        }

        /// <summary>
        /// Вычисление определителя матрицы (для малых размеров)
        /// </summary>
        /// <returns>Определитель матрицы</returns>
        public double Determinant()
        {
            if (Rows != Columns)
                throw new InvalidOperationException("Определитель определен только для квадратных матриц");
            
            if (Rows > 10) // Рекурсивный метод подходит для небольших матриц
                throw new InvalidOperationException("Рекурсивный метод определителя рекомендуется использовать для матриц до 10x10");
            
            return CalculateDeterminant(_data, Rows);
        }

        /// <summary>
        /// Рекурсивное вычисление определителя методом разложения по первой строке
        /// </summary>
        private static double CalculateDeterminant(double[,] matrix, int n)
        {
            if (n == 1) return matrix[0, 0];
            if (n == 2) return matrix[0, 0] * matrix[1, 1] - matrix[0, 1] * matrix[1, 0];
            
            double det = 0;
            for (int j = 0; j < n; j++)
            {
                double[,] minor = GetMinor(matrix, 0, j, n);
                det += (j % 2 == 0 ? 1 : -1) * matrix[0, j] * CalculateDeterminant(minor, n - 1);
            }
            
            return det;
        }

        /// <summary>
        /// Получение минора матрицы
        /// </summary>
        private static double[,] GetMinor(double[,] matrix, int row, int col, int n)
        {
            double[,] minor = new double[n - 1, n - 1];
            
            for (int i = 0, mi = 0; i < n; i++)
            {
                if (i == row) continue;
                for (int j = 0, mj = 0; j < n; j++)
                {
                    if (j == col) continue;
                    minor[mi, mj] = matrix[i, j];
                    mj++;
                }
                mi++;
            }
            
            return minor;
        }

        /// <summary>
        /// Проверка, является ли матрица квадратной
        /// </summary>
        public bool IsSquare => Rows == Columns;

        /// <summary>
        /// Преобразование матрицы в строковое представление
        /// </summary>
        public override string ToString()
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < Rows; i++)
            {
                sb.Append("[");
                for (int j = 0; j < Columns; j++)
                {
                    sb.Append(this[i, j].ToString("F2"));
                    if (j < Columns - 1) sb.Append("\t");
                }
                sb.AppendLine("]");
            }
            return sb.ToString();
        }

        /// <summary>
        /// Создает единичную матрицу указанного размера
        /// </summary>
        /// <param name="size">Размер матрицы</param>
        /// <returns>Единичная матрица</returns>
        public static MatrixLibrary Identity(int size)
        {
            if (size <= 0 || size > MaxSize)
                throw new ArgumentException($"Размер должен быть от 1 до {MaxSize}");
            
            var result = new MatrixLibrary(size, size);
            for (int i = 0; i < size; i++)
            {
                result[i, i] = 1;
            }
            
            return result;
        }

        /// <summary>
        /// Создает нулевую матрицу указанного размера
        /// </summary>
        /// <param name="rows">Количество строк</param>
        /// <param name="columns">Количество столбцов</param>
        /// <returns>Нулевая матрица</returns>
        public static MatrixLibrary Zero(int rows, int columns)
        {
            return new MatrixLibrary(rows, columns);
        }

        /// <summary>
        /// Перегрузка оператора сложения
        /// </summary>
        public static MatrixLibrary operator +(MatrixLibrary a, MatrixLibrary b) => a.Add(b);

        /// <summary>
        /// Перегрузка оператора вычитания
        /// </summary>
        public static MatrixLibrary operator -(MatrixLibrary a, MatrixLibrary b) => a.Subtract(b);

        /// <summary>
        /// Перегрузка оператора умножения на скаляр
        /// </summary>
        public static MatrixLibrary operator *(MatrixLibrary a, double scalar) => a.MultiplyByScalar(scalar);

        /// <summary>
        /// Перегрузка оператора умножения на скаляр (справа)
        /// </summary>
        public static MatrixLibrary operator *(double scalar, MatrixLibrary a) => a.MultiplyByScalar(scalar);

        /// <summary>
        /// Перегрузка оператора умножения матриц
        /// </summary>
        public static MatrixLibrary operator *(MatrixLibrary a, MatrixLibrary b) => a.Multiply(b);
    }

    /// <summary>
    /// Дополнительные операции с матрицами
    /// </summary>
    public static class MatrixOperations
    {
        /// <summary>
        /// Проверка, является ли матрица симметричной
        /// </summary>
        public static bool IsSymmetric(MatrixLibrary matrixLibrary)
        {
            if (!matrixLibrary.IsSquare)
                return false;
            
            for (int i = 0; i < matrixLibrary.Rows; i++)
            {
                for (int j = i + 1; j < matrixLibrary.Columns; j++)
                {
                    if (Math.Abs(matrixLibrary[i, j] - matrixLibrary[j, i]) > 1e-10)
                        return false;
                }
            }
            
            return true;
        }

        /// <summary>
        /// Проверка, является ли матрица диагональной
        /// </summary>
        public static bool IsDiagonal(MatrixLibrary matrixLibrary)
        {
            if (!matrixLibrary.IsSquare)
                return false;
            
            for (int i = 0; i < matrixLibrary.Rows; i++)
            {
                for (int j = 0; j < matrixLibrary.Columns; j++)
                {
                    if (i != j && Math.Abs(matrixLibrary[i, j]) > 1e-10)
                        return false;
                }
            }
            
            return true;
        }

        /// <summary>
        /// Копирование матрицы
        /// </summary>
        public static MatrixLibrary Clone(MatrixLibrary matrixLibrary)
        {
            var result = new MatrixLibrary(matrixLibrary.Rows, matrixLibrary.Columns);
            for (int i = 0; i < matrixLibrary.Rows; i++)
            {
                for (int j = 0; j < matrixLibrary.Columns; j++)
                {
                    result[i, j] = matrixLibrary[i, j];
                }
            }
            return result;
        }
    }
}