using Blog.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Domain.Entities
{
    // AuthorProfile dememizin sebebi, yazarlığın bir kullanıcı kimliği değil, kullanıcıya bağlı bir yayıncı profili olmasıdır. *csedef
    public class AuthorProfile : AuditableEntity
    {
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        public string DisplayName { get; set; } = null!;
        public string? Bio { get; set; }
        public string? AvatarUrl { get; set; }

        public string? LinkedInUrl { get; set; }
        public string? InstagramUrl { get; set; }

        public ICollection<Post> Posts { get; set; } = new List<Post>();
    }
}
