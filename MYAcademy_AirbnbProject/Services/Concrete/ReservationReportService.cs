using ClosedXML.Excel;
using Microsoft.Extensions.Localization;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class ReservationReportService : IReservationReportService
    {
        private readonly IReservationService _reservationService;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public ReservationReportService(IReservationService reservationService, IStringLocalizer<SharedResource> localizer)
        {
            _reservationService = reservationService;
            _localizer = localizer;
        }

        public async Task<byte[]> CreateExcelAsync(IReadOnlyCollection<string> reservationIds)
        {
            var selected = reservationIds.ToHashSet();
            var rows = (await _reservationService.GetAllReservationsWithDetailsAsync())
                .Where(x => selected.Contains(x.ReservationId))
                .ToList();

            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add(_localizer["Rezervasyonlar"].Value);

            var headers = new[]
            {
                "Rezervasyon No", "Müşteri", "E-posta", "Ülke", "Konaklama#2", "Bölge", "Giriş", "Çıkış", "Gece#2",
                "Kişi sayısı", "Gecelik fiyat (€)", "Toplam tutar (€)", "Ödeme yöntemi", "Ödeme durumu", "Durum", "Oluşturulma"
            };
            for (var i = 0; i < headers.Length; i++)
                sheet.Cell(1, i + 1).Value = _localizer[headers[i]].Value;

            var line = 2;
            foreach (var r in rows)
            {
                sheet.Cell(line, 1).Value = "#" + (r.ReservationId.Length > 6 ? r.ReservationId[^6..] : r.ReservationId).ToUpperInvariant();
                sheet.Cell(line, 2).Value = r.CustomerName;
                sheet.Cell(line, 3).Value = r.CustomerEmail;
                sheet.Cell(line, 4).Value = Translate(r.CustomerCountry);
                sheet.Cell(line, 5).Value = r.HouseTitle;
                sheet.Cell(line, 6).Value = r.DistrictName;
                sheet.Cell(line, 7).Value = r.CheckInDate.Date;
                sheet.Cell(line, 8).Value = r.CheckOutDate.Date;
                sheet.Cell(line, 9).Value = r.NightCount;
                sheet.Cell(line, 10).Value = r.GuestCount;
                sheet.Cell(line, 11).Value = r.PricePerNight;
                sheet.Cell(line, 12).Value = r.TotalPrice;
                sheet.Cell(line, 13).Value = Translate(r.PaymentMethod);
                sheet.Cell(line, 14).Value = Translate(PaymentStatuses.Label(r.PaymentStatus));
                sheet.Cell(line, 15).Value = Translate(ReservationStatuses.Label(r.Status));
                sheet.Cell(line, 16).Value = r.CreatedDate.Date;
                line++;
            }

            if (rows.Count > 0)
            {
                sheet.Cell(line, 1).Value = _localizer["Tahsil edilen"].Value;
                sheet.Cell(line, 12).Value = rows.Where(x => x.PaymentStatus == PaymentStatuses.Paid).Sum(x => x.TotalPrice);
                sheet.Row(line).Style.Font.Bold = true;
                sheet.Range(1, 1, line - 1, headers.Length).SetAutoFilter();
            }

            var header = sheet.Range(1, 1, 1, headers.Length);
            header.Style.Font.Bold = true;
            header.Style.Font.FontColor = XLColor.White;
            header.Style.Fill.BackgroundColor = XLColor.FromHtml("#253142");
            foreach (var column in new[] { 7, 8, 16 }) sheet.Column(column).Style.DateFormat.Format = "dd.mm.yyyy";
            foreach (var column in new[] { 11, 12 }) sheet.Column(column).Style.NumberFormat.Format = "#,##0.00";
            sheet.SheetView.FreezeRows(1);
            sheet.Columns().AdjustToContents(10.0, 45.0);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        private string Translate(string? value) => string.IsNullOrEmpty(value) ? "" : _localizer[value].Value;
    }
}
