using System.ComponentModel.DataAnnotations;
using QLDiem.Services;

namespace QLDiem.Models;

/// <summary>Môn học và hình thức đánh giá (điểm số hoặc chỉ nhận xét).</summary>
public class MonHoc
{
    public int Id { get; set; }

    [Display(Name = "Mã môn")]
    [Required(ErrorMessage = "Vui lòng nhập mã môn.")]
    [RegularExpression(QuyTacNhapLieu.MaDinhDanh, ErrorMessage = QuyTacNhapLieu.LoiMaDinhDanh)]
    public string MaMon { get; set; } = string.Empty;

    [Display(Name = "Tên môn")]
    [Required(ErrorMessage = "Vui lòng nhập tên môn.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên môn phải từ 2 đến 100 ký tự.")]
    public string TenMon { get; set; } = string.Empty;

    /// <summary>Tổng số tiết trong một năm học. Quyết định số đầu điểm thường xuyên mỗi học kỳ.</summary>
    [Display(Name = "Số tiết trong năm")]
    [Range(1, 500, ErrorMessage = "Số tiết trong năm phải từ 1 đến 500.")]
    public int SoTietNam { get; set; }

    [Display(Name = "Hình thức đánh giá")]
    public LoaiDanhGia LoaiDanhGia { get; set; } = LoaiDanhGia.DiemSo;

    /// <summary>Môn bắt buộc hay môn lựa chọn (Chương trình GDPT 2018).</summary>
    [Display(Name = "Môn bắt buộc")]
    public bool BatBuoc { get; set; } = true;

    [Display(Name = "Thứ tự hiển thị")]
    [Range(1, 100, ErrorMessage = "Thứ tự hiển thị phải từ 1 đến 100.")]
    public int ThuTuHienThi { get; set; }

    /// <summary>
    /// Số ĐĐGtx của môn trong một học kỳ, suy ra từ <see cref="SoTietNam"/>
    /// theo Thông tư 22, Điều 6 khoản 1 điểm b. Không lưu xuống cơ sở dữ liệu.
    /// </summary>
    public int SoDauDiemThuongXuyen => QuyCheDanhGia.SoDauDiemThuongXuyen(SoTietNam);

    public List<PhanCongGiangDay> PhanCongs { get; set; } = new();
}
