using Abp.Authorization;
using Abp.Domain.Repositories;
using InternProject.Controllers;
using InternProject.Library;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace InternProject.Web.Controllers
{
    [AbpAuthorize("Pages.Fines.Pay")]
    public class FinesController : InternProjectControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IRepository<LibraryFine, int> _fineRepository;
        private readonly IRepository<BorrowTicketDetail, int> _detailRepository;
        private readonly IRepository<BorrowTicket, int> _ticketRepository;

        public FinesController(
            IConfiguration configuration,
            IRepository<LibraryFine, int> fineRepository,
            IRepository<BorrowTicketDetail, int> detailRepository,
            IRepository<BorrowTicket, int> ticketRepository)
        {
            _configuration = configuration;
            _fineRepository = fineRepository;
            _detailRepository = detailRepository;
            _ticketRepository = ticketRepository;
        }

        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> GetMoMoUrl(int fineId)
        {
            var selectedFine = await _fineRepository.FirstOrDefaultAsync(fineId);
            if (selectedFine == null)
                return Json(new { success = false, message = "Không tìm thấy thông tin khoản phạt!" });

            var detail = await _detailRepository.FirstOrDefaultAsync(selectedFine.BorrowTicketDetailId);
            var ticket = await _ticketRepository.FirstOrDefaultAsync(detail.BorrowTicketId);
            int readerId = ticket.ReaderId;

            var query = from f in _fineRepository.GetAll()
                        join d in _detailRepository.GetAll() on f.BorrowTicketDetailId equals d.Id
                        join t in _ticketRepository.GetAll() on d.BorrowTicketId equals t.Id
                        where t.ReaderId == readerId && f.Status == "Unpaid"
                        select f;

            var totalUnpaid = query.Sum(x => x.Amount);

            if (totalUnpaid <= 0)
                return Json(new { success = false, message = "Độc giả này không còn dư nợ!" });

            string orderId = $"{readerId}_{DateTime.Now.Ticks}";
            string requestId = Guid.NewGuid().ToString();
            string amount = totalUnpaid.ToString("0");
            string orderInfo = $"Gộp nợ thư viện cho thẻ độc giả ID: {readerId}";

            string endpoint = _configuration["MoMo:Endpoint"];
            string partnerCode = _configuration["MoMo:PartnerCode"];
            string accessKey = _configuration["MoMo:AccessKey"];
            string secretKey = _configuration["MoMo:SecretKey"];
            string redirectUrl = Url.Action("MoMoCallback", "Fines", null, Request.Scheme);
            string ipnUrl = _configuration["MoMo:NotifyUrl"];
            string requestType = "captureWallet";
            string extraData = "";

            string rawHash = $"accessKey={accessKey}&amount={amount}&extraData={extraData}&ipnUrl={ipnUrl}&orderId={orderId}&orderInfo={orderInfo}&partnerCode={partnerCode}&redirectUrl={redirectUrl}&requestId={requestId}&requestType={requestType}";
            string signature = ComputeHmacSha256(rawHash, secretKey);

            var message = new
            {
                partnerCode = partnerCode,
                partnerName = "Thư viện Intern",
                storeId = "AdminLibraryStore",
                requestId = requestId,
                amount = amount,
                orderId = orderId,
                orderInfo = orderInfo,
                redirectUrl = redirectUrl,
                ipnUrl = ipnUrl,
                lang = "vi",
                extraData = extraData,
                requestType = requestType,
                signature = signature
            };

            using (var client = new HttpClient())
            {
                var content = new StringContent(JsonConvert.SerializeObject(message), Encoding.UTF8, "application/json");
                var response = await client.PostAsync(endpoint, content);
                var responseString = await response.Content.ReadAsStringAsync();
                var jObject = JObject.Parse(responseString);

                if (jObject["resultCode"] != null && jObject["resultCode"].ToString() == "0")
                {
                    return Json(new { success = true, url = jObject["payUrl"].ToString() });
                }

                return Json(new { success = false, message = jObject["message"]?.ToString() });
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> MoMoCallback()
        {
            string resultCode = Request.Query["resultCode"];
            string orderId = Request.Query["orderId"];

            if (resultCode == "0" && !string.IsNullOrEmpty(orderId))
            {
                int readerId = int.Parse(orderId.Split('_')[0]);

                var unpaidFines = _fineRepository.GetAll()
                    .Where(f => f.Status == "Unpaid" &&
                                _detailRepository.GetAll().Any(d => d.Id == f.BorrowTicketDetailId &&
                                _ticketRepository.GetAll().Any(t => t.Id == d.BorrowTicketId && t.ReaderId == readerId)))
                    .ToList();

                foreach (var fine in unpaidFines)
                {
                    fine.Status = "Paid";
                    fine.PaidDate = DateTime.Now;
                    await _fineRepository.UpdateAsync(fine);
                }

                return RedirectToAction("Index");
            }

            return RedirectToAction("Index");
        }

        private string ComputeHmacSha256(string message, string secretKey)
        {
            var keyBytes = Encoding.UTF8.GetBytes(secretKey);
            var messageBytes = Encoding.UTF8.GetBytes(message);

            using (var hmac = new HMACSHA256(keyBytes))
            {
                var hashBytes = hmac.ComputeHash(messageBytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }
    }
}