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
    public class ScheduleTransaction
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [Required]
        public Guid WalletId { get; set; }

        [Required]
        public Guid CategoryId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        [MaxLength(150)]
        public string? Description { get; set; }

        [Required]
        [MaxLength(50)]
        public string Type { get; set; } // income, expense

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 9999999999999999.99)]
        public decimal Amount { get; set; } = 0;

        [Required]
        [MaxLength(50)]
        public string Frequency { get; set; } // one time, quarterly, monthly

        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        public int NumberofPayment { get; set; } = 1; // hide if one time frequency. if monthly 12, quarterly 4 

        [Required]
        public int CurrentNumberofPayment { get; set; } = 0;  // hide if one time frequency. if monthly 12, quarterly 4 

        [NotMapped]
        public bool IsCompleted => CurrentNumberofPayment >= NumberofPayment;

        [Required]
        public TimeStamp TimeStamp { get; set; }

        [Required]
        public AuditStamp AuditStamp { get; set; }


        // navigation

        [ForeignKey(nameof(UserId))]
        public User User { get; set; }

        [ForeignKey(nameof(WalletId))]
        public Wallet Wallet { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public Category Category { get; set; }
    }
}
