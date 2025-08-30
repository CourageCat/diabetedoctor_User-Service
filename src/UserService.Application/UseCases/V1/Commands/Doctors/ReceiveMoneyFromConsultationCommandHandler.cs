using UserService.Contract.Services.Doctors.Commands;

namespace UserService.Application.UseCases.V1.Commands.Doctors;

public class ReceiveMoneyFromConsultationCommandHandler : ICommandHandler<ReceiveMoneyFromConsultationCommand>
{
    private readonly IRepositoryBase<UserInfo, Guid> _userRepository;
    private readonly IRepositoryBase<Wallet, Guid> _walletRepository;
    private readonly IRepositoryBase<WalletTransaction, Guid> _walletTransactionRepository;

    public ReceiveMoneyFromConsultationCommandHandler(IRepositoryBase<UserInfo, Guid> userRepository, IRepositoryBase<Wallet, Guid> walletRepository, IRepositoryBase<WalletTransaction, Guid> walletTransactionRepository)
    {
        _userRepository = userRepository;
        _walletRepository = walletRepository;
        _walletTransactionRepository = walletTransactionRepository;
    }

    public async Task<Result> Handle(ReceiveMoneyFromConsultationCommand command, CancellationToken cancellationToken)
    {
        var userFound = await _userRepository.AnyAsync(user => user.Id == command.UserId, cancellationToken);
        if (!userFound)
        {
            throw new Exception("Không tìm thấy người dùng này!");
        }
        var walletFound = await _walletRepository.FindSingleAsync(w => w.UserId == command.UserId, false, cancellationToken);
        Guid walletId;
        var consultationFee = command.ConsultationFee * 90 / 100;
        double balanceAfterTransaction;
        if (walletFound is null)
        {
            walletId = new UuidV7().Value;
            var walletAdded = Wallet.Create(walletId, consultationFee, command.UserId);
            _walletRepository.Add(walletAdded);
            balanceAfterTransaction = consultationFee;
        }
        else
        {
            balanceAfterTransaction = walletFound.Revenue + consultationFee;
            walletFound.Update(balanceAfterTransaction);
            _walletRepository.Update(walletFound);
            walletId = walletFound.Id;
        }

        var transactionId = new UuidV7().Value;
        var description = $"Tiền thanh toán từ cuộc từ vấn với Id: {command.ConversationId}";
        var walletTransaction = WalletTransaction.Create(transactionId, walletId, consultationFee, TransactionDirectionType.In, balanceAfterTransaction, TransactionTypeType.ConsultationFee, description);
        _walletTransactionRepository.Add(walletTransaction);
        return Result.Success(new Success("",""));
    }
}