namespace GraphQL.Models;

public sealed class DiceRoll
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

    public int NumberOfDice { get; init; }

    public int Sides { get; init; }

    public IReadOnlyList<int> Results { get; init; } = [];

    public int Sum => Results.Sum();

    public double Average => Results.Count == 0 ? 0 : Results.Average();
}
