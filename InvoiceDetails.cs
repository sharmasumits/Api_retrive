using System;

public class InvoiceDetails
{
    public int ID { get; set; }
    public  string InvoiceNumber { get; set; }
    public string Company { get; set; }
    public string Counterparty { get; set; }
    public string CounterpartyName { get; set; }
    public DateTime? InvoiceDate { get; set; }
    public DateTime? DueDate { get; set; }
    public string InvoiceType { get; set; }
    public string Category { get; set; }
    public string Currency { get; set; }
    public decimal? Value { get; set; }
    public string BankName { get; set; }
    public string BankAccount { get; set; }
    public string BankIBAN { get; set; }
    public string BankSwiftCode { get; set; }
    public string RouteToUser { get; set; }
    public string Tradebook { get; set; }
    public string ClearDoxDocId { get; set; }
    public bool? TaxReview { get; set; }
    public string DocumentLocation { get; set; }
    public string Status { get; set; }
    public DateTime? CreatedDate { get; set; }
}
