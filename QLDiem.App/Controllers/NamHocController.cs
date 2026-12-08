using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLDiem.Data;
using QLDiem.Models;

namespace QLDiem.Controllers;

[Authorize(Policy = "QuanTri")]
public class NamHocController : Controller
{
    private readonly QLDiemDbContext _db;

    public NamHocController(QLDiemDbContext db) => _db = db;

    public IActionResult Index() =>
        View(_db.NamHocs.AsNoTracking().OrderByDescending(n => n.Ten).ToList());

    public IActionResult Create()
    {
        var nam = DateTime.Today.Year;
        return HienForm(new NamHoc
        {
            Ten = $"{nam}-{nam + 1}",
            NgayBatDau = new DateOnly(nam, 9, 5),
            NgayKetThuc = new DateOnly(nam + 1, 5, 31)
        }, nam, nam + 1);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("NgayBatDau,NgayKetThuc,DangHoatDong")] NamHoc model, int tuNam, int denNam)
    {
        GanTenTheoNam(model, tuNam, denNam);

        if (_db.NamHocs.Any(n => n.Ten == model.Ten))
            ModelState.AddModelError(nameof(NamHoc.Ten), "Năm học này đã tồn tại.");

        if (!ModelState.IsValid) return HienForm(model, tuNam, denNam);

        if (model.DangHoatDong) TatCacNamHocKhac(0);

        _db.NamHocs.Add(model);
        _db.SaveChanges();
        TempData["ThanhCong"] = $"Đã thêm năm học {model.Ten}.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        var nam = _db.NamHocs.Find(id);
        if (nam == null) return NotFound();

        var (tuNam, denNam) = TachNam(nam);
        return HienForm(nam, tuNam, denNam);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, [Bind("Id,NgayBatDau,NgayKetThuc,DangHoatDong")] NamHoc model, int tuNam, int denNam)
    {
        if (id != model.Id) return BadRequest();

        GanTenTheoNam(model, tuNam, denNam);

        if (_db.NamHocs.Any(n => n.Ten == model.Ten && n.Id != id))
            ModelState.AddModelError(nameof(NamHoc.Ten), "Năm học này đã tồn tại.");

        if (!ModelState.IsValid) return HienForm(model, tuNam, denNam);

        if (model.DangHoatDong) TatCacNamHocKhac(id);

        _db.Entry(model).State = EntityState.Modified;
        _db.SaveChanges();
        TempData["ThanhCong"] = "Đã cập nhật năm học.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var nam = _db.NamHocs.Find(id);
        if (nam == null) return NotFound();

        if (_db.Lops.Any(l => l.NamHocId == id))
        {
            TempData["Loi"] = "Không xóa được: năm học đã có lớp.";
            return RedirectToAction(nameof(Index));
        }

        _db.NamHocs.Remove(nam);
        _db.SaveChanges();
        TempData["ThanhCong"] = "Đã xóa năm học.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Tên năm học luôn ghép từ hai năm đã chọn (ví dụ 2026-2027), không lấy chuỗi gửi lên từ form.
    /// Năm kết thúc phải liền sau năm bắt đầu và hai ngày phải rơi đúng vào hai năm đó.
    /// </summary>
    private void GanTenTheoNam(NamHoc model, int tuNam, int denNam)
    {
        // Lỗi "chưa nhập tên" sinh ra lúc bind là thừa, vì tên không còn nhập tay.
        ModelState.Remove(nameof(NamHoc.Ten));

        if (tuNam < 2000 || tuNam > 2100)
        {
            ModelState.AddModelError(nameof(NamHoc.Ten), "Vui lòng chọn năm bắt đầu.");
            return;
        }

        if (denNam != tuNam + 1)
        {
            ModelState.AddModelError(nameof(NamHoc.Ten), $"Năm học bắt đầu từ {tuNam} thì phải kết thúc năm {tuNam + 1}.");
            return;
        }

        model.Ten = $"{tuNam}-{denNam}";

        if (model.NgayBatDau != default && model.NgayBatDau.Year != tuNam)
            ModelState.AddModelError(nameof(NamHoc.NgayBatDau), $"Ngày bắt đầu phải thuộc năm {tuNam}.");
        if (model.NgayKetThuc != default && model.NgayKetThuc.Year != denNam)
            ModelState.AddModelError(nameof(NamHoc.NgayKetThuc), $"Ngày kết thúc phải thuộc năm {denNam}.");
    }

    /// <summary>Lấy hai năm từ tên dạng "2025-2026"; tên lạ thì suy ra từ ngày bắt đầu.</summary>
    private static (int TuNam, int DenNam) TachNam(NamHoc nam)
    {
        var phan = nam.Ten.Split('-');
        if (phan.Length == 2 && int.TryParse(phan[0], out var tu) && int.TryParse(phan[1], out var den))
            return (tu, den);

        return (nam.NgayBatDau.Year, nam.NgayBatDau.Year + 1);
    }

    private ViewResult HienForm(NamHoc model, int tuNam, int denNam)
    {
        ViewBag.TuNam = tuNam;
        ViewBag.DenNam = denNam;
        return View("Form", model);
    }

    /// <summary>Chỉ một năm học được đánh dấu đang hoạt động tại một thời điểm.</summary>
    private void TatCacNamHocKhac(int giuLaiId)
    {
        foreach (var n in _db.NamHocs.Where(n => n.DangHoatDong && n.Id != giuLaiId).ToList())
            n.DangHoatDong = false;
    }
}
