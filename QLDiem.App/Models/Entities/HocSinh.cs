using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace QLDiem.Models;

/// <summary>Hồ sơ học sinh, thuộc một lớp.</summary>
public class HocSinh
{
    public int Id { get; set; }

    [Display(Name = "Mã học sinh")]
    [Required(ErrorMessage = "Vui lòng nhập mã học sinh.")]
    [RegularExpression(QuyTacNhapLieu.MaDinhDanh, ErrorMessage = QuyTacNhapLieu.LoiMaDinhDanh)]
    public string MaHocSinh { get; set; } = string.Empty;

    [Display(Name = "Họ và tên")]
    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Họ và tên phải từ 2 đến 100 ký tự.")]
    public string HoTen { get; set; } = string.Empty;

    [Display(Name = "Ngày sinh")]
    [Required(ErrorMessage = "Vui lòng chọn ngày sinh.")]
    [DataType(DataType.Date)]
    [NgaySinhHopLe(TuoiToiThieu = 10, TuoiToiDa = 30)]
    public DateOnly NgaySinh { get; set; }

    [Display(Name = "Giới tính")]
    public GioiTinh GioiTinh { get; set; } = GioiTinh.Nam;

    [Display(Name = "Nơi sinh")]
    [StringLength(100, ErrorMessage = "Nơi sinh tối đa 100 ký tự.")]
    public string? NoiSinh { get; set; }

    [Display(Name = "Địa chỉ")]
    [StringLength(200, ErrorMessage = "Địa chỉ tối đa 200 ký tự.")]
    public string? DiaChi { get; set; }

    [Display(Name = "Điện thoại")]
    [RegularExpression(QuyTacNhapLieu.SoDienThoai, ErrorMessage = QuyTacNhapLieu.LoiSoDienThoai)]
    public string? DienThoai { get; set; }

    [Display(Name = "Email")]
    [EmailAddress(ErrorMessage = "Email không đúng định dạng, ví dụ: tenban@gmail.com")]
    [StringLength(100)]
    public string? Email { get; set; }

    [Display(Name = "Họ tên phụ huynh")]
    [StringLength(100, ErrorMessage = "Họ tên phụ huynh tối đa 100 ký tự.")]
    public string? HoTenPhuHuynh { get; set; }

    [Display(Name = "Điện thoại phụ huynh")]
    [RegularExpression(QuyTacNhapLieu.SoDienThoai, ErrorMessage = QuyTacNhapLieu.LoiSoDienThoai)]
    public string? DienThoaiPhuHuynh { get; set; }

    [Display(Name = "Đang theo học")]
    public bool DangHoc { get; set; } = true;

    [Display(Name = "Lớp")]
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn lớp.")]
    public int LopId { get; set; }

    [ValidateNever]
    public Lop Lop { get; set; } = null!;

    [ValidateNever]
    public List<Diem> DanhSachDiem { get; set; } = new();

    [ValidateNever]
    public List<DanhGiaNhanXet> DanhSachNhanXet { get; set; } = new();
}
