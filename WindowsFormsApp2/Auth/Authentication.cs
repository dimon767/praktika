using System;
using System.Collections.Generic;

namespace WindowsFormsApp2.Auth
{
    public static class Authentication
    {
        public static string GetRoleDisplayName(string role)
        {
            if (string.IsNullOrWhiteSpace(role)) return "Неизвестная роль";
            switch (role.Trim().ToLowerInvariant())
            {
                case "admin": return "Администратор";
                case "manager": return "Менеджер";
                case "supplier": return "Поставщик";
                case "partner": return "Партнер";
                default: return "Неизвестная роль";
            }
        }
    }
}


