using System;
using System.Collections.Generic;

namespace WindowsFormsApp2.Auth
{
    public static class PermissionChecker
    {
        private static readonly HashSet<string> validPermissions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "view_partners","add_partner","edit_partner","delete_partner",
            "view_sales","add_sale","edit_sale",
            "view_products","view_reports","view_materials_calculator",
            "view_own_data","view_own_orders","view_own_sales",
            "view_orders","view_materials","view_supplier_orders"
        };

        public static bool HasPermission(string role, string permission)
        {
            if (string.IsNullOrWhiteSpace(role) || string.IsNullOrWhiteSpace(permission))
                return false;

            if (!validPermissions.Contains(permission))
                return false;

            switch (role.Trim().ToLowerInvariant())
            {
                case "admin":
                    return true; // полный доступ
                case "manager":
                    // менеджер: только просмотр избранных разделов
                    return permission.Equals("view_products", StringComparison.OrdinalIgnoreCase)
                           || permission.Equals("view_materials_calculator", StringComparison.OrdinalIgnoreCase)
                           || permission.Equals("view_orders", StringComparison.OrdinalIgnoreCase)
                           || permission.Equals("view_partners", StringComparison.OrdinalIgnoreCase)
                           || permission.Equals("view_materials", StringComparison.OrdinalIgnoreCase);
                case "partner":
                    return permission.Equals("view_own_data", StringComparison.OrdinalIgnoreCase)
                           || permission.Equals("view_own_orders", StringComparison.OrdinalIgnoreCase)
                           || permission.Equals("view_own_sales", StringComparison.OrdinalIgnoreCase);
                case "supplier":
                    return permission.Equals("view_supplier_orders", StringComparison.OrdinalIgnoreCase);
                default:
                    return false;
            }
        }
    }
}


