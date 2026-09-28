using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace QLDiem.Models;

/// <summary>Hồ sơ giáo viên; có thể chủ nhiệm lớp và được phân công dạy nhiều môn.</summary>
public class GiaoVien
{
    public int Id { get; set; }

    [Display(Name = "Mã giáo viên")]
    [Required(ErrorMessage = "Vui lòng nhập mã giáo viên.")]
    [RegularExpression(QuyTacNhapLieu.MaDinhDanh, ErrorMessage = QuyTacNhapLieu.LoiMaDinhDanh)]
    public string MaGiaoVien { get; set; } = string.Empty;

    [Display(Name = "Họ và tên")]
    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Họ và tên phải từ 2 đến 100 ký tự.")]
    public string HoTen { get; set; } = string.Empty;

    [Display(Name = "Giới tính")]
    public GioiTinh GioiTinh { get; set; } = GioiTinh.Nam;

    [Display(Name = "Ngày sinh")]
    [DataType(DataType.Date)]
    [NgaySinhHopLe(TuoiToiThieu = 18, TuoiToiDa = 80)]
    public DateOnly? NgaySinh { get; set; }

    [Display(Name = "Chuyên môn")]
    [StringLength(100, ErrorMessage = "Chuyên môn tối đa 100 ký tự.")]
    public string? ChuyenMon { get; set; }

    [Display(Name = "Email")]
    [EmailAddress(ErrorMessage = "Email không đúng định dạng, ví dụ: tenban@thpt.edu.vn")]
    [StringLength(100)]
    public string? Email { get; set; }

    [Display(Name = "Điện thoại")]
    [RegularExpression(QuyTacNhapLieu.SoDienThoai, ErrorMessage = QuyTacNhapLieu.LoiSoDienThoai)]
    public string? DienThoai { get; set; }

    [Display(Name = "Đang công tác")]
    public bool DangCongTac { get; set; } = true;

    [ValidateNever]
    public List<Lop> LopChuNhiem { get; set; } = new();

    [ValidateNever]
    public List<PhanCongGiangDay> PhanCongs { get; set; } = new();
}
