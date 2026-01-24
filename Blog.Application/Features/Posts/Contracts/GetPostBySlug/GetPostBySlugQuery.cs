using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Application.Features.Posts.Contracts.GetPostBySlug
{
    public sealed record GetPostBySlugQuery(string Slug);

}
