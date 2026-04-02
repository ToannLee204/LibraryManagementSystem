using Abp.AspNetCore.Mvc.Authorization;
using Abp.Domain.Repositories;
using Abp.Runtime.Session;
using Azure.Core;
using InternProject.Authorization.Users;
using InternProject.Controllers;
using InternProject.Library;
using InternProject.Library.Fine;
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

namespace InternProject.Web.Controllers
{
    [AbpMvcAuthorize]
    public class ReaderFineController : InternProjectControllerBase
    {
        private readonly ILibraryFineAppService _fineAppService;
        private readonly IConfiguration _configuration;
        private readonly IRepository<Notification, int> _notificationRepository;
        private readonly IRepository<Reader, int> _readerRepository;
        public ReaderFineController(ILibraryFineAppService fineAppService, IConfiguration configuration, IRepository<Notification, int> notificationRepository, IRepository<Reader, int> readerRepository)
        {
            _fineAppService = fineAppService;
            _configuration = configuration;
            _notificationRepository = notificationRepository;
            _readerRepository = readerRepository;
        }

        public async Task<IActionResult> Index()
        {
            var myFines = await _fineAppService.GetMyFinesAsync();
            return View(myFines);
        }

        //  lay link thanh toan
        [HttpPost]
        public async Task<IActionResult> GetMoMoUrl()
        {
            var myFines = await _fineAppService.GetMyFinesAsync(); //laays khoan tien (paid + unpaid)
            var totalUnpaid = myFines.Where(x => x.Status == "Unpaid").Sum(x => x.Amount); //lay khoan tien ch tra (unpaid)

            if (totalUnpaid <= 0) return Json(new { success = false, message = "Bạn không có dư nợ!" });

            var userId = AbpSession.UserId.Value;
            string orderId = $"{userId}_{DateTime.Now.Ticks}"; 
            string requestId = Guid.NewGuid().ToString();
            string amount = totalUnpaid.ToString("0");
            string orderInfo = "Thanh toan tien phat thu vien";

            string endpoint = _configuration["MoMo:Endpoint"];
            string partnerCode = _configuration["MoMo:PartnerCode"];
            string accessKey = _configuration["MoMo:AccessKey"];
            string secretKey = _configuration["MoMo:SecretKey"];
            string redirectUrl = _configuration["MoMo:ReturnUrl"];
            string ipnUrl = _configuration["MoMo:NotifyUrl"];
            string requestType = "captureWallet";
            string extraData = "";

            // Tạo chữ ký bảo mật (Signature)
            string rawHash = $"accessKey={accessKey}&amount={amount}&extraData={extraData}&ipnUrl={ipnUrl}&orderId={orderId}&orderInfo={orderInfo}&partnerCode={partnerCode}&redirectUrl={redirectUrl}&requestId={requestId}&requestType={requestType}";
            string signature = ComputeHmacSha256(rawHash, secretKey);

            //  JSON
            var message = new
            {
                partnerCode = partnerCode,
                partnerName = "Thư viện Test",
                storeId = "MomoTestStore",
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
                //resultcode = 0 => thanhf coong
                if (jObject["resultCode"] != null && jObject["resultCode"].ToString() == "0")
                {
                    return Json(new { success = true, url = jObject["payUrl"].ToString() });
                }

                return Json(new { success = false, message = jObject["message"]?.ToString() });
            }
        }

        [HttpGet]
        public async Task<IActionResult> MoMoCallback()
        {
            string resultCode = Request.Query["resultCode"];
            string orderId = Request.Query["orderId"];

            if (resultCode == "0" && !string.IsNullOrEmpty(orderId))
            {
                long readerId = long.Parse(orderId.Split('_')[0]);

                // Cập nhật DB thành "Paid"
                await _fineAppService.ProcessPaymentSuccessAsync(readerId);

                var reader = await _readerRepository.FirstOrDefaultAsync(x => x.UserId == readerId);
                if (reader != null)
                {
                    // Tạo thông báo 
                    await _notificationRepository.InsertAsync(new Notification
                    {
                        ReaderId = reader.Id, 
                        Type = "Success",
                        Title = "Thanh toán thành công!",
                        Content = "Bạn đã thanh toán hoàn tất số dư nợ qua Ví MoMo. Cảm ơn bạn!",
                        IsRead = false,
                        CreatedDate = DateTime.Now
                    });
                }

                return RedirectToAction("Index", new { success = true });
            }

            return RedirectToAction("Index", new { error = true });
        }

        // Hàm băm mã bảo mật chuẩn của MoMo
        private string ComputeHmacSha256(string message, string secretKey)
        {
            var keyBytes = Encoding.UTF8.GetBytes(secretKey);
            var messageBytes = Encoding.UTF8.GetBytes(message);

            byte[] hashBytes;

            using (var hmac = new HMACSHA256(keyBytes))
            {
                hashBytes = hmac.ComputeHash(messageBytes);
            }

            var hashString = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            return hashString;
        }
    }
}