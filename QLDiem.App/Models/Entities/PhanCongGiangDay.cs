using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace QLDiem.Models;

/// <summary>Phân công một giáo viên dạy một môn ở một lớp trong năm học.</summary>
public class PhanCongGiangDay
{
    public int Id { get; set; }

    [Display(Name = "Giáo viên")]
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn giáo viên.")]
    public int GiaoVienId { get; set; }
    [ValidateNever]
    public GiaoVien GiaoVien { get; set; } = null!;

    [Display(Name = "Lớp")]
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn lớp.")]
    public int LopId { get; set; }
    [ValidateNever]
    public Lop Lop { get; set; } = null!;

    [Display(Name = "Môn học")]
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn môn học.")]
    public int MonHocId { get; set; }
    [ValidateNever]
    public MonHoc MonHoc { get; set; } = null!;

    public int NamHocId { get; set; }
    [ValidateNever]
    public NamHoc NamHoc { get; set; } = null!;
}
