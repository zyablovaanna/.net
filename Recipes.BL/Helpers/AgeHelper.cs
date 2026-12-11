namespace Recipes.BL.Helpers;

/// <summary>Считает полных лет из даты рождения</summary>
public static class AgeHelper
{
    public static int GetAge(DateTime birthday)
    {
        var age = DateTime.Today.Year - birthday.Year;
        if (birthday.Date > DateTime.Today.AddYears(-age)) age--;
        return age;
    }
}