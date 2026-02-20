using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace VectorSolverDemo;

public class Solver
{
    private readonly List<Vector> _vectors;

    public Solver()
    {
        _vectors = new List<Vector>();
    }

    public int Count => _vectors.Count;

    public void AddVector(Vector vector)
    {
        if (vector == null)
            throw new ArgumentNullException(nameof(vector), "Вектор не может быть null.");

        _vectors.Add(vector);
    }

    public Vector CalculateMedium()
    {
        if (_vectors.Count == 0)
            throw new InvalidOperationException("Невозможно вычислить среднее для пустой коллекции.");

        int dimension = _vectors[0].Dimension;

        if (_vectors.Any(v => v.Dimension != dimension))
            throw new InvalidOperationException("Все векторы должны иметь одинаковую размерность для вычисления среднего.");

        double[] meanCoordinates = new double[dimension];

        foreach (var vector in _vectors)
        {
            for (int i = 0; i < dimension; i++)
                meanCoordinates[i] += vector[i];
        }

        for (int i = 0; i < dimension; i++)
            meanCoordinates[i] /= _vectors.Count;

        return new Vector(meanCoordinates);
    }

    public Vector FindNearest(Vector target)
    {
        if (target == null)
            throw new ArgumentNullException(nameof(target), "Целевой вектор не может быть null.");

        if (_vectors.Count == 0)
            throw new InvalidOperationException("Коллекция векторов пуста.");

        if (_vectors.Any(v => v.Dimension != target.Dimension))
            throw new InvalidOperationException("Все векторы должны иметь ту же размерность, что и целевой вектор.");

        Vector nearest = _vectors[0];
        double minDistance = target.DistanceTo(nearest);

        for (int i = 1; i < _vectors.Count; i++)
        {
            double distance = target.DistanceTo(_vectors[i]);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearest = _vectors[i];
            }
        }

        return nearest;
    }

    public Vector FindFarthest(Vector target)
    {
        if (target == null)
            throw new ArgumentNullException(nameof(target), "Целевой вектор не может быть null.");

        if (_vectors.Count == 0)
            throw new InvalidOperationException("Коллекция векторов пуста.");

        if (_vectors.Any(v => v.Dimension != target.Dimension))
            throw new InvalidOperationException("Все векторы должны иметь ту же размерность, что и целевой вектор.");

        Vector farthest = _vectors[0];
        double maxDistance = target.DistanceTo(farthest);

        for (int i = 1; i < _vectors.Count; i++)
        {
            double distance = target.DistanceTo(_vectors[i]);
            if (distance > maxDistance)
            {
                maxDistance = distance;
                farthest = _vectors[i];
            }
        }

        return farthest;
    }

    public void NormalizeAll()
    {
        for (int i = 0; i < _vectors.Count; i++)
        {
            _vectors[i] = _vectors[i].Normalize();
        }
    }

    public IReadOnlyList<Vector> GetVectors() => _vectors.AsReadOnly();
}
