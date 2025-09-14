using FinTrack.Domain.Entities.Auth;
using FinTrack.Domain.Entities.RecordStamp;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Domain.Entities.Account
{
    public class Wallet
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        [Required]
        [MaxLength(150)]
        public string Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 9999999999999999.99)]
        public decimal Balance { get; set; } = 0;

        [Required]
        public TimeStamp TimeStamp { get; set; }

        [Required]
        public AuditStamp AuditStamp { get; set; }


        // navigation
        [ForeignKey(nameof(UserId))]
        public User User { get; set; }

        public ICollection<Transaction> Transactions { get; set; }
        public ICollection<ScheduleTransaction> ScheduleTransactions { get; set; }
    }
}
