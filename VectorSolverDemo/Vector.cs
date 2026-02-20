using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VectorSolverDemo;

public class Vector
{
    private readonly double[] _coordinates;

    public Vector(double[] coordinates)
    {
        if (coordinates == null || coordinates.Length == 0)
        {
            throw new ArgumentException("Координаты вектора не могут быть пустыми");
        }

        _coordinates = new double[coordinates.Length];
        Array.Copy(coordinates, _coordinates, coordinates.Length);
    }
    public int Dimension => _coordinates.Length;

    public double this[int index] => _coordinates[index]; // получение числа в векторе

    public double Magnitude => Math.Sqrt(_coordinates.Sum(c => c * c)); // длина вектора

    public double DotProduct(Vector other)
    {
        if (other == null)
            throw new ArgumentNullException(nameof(other), "Вектор не может быть null.");

        if (Dimension != other.Dimension)
            throw new ArgumentException("Размерности векторов должны совпадать для скалярного произведения.");

        double result = 0;
        for (int i = 0; i < Dimension; i++)
            result += _coordinates[i] * other[i];

        return result;
    }

    public double DistanceTo(Vector other)
    {
        if (other == null)
            throw new ArgumentNullException(nameof(other), "Вектор не может быть null.");

        if (Dimension != other.Dimension)
            throw new ArgumentException("Размерности векторов должны совпадать для вычисления расстояния.");

        double sum = 0;
        for (int i = 0; i < Dimension; i++)
        {
            double diff = _coordinates[i] - other[i];
            sum += diff * diff;
        }

        return Math.Sqrt(sum);
    }

    public Vector Normalize()
    {
        double magnitude = Magnitude;

        if (magnitude < double.Epsilon)
            throw new InvalidOperationException("Невозможно нормализовать нулевой вектор.");

        double[] normalized = new double[Dimension];
        for (int i = 0; i < Dimension; i++)
            normalized[i] = _coordinates[i] / magnitude;

        return new Vector(normalized);
    }

    public static Vector GenerateRandom(int dimension, double minValue = -10.0, double maxValue = 10.0)
    {
        if (dimension <= 0)
            throw new ArgumentException("Размерность должна быть положительным числом.", nameof(dimension));

        Random random = new Random();
        double[] coordinates = new double[dimension];

        for (int i = 0; i < dimension; i++)
            coordinates[i] = random.NextDouble() * (maxValue - minValue) + minValue;

        return new Vector(coordinates);
    }

    public static Vector operator +(Vector a, Vector b)
    {
        if (a == null || b == null)
            throw new ArgumentNullException("Векторы не могут быть null.");

        if (a.Dimension != b.Dimension)
            throw new ArgumentException("Размерности векторов должны совпадать для сложения.");

        double[] result = new double[a.Dimension];
        for (int i = 0; i < a.Dimension; i++)
            result[i] = a[i] + b[i];

        return new Vector(result);
    }

    public static Vector operator -(Vector a, Vector b)
    {
        if (a == null || b == null)
            throw new ArgumentNullException("Векторы не могут быть null.");

        if (a.Dimension != b.Dimension)
            throw new ArgumentException("Размерности векторов должны совпадать для вычитания.");

        double[] result = new double[a.Dimension];
        for (int i = 0; i < a.Dimension; i++)
            result[i] = a[i] - b[i];

        return new Vector(result);
    }

    public static Vector operator *(Vector vector, double scalar)
    {
        if (vector == null)
            throw new ArgumentNullException(nameof(vector), "Вектор не может быть null.");

        double[] result = new double[vector.Dimension];
        for (int i = 0; i < vector.Dimension; i++)
            result[i] = vector[i] * scalar;

        return new Vector(result);
    }

    public static Vector operator *(double scalar, Vector vector) => vector * scalar;

    public override string ToString()
    {
        return $"({string.Join(", ", _coordinates)})";
    }
}
