using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace QLDiem.Models;

/// <summary>Lớp học trong một năm học, có một giáo viên chủ nhiệm.</summary>
public class Lop
{
    public int Id { get; set; }

    [Display(Name = "Tên lớp")]
    [Required(ErrorMessage = "Vui lòng nhập tên lớp.")]
    [StringLength(20, MinimumLength = 2, ErrorMessage = "Tên lớp phải từ 2 đến 20 ký tự.")]
    public string Ten { get; set; } = string.Empty;

    /// <summary>Khối 10, 11 hoặc 12.</summary>
    [Display(Name = "Khối")]
    [Range(10, 12, ErrorMessage = "Khối phải là 10, 11 hoặc 12.")]
    public int Khoi { get; set; }

    public int NamHocId { get; set; }
    [ValidateNever]
    public NamHoc NamHoc { get; set; } = null!;

    public int? GiaoVienChuNhiemId { get; set; }
    [ValidateNever]
    public GiaoVien? GiaoVienChuNhiem { get; set; }

    public List<HocSinh> HocSinhs { get; set; } = new();
    public List<PhanCongGiangDay> PhanCongs { get; set; } = new();
}
