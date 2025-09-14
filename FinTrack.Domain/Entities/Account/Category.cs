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
    public class Category
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        [Required]
        public TimeStamp TimeStamp { get; set; }

        [Required]
        public AuditStamp AuditStamp { get; set; }

        // navigation
        [ForeignKey(nameof(UserId))]
        public User User { get; set; }

        public ICollection<Budget> Budgets { get; set; }    
        public ICollection<Transaction> Transactions { get; set;}
        public ICollection<ScheduleTransaction> ScheduleTransactions { get; set;}
    }
}
