namespace AlincaSoftApi.Helpers;

public static class ExceptionMessages
{
    public static string ObjectNotFound(string objectName) => $"{objectName} tapılmadı.";

    public static string DuplicateFound(string objectName, string property, object value) =>
        $"{objectName} artıq mövcuddur. {property}: {value}";
}
