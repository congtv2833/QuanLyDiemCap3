using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QLDiem.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenLuyenChoPhepTrong : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "XepLoaiRenLuyen",
                table: "KetQuaHocKy",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            // Trước đây chưa có chỗ nhập rèn luyện nên mọi giá trị đang có chỉ là mặc định "Đạt";
            // đưa về null để hiển thị đúng là "Chưa đánh giá".
            migrationBuilder.Sql("UPDATE KetQuaHocKy SET XepLoaiRenLuyen = NULL");

            migrationBuilder.AlterColumn<int>(
                name: "XepLoaiHocTap",
                table: "KetQuaHocKy",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "XepLoaiRenLuyen",
                table: "KetQuaHocKy",
                type: "int",
                nullable: false,
                defaultValue: 1,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "XepLoaiHocTap",
                table: "KetQuaHocKy",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
