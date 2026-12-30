using PostLandApplication.Mappings;
using FluentValidation;
using MediatR;
using PostLand.Domain;
using PostLandApplication.Exceptions;
using PostLandApplication.Interfaces;

namespace PostLandApplication.Features.Posts.Commands.UpdatePost
{
    public class UpdatePostCommandHandler : IRequestHandler<UpdatePostCommand>
    {
        private readonly IPostRepository _postRepository;
        private readonly IGRepository<Category> _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdatePostCommandHandler(IPostRepository postRepository, IGRepository<Category> categoryRepository, IUnitOfWork unitOfWork)
        {
            _postRepository = postRepository;
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(UpdatePostCommand request, CancellationToken cancellationToken)
        {
            await new UpdateCommandValidator().ValidateAndThrowAsync(request, cancellationToken);

            var post = await _postRepository.GetByIdAsync(request.Id)
                ?? throw new NotFoundException("Post", request.Id);

            if (await _categoryRepository.GetByIdAsync(request.CategoryId) == null)
                throw new ValidationException($"Category '{request.CategoryId}' does not exist.");

            try
            {
                request.ApplyTo(post);
                await _postRepository.UpdateAsync(post);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();
            }
            catch (Exception)
            {
                await _unitOfWork.RollBackAsync();
                throw;
            }
        }
    }
}
