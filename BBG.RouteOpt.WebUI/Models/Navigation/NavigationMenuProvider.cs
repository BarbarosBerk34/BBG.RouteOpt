using BBG.RouteOpt.Application.Authorization;

namespace BBG.RouteOpt.WebUI.Models.Navigation;

/// <summary>
/// RouteOpt sidebar menü yapısını merkezi olarak tanımlayan sağlayıcı.
/// Menü tanımları Permissions sabitleri ile eşleştirilmiştir.
/// </summary>
public static class NavigationMenuProvider
{
    public static List<MenuGroupViewModel> GetSidebarMenu()
    {
        return new List<MenuGroupViewModel>
        {
            new MenuGroupViewModel
            {
                Header = "Dashboard",
                Items = new List<MenuItemViewModel>
                {
                    new MenuItemViewModel
                    {
                        Title = "Genel Bakış",
                        Controller = "Home",
                        Action = "Index",
                        Icon = "monitor",
                        RequiredPermission = Permissions.Dashboard.View
                    }
                }
            },
            new MenuGroupViewModel
            {
                Header = "Depo & Ürün Yönetimi",
                Items = new List<MenuItemViewModel>
                {
                    new MenuItemViewModel
                    {
                        Title = "Depo Yönetimi",
                        Icon = "box",
                        Children = new List<MenuItemViewModel>
                        {
                            new MenuItemViewModel
                            {
                                Title = "Depolar",
                                Controller = "Warehouses",
                                Action = "Index",
                                RequiredPermission = Permissions.Warehouses.View
                            },
                            new MenuItemViewModel
                            {
                                Title = "Depo Yerleşimleri",
                                Controller = "WarehouseLayouts",
                                Action = "Index",
                                RequiredPermission = Permissions.WarehouseLayouts.View
                            }
                        }
                    },
                    new MenuItemViewModel
                    {
                        Title = "Ürün Yönetimi",
                        Icon = "package",
                        Children = new List<MenuItemViewModel>
                        {
                            new MenuItemViewModel
                            {
                                Title = "Ürünler",
                                Controller = "Products",
                                Action = "Index",
                                RequiredPermission = Permissions.Products.View
                            },
                            new MenuItemViewModel
                            {
                                Title = "Toplama Noktaları",
                                Controller = "PickingLocations",
                                Action = "Index",
                                RequiredPermission = Permissions.PickingLocations.View
                            }
                        }
                    }
                }
            },
            new MenuGroupViewModel
            {
                Header = "Sipariş & Operasyon",
                Items = new List<MenuItemViewModel>
                {
                    new MenuItemViewModel
                    {
                        Title = "Sipariş Yönetimi",
                        Icon = "shopping-cart",
                        Children = new List<MenuItemViewModel>
                        {
                            new MenuItemViewModel
                            {
                                Title = "Siparişler",
                                Controller = "Home",
                                Action = "ComingSoon",
                                RouteValues = new { page = "Siparişler", module = "Sipariş Yönetimi" },
                                RequiredPermission = Permissions.Orders.View
                            }
                        }
                    },
                    new MenuItemViewModel
                    {
                        Title = "Toplama İşlemleri",
                        Icon = "truck",
                        Children = new List<MenuItemViewModel>
                        {
                            new MenuItemViewModel
                            {
                                Title = "Toplama Rotaları",
                                Controller = "Home",
                                Action = "ComingSoon",
                                RouteValues = new { page = "Toplama Rotaları", module = "Toplama İşlemleri" },
                                RequiredPermission = Permissions.Picking.View
                            }
                        }
                    }
                }
            },
            new MenuGroupViewModel
            {
                Header = "Optimizasyon & Araştırma",
                Items = new List<MenuItemViewModel>
                {
                    new MenuItemViewModel
                    {
                        Title = "Rota Optimizasyonu",
                        Icon = "shuffle",
                        Children = new List<MenuItemViewModel>
                        {
                            new MenuItemViewModel
                            {
                                Title = "Optimizasyon Çalışmaları",
                                Controller = "Home",
                                Action = "ComingSoon",
                                RouteValues = new { page = "Optimizasyon Çalışmaları", module = "Rota Optimizasyonu" },
                                RequiredPermission = Permissions.Optimizations.View
                            },
                            new MenuItemViewModel
                            {
                                Title = "Optimizasyon Sonuçları",
                                Controller = "Home",
                                Action = "ComingSoon",
                                RouteValues = new { page = "Optimizasyon Sonuçları", module = "Rota Optimizasyonu" },
                                RequiredPermission = Permissions.Optimizations.View
                            }
                        }
                    },
                    new MenuItemViewModel
                    {
                        Title = "Deney Yönetimi",
                        Icon = "sliders",
                        Children = new List<MenuItemViewModel>
                        {
                            new MenuItemViewModel
                            {
                                Title = "Deney Senaryoları",
                                Controller = "Home",
                                Action = "ComingSoon",
                                RouteValues = new { page = "Deney Senaryoları", module = "Deney Yönetimi" },
                                RequiredPermission = Permissions.Experiments.View
                            },
                            new MenuItemViewModel
                            {
                                Title = "Deney Sonuçları",
                                Controller = "Home",
                                Action = "ComingSoon",
                                RouteValues = new { page = "Deney Sonuçları", module = "Deney Yönetimi" },
                                RequiredPermission = Permissions.Experiments.View
                            }
                        }
                    }
                }
            },
            new MenuGroupViewModel
            {
                Header = "Sistem Yönetimi",
                Items = new List<MenuItemViewModel>
                {
                    new MenuItemViewModel
                    {
                        Title = "Sistem Yönetimi",
                        Icon = "settings",
                        Children = new List<MenuItemViewModel>
                        {
                            new MenuItemViewModel
                            {
                                Title = "Kullanıcılar",
                                Controller = "Users",
                                Action = "Index",
                                RequiredPermission = Permissions.Users.View
                            },
                            new MenuItemViewModel
                            {
                                Title = "Roller",
                                Controller = "Roles",
                                Action = "Index",
                                RequiredPermission = Permissions.Roles.View
                            }
                        }
                    }
                }
            }
        };
    }
}
