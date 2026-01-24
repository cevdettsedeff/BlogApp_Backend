using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Application.Contracts.Paging
{
    public sealed record PagedRequest(int Page = 1, int PageSize = 12);

}
