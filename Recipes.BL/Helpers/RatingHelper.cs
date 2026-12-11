namespace Recipes.BL.Helpers;

/// <summary>Считает средний рейтинг; если оценок нет — 0</summary>
public static class RatingHelper
{
    public static double GetAverageRating(IEnumerable<int> ratings)
        => ratings.Any() ? Math.Round(ratings.Average(), 1) : 0;
}