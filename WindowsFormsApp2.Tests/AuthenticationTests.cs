using Microsoft.VisualStudio.TestTools.UnitTesting;
using WindowsFormsApp2.Auth;

namespace WindowsFormsApp2.Tests
{
    [TestClass]
    public class AuthenticationTests
    {
        [TestMethod]
        public void P1_AdminRoleHasAllPermissions()
        {
            string role = "admin";
            string[] perms = new[]
            {
                "view_partners","add_partner","edit_partner","delete_partner",
                "view_sales","add_sale","edit_sale","view_products","view_reports",
                "view_materials_calculator","view_own_data","view_own_orders","view_own_sales",
                "view_orders","view_materials","view_supplier_orders"
            };
            foreach (var p in perms)
            {
                Assert.IsTrue(PermissionChecker.HasPermission(role, p), $"Admin should have '{p}'");
            }
        }

        [TestMethod]
        public void P2_PartnerHasOnlyOwnAccess()
        {
            string role = "partner";
            Assert.IsTrue(PermissionChecker.HasPermission(role, "view_own_data"));
            Assert.IsTrue(PermissionChecker.HasPermission(role, "view_own_orders"));
            Assert.IsTrue(PermissionChecker.HasPermission(role, "view_own_sales"));

            string[] adminOnly = new[]
            {
                "add_partner","edit_partner","delete_partner","view_sales","add_sale","edit_sale",
                "view_products","view_reports","view_materials_calculator","view_orders","view_materials","view_supplier_orders"
            };
            foreach (var p in adminOnly)
            {
                Assert.IsFalse(PermissionChecker.HasPermission(role, p), $"Partner must not have '{p}'");
            }
        }

        [TestMethod]
        public void P3_RoleDisplayNamesAreRussian()
        {
            Assert.AreEqual("Администратор", Authentication.GetRoleDisplayName("Admin"));
            Assert.AreEqual("Менеджер", Authentication.GetRoleDisplayName("Manager"));
            Assert.AreEqual("Поставщик", Authentication.GetRoleDisplayName("Supplier"));
            Assert.AreEqual("Партнер", Authentication.GetRoleDisplayName("Partner"));
        }

        [TestMethod]
        public void N1_UnauthorizedUserHasNoPermissions()
        {
            string role = null; // неавторизованный
            string[] perms = new[]
            {
                "view_partners","add_partner","edit_partner","delete_partner",
                "view_sales","add_sale","edit_sale","view_products","view_reports",
                "view_materials_calculator","view_own_data","view_own_orders","view_own_sales",
                "view_orders","view_materials","view_supplier_orders"
            };
            foreach (var p in perms)
            {
                Assert.IsFalse(PermissionChecker.HasPermission(role, p));
            }
        }

        [TestMethod]
        public void N2_InvalidPermissionsAlwaysFalseEvenForAdmin()
        {
            string role = "admin";
            string[] invalid = new[] { "invalid_permission", "", null, "admin_only", "super_user", "delete_everything", "view_all_data", "system_admin" };
            foreach (var p in invalid)
            {
                Assert.IsFalse(PermissionChecker.HasPermission(role, p));
            }
        }

        [TestMethod]
        public void N3_InvalidRoleReturnsUnknownAndNoAccess()
        {
            Assert.AreEqual("Неизвестная роль", Authentication.GetRoleDisplayName("999"));
            Assert.IsFalse(PermissionChecker.HasPermission("999", "view_partners"));
            Assert.IsFalse(PermissionChecker.HasPermission("999", "view_own_data"));
        }
    }
}


