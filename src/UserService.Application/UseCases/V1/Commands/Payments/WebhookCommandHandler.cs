using System.Security.Cryptography;
using System.Text;
using EduSource.Contract.DTOs.PaymentDTOs;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Net.payOS.Types;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UserService.Application.UseCases.V1.Events;
using UserService.Contract.Common.DomainErrors;
using UserService.Contract.DTOs.Payment;
using UserService.Contract.Infrastructure;
using UserService.Contract.Services.Payments.Commands;
using UserService.Contract.Settings;

namespace UserService.Application.UseCases.V1.Commands.Payments;

public sealed class WebhookCommandHandler : ICommandHandler<WebhookCommand, Success>
{
    private readonly IRepositoryBase<ServicePackage, Guid> _servicePackageRepository;
    private readonly IRepositoryBase<PaymentHistory, Guid> _paymentHistoryRepository;
    private readonly IRepositoryBase<Wallet, Guid> _walletRepository;
    private readonly IRepositoryBase<UserInfo, Guid> _userInfoRepository;
    private readonly IPaymentService _paymentService;
    private readonly PayOSSettings _payOsSettings;
    private readonly IResponseCacheService _responseCacheService;
    private readonly ILogger<WebhookCommandHandler> _logger;

    public WebhookCommandHandler(IRepositoryBase<ServicePackage, Guid> servicePackageRepository,
        IRepositoryBase<PaymentHistory, Guid> paymentHistoryRepository,
        IRepositoryBase<UserInfo, Guid> userInfoRepository, IPaymentService paymentService,
        IOptions<PayOSSettings> payOSConfig, IResponseCacheService responseCacheService,
        ILogger<WebhookCommandHandler> logger, IRepositoryBase<Wallet, Guid> walletRepository)
    {
        _servicePackageRepository = servicePackageRepository;
        _paymentHistoryRepository = paymentHistoryRepository;
        _userInfoRepository = userInfoRepository;
        _paymentService = paymentService;
        _payOsSettings = payOSConfig.Value;
        _responseCacheService = responseCacheService;
        _logger = logger;
        _walletRepository = walletRepository;
    }

    public async Task<Result<Success>> Handle(WebhookCommand command, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Nhận webhook từ PayOS: OrderCode={OrderCode}, Signature={Signature}",
                command.WebhookType.data.orderCode, command.WebhookType.signature);

            // Xác minh webhook
            WebhookData webhookData = _paymentService.VerifyPayment(command.WebhookType);

            if (webhookData.code == "00")
            {
                _logger.LogInformation(
                    "Webhook hợp lệ. Đơn hàng {OrderCode}, Số tiền: {Amount}, Thời gian: {TransactionDateTime}",
                    webhookData.orderCode, webhookData.amount, webhookData.transactionDateTime);

                // Xử lý logic nghiệp vụ
                // Ví dụ: Cập nhật trạng thái đơn hàng trong cơ sở dữ liệu
                if (webhookData.code == "00" && webhookData.desc == "success")
                {
                    // Đơn hàng đã thanh toán thành công
                    var orderMemory = await _responseCacheService.GetCacheResponseAsync($"order_{webhookData.orderCode}");
                    var orderObject = JsonConvert.DeserializeObject<ResultCacheDto.ServicePackagePaymentCacheDTO>(orderMemory!);
                    var userFound =
                        await _userInfoRepository.AnyAsync(user => user.Id == orderObject!.UserId, cancellationToken);
                    if (!userFound)
                    {
                        _logger.LogInformation(
                            $"Không tìm thấy người dùng với Id: {orderObject!.UserId}");
                        throw new Exception();
                    }

                    var servicePackageFound =
                        await _servicePackageRepository.FindSingleAsync(
                            package => package.Id == orderObject!.ServicePackageId, cancellationToken, includeProperties: p => p.PackageFeatures);
                    if (servicePackageFound is null)
                    {
                        _logger.LogInformation(
                            $"Không tìm thấy gói dịch vụ với Id: {orderObject!.ServicePackageId}");
                        throw new Exception();
                    }

                    var consultationSessionsAdded = 0;

                    foreach (var package in servicePackageFound.PackageFeatures)
                    {
                        if (package.Type == PackageFeatureTypeType.MaxConsultation)
                        {
                            consultationSessionsAdded += ((MaxConsultationValue)package.Value).Value;
                        }
                    }
                    var walletFound = await _walletRepository.FindSingleAsync(w => w.UserId == orderObject!.UserId, cancellationToken);
                    if (walletFound is null)
                    {
                        var walletAdded = Wallet.Create(null, consultationSessionsAdded, orderObject!.UserId);
                        walletAdded.Update(null, consultationSessionsAdded);
                        _walletRepository.Add(walletAdded);
                    }
                    else
                    {
                        consultationSessionsAdded += walletFound.RemainingSessions!.Value;
                        walletFound.Update(null, consultationSessionsAdded);
                    }
                    var paymentHistory =
                        PaymentHistory.Create($"{servicePackageFound.Name} với mã đơn hàng: {orderObject!.OrderCode}", servicePackageFound.Price, orderObject!.UserId, orderObject!.ServicePackageId, orderObject!.OrderCode);
                    _paymentHistoryRepository.Add(paymentHistory);
                    _logger.LogInformation("Đơn hàng {OrderCode} đã thanh toán thành công.", webhookData.orderCode);
                }
                else
                {
                    _logger.LogWarning("Đơn hàng {OrderCode} có trạng thái không xác định: {Desc}",
                        webhookData.orderCode, webhookData.desc);
                }

                return Result.Success(new Success("", ""));
            }
            else
            {
                _logger.LogWarning("Webhook không thành công: OrderCode={OrderCode}, Desc={Desc}",
                    webhookData.orderCode, webhookData.desc);
                throw new Exception();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi khi xử lý webhook: OrderCode={OrderCode}",
                command.WebhookType?.data?.orderCode ?? 0);
            throw new Exception();
        }
    }
}