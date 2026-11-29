namespace GraphQL.Models;

public sealed class DiceRollResult
{
    public IReadOnlyList<int> Results { get; init; } = [];

    public int Sum => Results.Sum();

    public int Minimum => Results.Count == 0 ? 0 : Results.Min();

    public int Maximum => Results.Count == 0 ? 0 : Results.Max();

    public double Average => Results.Count == 0 ? 0 : Results.Average();
}
