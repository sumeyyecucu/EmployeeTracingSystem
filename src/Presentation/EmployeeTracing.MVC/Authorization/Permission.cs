namespace EmployeeTracing.MVC.Authorization;

public class Permission
{
    public static class Inventory
    {
        public const string Create = "inventory.items.create";
        public const string Read   = "inventory.items.read";
        public const string Delete = "inventory.items.delete";
    }
}