namespace EduSource.Contract.DTOs.PaymentDTOs;

public sealed class ResultCacheDto
{
    public class ServicePackagePaymentCacheDTO
    {
        public ServicePackagePaymentCacheDTO(long orderCode, Guid userId, string description, Guid servicePackageId)
        {
            OrderCode = orderCode;
            UserId = userId;
            Description = description;
            ServicePackageId = servicePackageId;
        }

        public long OrderCode { get; set; }
        public Guid UserId { get; set; }
        public string Description { get; set; }
        public Guid ServicePackageId { get; set; }
    }

    public class ProductRequestPaymentCacheDTO
    {
        public ProductRequestPaymentCacheDTO(long orderCode, Guid accountId, int productRequestId, string description, int price, string name)
        {
            OrderCode = orderCode;
            AccountId = accountId;
            ProductRequestId = productRequestId;
            Description = description;
            Price = price;
            Name = name;
        }

        public long OrderCode { get; set; }
        public Guid AccountId { get; set; }
        public int ProductRequestId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }
    }

}
