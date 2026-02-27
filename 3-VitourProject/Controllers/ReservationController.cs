using _3_VitourProject.Dtos.ReservationDtos;
using _3_VitourProject.Services.ReservationService;
using _3_VitourProject.Services.TourServices;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Mvc;
using MimeKit;

namespace _3_VitourProject.Controllers
{
    public class ReservationController : Controller
    {
        private readonly IReservationService _reservationService;
        private readonly ITourService _tourService;

        public ReservationController(IReservationService reservationService, ITourService tourService)
        {
            _reservationService = reservationService;
            _tourService = tourService;
        }

        [HttpGet]
        public async Task<IActionResult> Create(string tourId = "")
        {
            var tours = await _tourService.GetActiveTourAsync();
            ViewBag.Tours = tours;
            ViewBag.SelectedTourId = tourId;

            // Seçili turun fiyatını ViewBag'e at (JS için)
            if (!string.IsNullOrEmpty(tourId))
            {
                var tour = tours.FirstOrDefault(t => t.TourId == tourId);
                ViewBag.SelectedTourPrice = tour?.Price ?? 0;
                ViewBag.SelectedTourTitle = tour?.Title ?? "";
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateReservationDto dto)
        {

            var tours = await _tourService.GetActiveTourAsync();
            var tour = tours.FirstOrDefault(t => t.TourId == dto.TourId);
            if (tour == null)
            {
                TempData["Error"] = "Seçilen tur bulunamadı.";
                return RedirectToAction("Create", new { tourId = dto.TourId });
            }

            // Kapasite kontrolü
            int mevcutDoluluk = await _reservationService.GetTotalPersonCountByTourIdAsync(dto.TourId);
            int kalanKapasite = tour.Capacity - mevcutDoluluk;

            if (dto.PersonCount > kalanKapasite)
            {
                TempData["Error"] = kalanKapasite <= 0
                    ? $"Bu tur tamamen dolmuştur. Farklı bir tur seçiniz."
                    : $"Yeterli kapasite yok. Bu tur için yalnızca {kalanKapasite} kişilik yer kalmıştır.";
                return RedirectToAction("Create", new { tourId = dto.TourId });
            }

            decimal tourPrice = tour.Price;
            var code = await _reservationService.CreateReservationAsync(dto, tourPrice);

            #region MailGönderme

            MimeMessage mimeMessage = new MimeMessage();

            MailboxAddress mailboxAddressFrom = new MailboxAddress("Vitour", "berkesude39@gmail.com");
            mimeMessage.From.Add(mailboxAddressFrom);

            MailboxAddress mailboxAddressTo = new MailboxAddress("User", dto.Email);
            mimeMessage.To.Add(mailboxAddressTo);

            mimeMessage.Subject = $"Rezervasyonunuz Onaylandı – Kod: {code}";

            var bodyBuilder = new BodyBuilder();
            bodyBuilder.TextBody = $"Merhaba {dto.NameSurname},\r\n\r\n{tour.Title} için rezervasyonunuz başarıyla oluşturuldu.\r\n\r\nRezervasyon Kodunuz: {code}\r\n\r\nTur Bilgileri:\r\nTarih: {DateTime.Now.ToString("dd MMM yyyy - HH:mm:ss")}\r\nKişi Sayısı: {dto.PersonCount}\r\nToplam Tutar: {dto.TotalPrice}\r\n\r\nLütfen tur günü bu rezervasyon kodunu yanınızda bulundurunuz.\r\nRezervasyon detaylarını değiştirmek veya iptal etmek için bizimle iletişime geçebilirsiniz.\r\n\r\nSizi aramızda görmek için sabırsızlanıyoruz.\r\n\r\nİyi günler dileriz,\r\nVitour Ekibi";
            mimeMessage.Body = bodyBuilder.ToMessageBody();

            SmtpClient smtpClient = new SmtpClient();
            smtpClient.Connect("smtp.gmail.com", 587, false);
            smtpClient.Authenticate("berkesude39@gmail.com", "ttym seem mhda yxxp");
            smtpClient.Send(mimeMessage);
            smtpClient.Disconnect(true);

            #endregion


            return RedirectToAction("Confirm", new { code });
        }

        public async Task<IActionResult> Confirm(string code)
        {
            ViewBag.ReservationCode = code;
            return View();
        }

        // Fiyat hesaplama için AJAX endpoint
        [HttpGet]
        public async Task<IActionResult> GetTourPrice(string tourId)
        {
            var tours = await _tourService.GetActiveTourAsync();
            var tour = tours.FirstOrDefault(t => t.TourId == tourId);
            if (tour == null) return Json(new { price = 0, title = "", remaining = 0 });

            int mevcutDoluluk = await _reservationService.GetTotalPersonCountByTourIdAsync(tourId);
            int remaining = tour.Capacity - mevcutDoluluk;

            return Json(new { price = tour.Price, title = tour.Title, remaining, capacity = tour.Capacity });
        }
    }
}
