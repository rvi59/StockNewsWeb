namespace StockNews.Web.Models.Admin;

public class UserListViewModel
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public bool IsDisabled { get; set; }

    public DateTime CreatedDate{get;set;}
}