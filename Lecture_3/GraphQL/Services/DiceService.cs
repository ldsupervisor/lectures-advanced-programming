using System.Text.Json;
using GraphQL.Models;
using StackExchange.Redis;

namespace GraphQL.Services;

public sealed class DiceService
{
    private const string HistoryKey = "dice:history";
    private readonly IDatabase database;

    public DiceService(IConnectionMultiplexer redis)
    {
        database = redis.GetDatabase();
    }

    public DiceRollResult Roll(int numberOfDice, int sides)
    {
        Validate(numberOfDice, sides);

        var results = Enumerable
            .Range(0, numberOfDice)
            .Select(_ => Random.Shared.Next(1, sides + 1))
            .ToArray();

        return new DiceRollResult
        {
            Results = results
        };
    }

    public async Task<DiceRoll> SaveRollAsync(int numberOfDice, int sides)
    {
        var result = Roll(numberOfDice, sides);
        var roll = new DiceRoll
        {
            NumberOfDice = numberOfDice,
            Sides = sides,
            Results = result.Results
        };

        var serializedRoll = JsonSerializer.Serialize(roll);
        await database.ListRightPushAsync(HistoryKey, serializedRoll);

        return roll;
    }

    public async Task<IReadOnlyList<DiceRoll>> GetHistoryAsync(int? minimumSum = null)
    {
        var entries = await database.ListRangeAsync(HistoryKey);
        var rolls = entries
            .Select(entry => JsonSerializer.Deserialize<DiceRoll>(entry.ToString()))
            .Where(roll => roll is not null)
            .Cast<DiceRoll>();

        if (minimumSum.HasValue)
        {
            rolls = rolls.Where(roll => roll.Sum >= minimumSum.Value);
        }

        return rolls.ToArray();
    }

    private static void Validate(int numberOfDice, int sides)
    {
        if (numberOfDice < 1 || numberOfDice > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(numberOfDice),
                "The number of dice must be between 1 and 100.");
        }

        if (sides < 2 || sides > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(sides), "The number of sides must be between 2 and 100.");
        }
    }
}
