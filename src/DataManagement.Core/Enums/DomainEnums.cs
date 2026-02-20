namespace DataManagement.Core.Enums;

public enum PaymentMethod
{
    CASH,
    CREDIT_CARD,
    DEBIT_CARD,
    DIGITAL_WALLET,
    CHECK,
    GIFT_CARD,
    OTHER
}

public enum ReceiptStatus
{
    PENDING,
    PROCESSED,
    DISPUTED,
    ARCHIVED
}

public enum RelationshipType
{
    OWNER,
    SHARED,
    VIEWER,
    COLLABORATOR
}