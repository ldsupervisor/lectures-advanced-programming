using GraphQL.Models;
using GraphQL.Services;

namespace GraphQL.GraphQL.Mutations;

public sealed class DiceMutations
{
    public Task<DiceRoll> SaveRoll(
        [Service] DiceService diceService,
        int numberOfDice = 1,
        int sides = 6)
    {
        return diceService.SaveRollAsync(numberOfDice, sides);
    }
}
