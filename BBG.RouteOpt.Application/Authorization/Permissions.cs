namespace BBG.RouteOpt.Application.Authorization;

/// <summary>
/// RouteOpt merkezi yetki (permission) sabitleri.
/// </summary>
public static class Permissions
{
    public static class Dashboard
    {
        public const string View = "dashboard.view";
    }

    public static class Warehouses
    {
        public const string View = "warehouses.view";
        public const string Create = "warehouses.create";
        public const string Edit = "warehouses.edit";
        public const string Delete = "warehouses.delete";
    }

    public static class WarehouseLayouts
    {
        public const string View = "warehouseLayouts.view";
        public const string Manage = "warehouseLayouts.manage";
    }

    public static class Products
    {
        public const string View = "products.view";
        public const string Create = "products.create";
        public const string Edit = "products.edit";
        public const string Delete = "products.delete";
    }

    public static class PickingLocations
    {
        public const string View = "pickingLocations.view";
        public const string Manage = "pickingLocations.manage";
    }

    public static class Orders
    {
        public const string View = "orders.view";
        public const string Create = "orders.create";
        public const string Edit = "orders.edit";
        public const string Cancel = "orders.cancel";
    }

    public static class Optimizations
    {
        public const string View = "optimizations.view";
        public const string Execute = "optimizations.execute";
    }

    public static class Experiments
    {
        public const string View = "experiments.view";
        public const string Manage = "experiments.manage";
        public const string Execute = "experiments.execute";
    }

    public static class Picking
    {
        public const string View = "picking.view";
        public const string Start = "picking.start";
        public const string Complete = "picking.complete";
    }

    public static class Users
    {
        public const string View = "users.view";
        public const string Create = "users.create";
        public const string Edit = "users.edit";
        public const string Deactivate = "users.deactivate";
    }

    public static class Roles
    {
        public const string View = "roles.view";
        public const string Manage = "roles.manage";
        public const string PermissionsManage = "roles.permissions.manage";
    }

    /// <summary>
    /// Sistemde tanımlı tüm yetki anahtarlarını barındıran salt okunur koleksiyon.
    /// </summary>
    public static readonly IReadOnlyList<string> All = new[]
    {
        Dashboard.View,

        Warehouses.View,
        Warehouses.Create,
        Warehouses.Edit,
        Warehouses.Delete,

        WarehouseLayouts.View,
        WarehouseLayouts.Manage,

        Products.View,
        Products.Create,
        Products.Edit,
        Products.Delete,

        PickingLocations.View,
        PickingLocations.Manage,

        Orders.View,
        Orders.Create,
        Orders.Edit,
        Orders.Cancel,

        Optimizations.View,
        Optimizations.Execute,

        Experiments.View,
        Experiments.Manage,
        Experiments.Execute,

        Picking.View,
        Picking.Start,
        Picking.Complete,

        Users.View,
        Users.Create,
        Users.Edit,
        Users.Deactivate,

        Roles.View,
        Roles.Manage,
        Roles.PermissionsManage
    };
}
