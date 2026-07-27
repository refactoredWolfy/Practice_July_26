using System;
using System.Collections.Generic;

// --------------------
// Exercise 1: Movie
// --------------------

public class Movie
{
    private readonly string _title;

    public string Title => _title;

    public Movie(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException(
                "The title must not be null, empty, or whitespace.",
                nameof(title));
        }

        _title = title;
    }

    public void Display()
    {
        Console.WriteLine($"Movie: {Title}");
    }
}

// --------------------
// Exercise 2: Shapes
// --------------------

public interface IShape
{
    void Draw();
}

public class Circle : IShape
{
    public void Draw()
    {
        Console.WriteLine("I am drawing a circle.");
    }
}

public class Rectangle : IShape
{
    public void Draw()
    {
        Console.WriteLine("I am drawing a rectangle.");
    }
}

// --------------------
// Exercise 3: Events
// --------------------

public class ScoreChangedEventArgs : EventArgs
{
    public int OldScore { get; }
    public int NewScore { get; }

    public ScoreChangedEventArgs(int oldScore, int newScore)
    {
        OldScore = oldScore;
        NewScore = newScore;
    }
}

public class GameScore
{
    private int _score;

    public event EventHandler<ScoreChangedEventArgs>? ScoreChanged;

    public GameScore(int initialScore)
    {
        if (initialScore < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(initialScore),
                "The initial score must not be negative.");
        }

        _score = initialScore;
    }

    public void AddPoints(int points)
    {
        if (points <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(points),
                "The number of points must be greater than zero.");
        }

        int oldScore = _score;
        _score += points;

        ScoreChanged?.Invoke(
            this,
            new ScoreChangedEventArgs(oldScore, _score));
    }
}

public class Program
{
    public static void Main()
    {
        // --------------------
        // Exercise 1
        // --------------------

        Movie inception = new Movie("Inception");
        inception.Display();

        // --------------------
        // Exercise 2
        // --------------------

        List<IShape> shapes = new List<IShape>
        {
            new Circle(),
            new Rectangle()
        };

        foreach (IShape shape in shapes)
        {
            shape.Draw();
        }

        // --------------------
        // Exercise 3
        // --------------------

        GameScore gameScore = new GameScore(100);

        gameScore.ScoreChanged += (sender, e) =>
        {
            Console.WriteLine(
                $"Score changed from {e.OldScore} to {e.NewScore}.");
        };

        gameScore.AddPoints(100);
    }
}