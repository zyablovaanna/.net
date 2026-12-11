namespace Recipes.BL.Helpers;

/// <summary>Возвращает имена значений enum — для списков категорий в фильтрах</summary>
public static class EnumHelper
{
    public static IEnumerable<string> GetNames<T>() where T : struct, Enum
        => Enum.GetValues<T>().Select(x => x.ToString());
}