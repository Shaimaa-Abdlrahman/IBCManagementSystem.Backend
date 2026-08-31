using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Identity
{
    public class RefreshToken
    {
        public int Id { get; set; }
        public string Token { get; set; }          // الـ Refresh Token نفسه
        public string JwtId { get; set; }          // معرف JWT المرتبط به
        public bool IsUsed { get; set; }           // هل استخدم (Rotation)
        public bool IsRevoked { get; set; }        // هل ألغي
        public DateTime AddedDate { get; set; }
        public DateTime ExpiryDate { get; set; }   // مثلاً بعد 7 أيام

        // علاقة
        public string UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser User { get; set; }
    }
}
