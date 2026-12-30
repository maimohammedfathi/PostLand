using PostLandApplication.Mappings;
using MediatR;
using PostLandApplication.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostLandApplication.Features.Posts.Queries.GetPostList
{
    public class GetPostListQueryHandler : IRequestHandler<GetPostListQuery, List<GetPostListViewModel>>
    {
        private readonly IPostRepository _postRepository;

        public GetPostListQueryHandler(IPostRepository postRepository)
        {
            _postRepository=postRepository;
        }

        public async Task<List<GetPostListViewModel>> Handle(GetPostListQuery request, CancellationToken cancellationToken)
        {
            var allPost = await _postRepository.GetAllPostsAsync(true);
            return allPost.Select(post => post.ToListViewModel()).ToList();
        }
    }
}
