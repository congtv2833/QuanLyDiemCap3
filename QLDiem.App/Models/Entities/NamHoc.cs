using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace QLDiem.Models;

/// <summary>Năm học, ví dụ "2025-2026".</summary>
public class NamHoc
{
    public int Id { get; set; }

    [Display(Name = "Tên năm học")]
    [Required(ErrorMessage = "Vui lòng nhập tên năm học.")]
    [RegularExpression(QuyTacNhapLieu.TenNamHoc, ErrorMessage = QuyTacNhapLieu.LoiTenNamHoc)]
    public string Ten { get; set; } = string.Empty;

    [Display(Name = "Ngày bắt đầu")]
    [Required(ErrorMessage = "Vui lòng chọn ngày bắt đầu.")]
    [DataType(DataType.Date)]
    public DateOnly NgayBatDau { get; set; }

    [Display(Name = "Ngày kết thúc")]
    [Required(ErrorMessage = "Vui lòng chọn ngày kết thúc.")]
    [DataType(DataType.Date)]
    [SauNgay(nameof(NgayBatDau))]
    public DateOnly NgayKetThuc { get; set; }

    /// <summary>Năm học đang diễn ra. Chỉ một năm học được phép bật cờ này.</summary>
    [Display(Name = "Đang hoạt động")]
    public bool DangHoatDong { get; set; }

    [ValidateNever]
    public List<Lop> DanhSachLop { get; set; } = new();
}
