using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DA.Migrations
{
    /// <inheritdoc />
    public partial class AddIsPasswordChangedRequired : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsPasswordChangedRequired",
                table: "Users",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Credential",
                keyColumn: "Id",
                keyValue: "10bcc73c-e40a-4852-a81d-c18d654e8806",
                columns: new[] { "CreatedDate", "PasswordHash", "PasswordSalt", "UpdatedDate" },
                values: new object[] { new DateTime(2025, 12, 12, 14, 22, 46, 982, DateTimeKind.Utc).AddTicks(3755), "6RgNQ+fGr2ikE+4+F4Xn9ktM42r5sU03s1uoAYOm6t4=", "Su1MC4NOMI/096KxENxM3w==", new DateTime(2025, 12, 12, 14, 22, 46, 982, DateTimeKind.Utc).AddTicks(3755) });

            migrationBuilder.UpdateData(
                table: "RefereshToken",
                keyColumn: "Id",
                keyValue: "f3df99c7-07fb-4b7f-89e5-89d86b84bd41",
                columns: new[] { "CreatedDate", "ExpiryDate", "UpdatedDate" },
                values: new object[] { new DateTime(2025, 12, 12, 14, 22, 46, 982, DateTimeKind.Utc).AddTicks(3755), new DateTime(2025, 12, 12, 16, 2, 46, 987, DateTimeKind.Utc).AddTicks(7008), new DateTime(2025, 12, 12, 14, 22, 46, 982, DateTimeKind.Utc).AddTicks(3755) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: "55990663-2edc-4c10-b331-cd1c65e412e0",
                columns: new[] { "CreatedDate", "UpdatedDate" },
                values: new object[] { new DateTime(2025, 12, 12, 14, 22, 46, 982, DateTimeKind.Utc).AddTicks(3755), new DateTime(2025, 12, 12, 14, 22, 46, 982, DateTimeKind.Utc).AddTicks(3755) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: "66990663-2edc-4c10-b331-cd1c65e413e1",
                columns: new[] { "CreatedDate", "UpdatedDate" },
                values: new object[] { new DateTime(2025, 12, 12, 14, 22, 46, 982, DateTimeKind.Utc).AddTicks(3755), new DateTime(2025, 12, 12, 14, 22, 46, 982, DateTimeKind.Utc).AddTicks(3755) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: "77990663-2edc-4c10-b331-cd1c65e414e2",
                columns: new[] { "CreatedDate", "UpdatedDate" },
                values: new object[] { new DateTime(2025, 12, 12, 14, 22, 46, 982, DateTimeKind.Utc).AddTicks(3755), new DateTime(2025, 12, 12, 14, 22, 46, 982, DateTimeKind.Utc).AddTicks(3755) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: "78f4b56a-3fa3-4067-b641-7adb0a7a2ca7",
                columns: new[] { "CreatedDate", "UpdatedDate" },
                values: new object[] { new DateTime(2025, 12, 12, 14, 22, 46, 982, DateTimeKind.Utc).AddTicks(3755), new DateTime(2025, 12, 12, 14, 22, 46, 982, DateTimeKind.Utc).AddTicks(3755) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: "88990663-2edc-4c10-b331-cd1c65e415e3",
                columns: new[] { "CreatedDate", "UpdatedDate" },
                values: new object[] { new DateTime(2025, 12, 12, 14, 22, 46, 982, DateTimeKind.Utc).AddTicks(3755), new DateTime(2025, 12, 12, 14, 22, 46, 982, DateTimeKind.Utc).AddTicks(3755) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "72990663-2edc-4c10-b331-cd1c65e477e0",
                columns: new[] { "CreatedDate", "IsPasswordChangedRequired", "UpdatedDate" },
                values: new object[] { new DateTime(2025, 12, 12, 14, 22, 46, 982, DateTimeKind.Utc).AddTicks(3755), false, new DateTime(2025, 12, 12, 14, 22, 46, 982, DateTimeKind.Utc).AddTicks(3755) });

            migrationBuilder.UpdateData(
                table: "userRoles",
                keyColumn: "Id",
                keyValue: "f3df99c7-07fb-4b7f-89e5-89d86b84bd4e",
                columns: new[] { "CreatedDate", "UpdatedDate" },
                values: new object[] { new DateTime(2025, 12, 12, 14, 22, 46, 982, DateTimeKind.Utc).AddTicks(3755), new DateTime(2025, 12, 12, 14, 22, 46, 982, DateTimeKind.Utc).AddTicks(3755) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPasswordChangedRequired",
                table: "Users");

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
                keyValue: "66990663-2edc-4c10-b331-cd1c65e413e1",
                columns: new[] { "CreatedDate", "UpdatedDate" },
                values: new object[] { new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901), new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: "77990663-2edc-4c10-b331-cd1c65e414e2",
                columns: new[] { "CreatedDate", "UpdatedDate" },
                values: new object[] { new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901), new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: "78f4b56a-3fa3-4067-b641-7adb0a7a2ca7",
                columns: new[] { "CreatedDate", "UpdatedDate" },
                values: new object[] { new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901), new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: "88990663-2edc-4c10-b331-cd1c65e415e3",
                columns: new[] { "CreatedDate", "UpdatedDate" },
                values: new object[] { new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901), new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "72990663-2edc-4c10-b331-cd1c65e477e0",
                columns: new[] { "CreatedDate", "UpdatedDate" },
                values: new object[] { new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901), new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901) });

            migrationBuilder.UpdateData(
                table: "userRoles",
                keyColumn: "Id",
                keyValue: "f3df99c7-07fb-4b7f-89e5-89d86b84bd4e",
                columns: new[] { "CreatedDate", "UpdatedDate" },
                values: new object[] { new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901), new DateTime(2025, 12, 4, 6, 42, 14, 804, DateTimeKind.Utc).AddTicks(2901) });
        }
    }
}
