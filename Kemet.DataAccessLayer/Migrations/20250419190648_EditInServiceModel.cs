using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kemet.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class EditInServiceModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Services_AspNetUsers_ApprovedById",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_Services_ApprovedById",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "ApprovedById",
                table: "Services");

            migrationBuilder.AddColumn<string>(
                name: "RejectReason",
                table: "Services",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RejectReason",
                table: "Services");

            migrationBuilder.AddColumn<string>(
                name: "ApprovedById",
                table: "Services",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Services_ApprovedById",
                table: "Services",
                column: "ApprovedById");

            migrationBuilder.AddForeignKey(
                name: "FK_Services_AspNetUsers_ApprovedById",
                table: "Services",
                column: "ApprovedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
