using GraphQL.Models;
using GraphQL.Services;

namespace GraphQL.GraphQL.Queries;

public sealed class DiceQueries
{
    public DiceRollResult RollDice([Service] DiceService diceService, int numberOfDice = 1, int sides = 6)
    {
        return diceService.Roll(numberOfDice, sides);
    }

    public Task<IReadOnlyList<DiceRoll>> RollHistory([Service] DiceService diceService, int? minimumSum = null)
    {
        return diceService.GetHistoryAsync(minimumSum);
    }
}
