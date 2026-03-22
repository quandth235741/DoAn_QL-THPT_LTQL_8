using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyDiemTHPT.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "vw_DiemTrungBinhMon",
                columns: table => new
                {
                    HocSinhID = table.Column<int>(type: "int", nullable: false),
                    MonHocID = table.Column<int>(type: "int", nullable: false),
                    HocKyID = table.Column<int>(type: "int", nullable: false),
                    NamHocID = table.Column<int>(type: "int", nullable: false),
                    MaHocSinh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenHocSinh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenMon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenHocKy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenNamHoc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiemTrungBinh = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vw_DiemTrungBinhMon", x => new { x.HocSinhID, x.MonHocID, x.HocKyID, x.NamHocID });
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "vw_DiemTrungBinhMon");
        }
    }
}
