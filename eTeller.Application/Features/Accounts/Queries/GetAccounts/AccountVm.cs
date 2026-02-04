using System.ComponentModel.DataAnnotations.Schema;

namespace eTeller.Application.Features.Accounts.Queries.GetAccounts
{
    public class AccountVm
    {
        public int Id { get; set; }
        public string AccountCode { get; set; }
    }
}
