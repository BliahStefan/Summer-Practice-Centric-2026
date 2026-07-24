using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Infrastructure.Repositories
{
    public class CommentRepository : RepositoryBase<RecipeCommentEntity>, ICommentRepository
    {
        public CommentRepository(MyDbContext context) : base(context)
        {

        }
    }
}
