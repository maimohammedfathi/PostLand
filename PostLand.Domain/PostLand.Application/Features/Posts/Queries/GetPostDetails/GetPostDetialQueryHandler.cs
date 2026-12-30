using PostLandApplication.Mappings;
using MediatR;
using PostLandApplication.Interfaces;

namespace PostLandApplication.Features.Posts.Queries.GetPostDetails
{
    public class GetPostDetailQueryHandler : IRequestHandler<GetPostDetailsQuery, GetPostDetialViewModel>
    {
        private readonly IPostRepository _postRepository;

        public GetPostDetailQueryHandler(IPostRepository postRepository)
        {
            _postRepository = postRepository;
        }
        public async Task<GetPostDetialViewModel> Handle(GetPostDetailsQuery request, CancellationToken cancellationToken)
        {
            var Post = await _postRepository.GetPostByIdAsync(request.PostId, true)
                ?? throw new PostLandApplication.Exceptions.NotFoundException("Post", request.PostId);

            return Post.ToDetailViewModel();
        }
    }
}
