using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmpManagement.Migrations
{
    /// <inheritdoc />
    public partial class dept_feild_changed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Deartment",
                table: "Employees",
                newName: "Department");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Department",
                table: "Employees",
                newName: "Deartment");
        }
    }
}
