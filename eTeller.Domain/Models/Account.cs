using System.ComponentModel.DataAnnotations.Schema;

namespace eTeller.Domain.Models
{
    public class Account
    {
        [Column("IAC_ID")]
        public int Id { get; set; }

        [Column("IAC_ACC_ID")]
        public string AccountCode { get; set; }

        [Column("IAC_CUTID")]
        public int CustomerId { get; set; }

        [Column("IAC_CUR_ID")]
        public int CurrencyId { get; set; }

        [Column("IAC_ACT_ID")]
        public int AccountTypeId { get; set; }

        [Column("IAC_BRA_ID")]
        public int BranchId { get; set; }

        [Column("IAC_DES")]
        public string Description { get; set; }

        [Column("IAC_CLI_CASSA")]
        public bool IsClientCashAccount { get; set; }

        [Column("IAC_HOSTPREFIX")]
        public string HostPrefix { get; set; }
    }
}
