namespace ASPCoreFirstApp.ViewModels;

public class RentalHistoryItemVm
{
    public string MovieName { get; set; } = string.Empty;
    public DateTime RentedAt { get; set; }
    public int Id { get; set; }
}