namespace UserService.Contract.Common.Messages;

public enum PaymentMessages
{
    [Message("Thanh toán thành công", "payment_01")]
    CreatePaymentBankingSuccessfully,
}