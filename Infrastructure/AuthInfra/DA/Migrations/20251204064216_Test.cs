using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DA.Migrations
{
    /// <inheritdoc />
    public partial class Test : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Credential",
                keyColumn: "Id",
                keyValue: "10bcc73c-e40a-4852-a81d-c18d654e8806",
                columns: new[] { "CreatedDate", "PasswordHash", "PasswordSalt", "UpdatedDate" },
                values: new object[] { new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901), "mIrBiX/+GrELTAoCSrJOXCySoGOOyeGwO13wYIzDDsM=", "7WucqVXrKXCD3jvVc1gq8A==", new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901) });

            migrationBuilder.UpdateData(
                table: "RefereshToken",
                keyColumn: "Id",
                keyValue: "f3df99c7-07fb-4b7f-89e5-89d86b84bd41",
                columns: new[] { "CreatedDate", "ExpiryDate", "UpdatedDate" },
                values: new object[] { new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901), new DateTime(2025, 12, 4, 8, 22, 14, 810, DateTimeKind.Utc).AddTicks(9111), new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: "55990663-2edc-4c10-b331-cd1c65e412e0",
                columns: new[] { "CreatedDate", "UpdatedDate" },
                values: new object[] { new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901), new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: "78f4b56a-3fa3-4067-b641-7adb0a7a2ca7",
                columns: new[] { "CreatedDate", "UpdatedDate" },
                values: new object[] { new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901), new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901) });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "IsActive", "IsArchived", "Name", "UpdatedBy", "UpdatedDate" },
                values: new object[,]
                {
                    { "66990663-2edc-4c10-b331-cd1c65e413e1", "72990663-2edc-4c10-b331-cd1c65e477e0", new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901), true, false, "Guard", "72990663-2edc-4c10-b331-cd1c65e477e0", new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901) },
                    { "77990663-2edc-4c10-b331-cd1c65e414e2", "72990663-2edc-4c10-b331-cd1c65e477e0", new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901), true, false, "Visitor", "72990663-2edc-4c10-b331-cd1c65e477e0", new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901) },
                    { "88990663-2edc-4c10-b331-cd1c65e415e3", "72990663-2edc-4c10-b331-cd1c65e477e0", new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901), true, false, "Admin", "72990663-2edc-4c10-b331-cd1c65e477e0", new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901) }
                });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "72990663-2edc-4c10-b331-cd1c65e477e0",
                columns: new[] { "CreatedDate", "Email", "Name", "UpdatedDate" },
                values: new object[] { new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901), "admin@oaken.com", "Oaken", new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901) });

            migrationBuilder.UpdateData(
                table: "userRoles",
                keyColumn: "Id",
                keyValue: "f3df99c7-07fb-4b7f-89e5-89d86b84bd4e",
                columns: new[] { "CreatedDate", "UpdatedDate" },
                values: new object[] { new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901), new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: "66990663-2edc-4c10-b331-cd1c65e413e1");

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: "77990663-2edc-4c10-b331-cd1c65e414e2");

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: "88990663-2edc-4c10-b331-cd1c65e415e3");

            migrationBuilder.UpdateData(
                table: "Credential",
                keyColumn: "Id",
                keyValue: "10bcc73c-e40a-4852-a81d-c18d654e8806",
                columns: new[] { "CreatedDate", "PasswordHash", "PasswordSalt", "UpdatedDate" },
                values: new object[] { new DateTime(2024, 12, 31, 10, 48, 25, 87, DateTimeKind.Utc).AddTicks(363), "ortzYNscsTm15rq35Rvb/fnA0Q+EGQq59G+am6ZVGdM=", "qVxlQ2C5BPAQNjopzd5Fqg==", new DateTime(2024, 12, 31, 10, 48, 25, 87, DateTimeKind.Utc).AddTicks(363) });

            migrationBuilder.UpdateData(
                table: "RefereshToken",
                keyColumn: "Id",
                keyValue: "f3df99c7-07fb-4b7f-89e5-89d86b84bd41",
                columns: new[] { "CreatedDate", "ExpiryDate", "UpdatedDate" },
                values: new object[] { new DateTime(2024, 12, 31, 10, 48, 25, 87, DateTimeKind.Utc).AddTicks(363), new DateTime(2024, 12, 31, 12, 28, 25, 98, DateTimeKind.Utc).AddTicks(9104), new DateTime(2024, 12, 31, 10, 48, 25, 87, DateTimeKind.Utc).AddTicks(363) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: "55990663-2edc-4c10-b331-cd1c65e412e0",
                columns: new[] { "CreatedDate", "UpdatedDate" },
                values: new object[] { new DateTime(2024, 12, 31, 10, 48, 25, 87, DateTimeKind.Utc).AddTicks(363), new DateTime(2024, 12, 31, 10, 48, 25, 87, DateTimeKind.Utc).AddTicks(363) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: "78f4b56a-3fa3-4067-b641-7adb0a7a2ca7",
                columns: new[] { "CreatedDate", "UpdatedDate" },
                values: new object[] { new DateTime(2024, 12, 31, 10, 48, 25, 87, DateTimeKind.Utc).AddTicks(363), new DateTime(2024, 12, 31, 10, 48, 25, 87, DateTimeKind.Utc).AddTicks(363) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "72990663-2edc-4c10-b331-cd1c65e477e0",
                columns: new[] { "CreatedDate", "Email", "Name", "UpdatedDate" },
                values: new object[] { new DateTime(2024, 12, 31, 10, 48, 25, 87, DateTimeKind.Utc).AddTicks(363), "ageek@ageek.com", "ageek", new DateTime(2024, 12, 31, 10, 48, 25, 87, DateTimeKind.Utc).AddTicks(363) });

            migrationBuilder.UpdateData(
                table: "userRoles",
                keyColumn: "Id",
                keyValue: "f3df99c7-07fb-4b7f-89e5-89d86b84bd4e",
                columns: new[] { "CreatedDate", "UpdatedDate" },
                values: new object[] { new DateTime(2024, 12, 31, 10, 48, 25, 87, DateTimeKind.Utc).AddTicks(363), new DateTime(2024, 12, 31, 10, 48, 25, 87, DateTimeKind.Utc).AddTicks(363) });
        }
    }
}
