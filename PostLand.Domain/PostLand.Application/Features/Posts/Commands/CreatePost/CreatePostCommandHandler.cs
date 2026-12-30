using PostLandApplication.Mappings;
using FluentValidation;
using MediatR;
using PostLand.Domain;
using PostLandApplication.Interfaces;

namespace PostLandApplication.Features.Posts.Commands.CreatePost
{
    public class CreatePostCommandHandler : IRequestHandler<CreatePostCommand, Guid>
    {
        private readonly IPostRepository _postRepository;
        private readonly IGRepository<Category> _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreatePostCommandHandler(IPostRepository postRepository, IGRepository<Category> categoryRepository, IUnitOfWork unitOfWork)
        {
            _postRepository = postRepository;
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(CreatePostCommand request, CancellationToken cancellationToken)
        {
            await new CreateCommandValidator().ValidateAndThrowAsync(request, cancellationToken);

            if (await _categoryRepository.GetByIdAsync(request.CategoryId) == null)
                throw new ValidationException($"Category '{request.CategoryId}' does not exist.");

            try
            {
                Post post = request.ToPost();
                post = await _postRepository.AddAsync(post);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                return post.Id;
            }
            catch (Exception)
            {
                await _unitOfWork.RollBackAsync();
                throw;
            }
        }
    }
}
