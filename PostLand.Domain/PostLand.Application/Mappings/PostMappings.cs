using PostLand.Domain;
using PostLandApplication.Features.Posts.Commands.CreatePost;
using PostLandApplication.Features.Posts.Commands.UpdatePost;
using PostLandApplication.Features.Posts.Queries.GetPostDetails;
using PostLandApplication.Features.Posts.Queries.GetPostList;

namespace PostLandApplication.Mappings
{
    /// <summary>Converts between the entities and the models used by commands and queries.</summary>
    public static class PostMappings
    {
        public static Post ToPost(this CreatePostCommand command) => new()
        {
            Title = command.Title,
            ImageUrl = command.ImageUrl,
            Content = command.Content,
            CategoryId = command.CategoryId
        };

        public static void ApplyTo(this UpdatePostCommand command, Post post)
        {
            post.Title = command.Title;
            post.ImageUrl = command.ImageUrl;
            post.Content = command.Content;
            post.CategoryId = command.CategoryId;
        }

        public static GetPostListViewModel ToListViewModel(this Post post) => new()
        {
            Id = post.Id,
            Title = post.Title,
            ImageUrl = post.ImageUrl,
            Category = post.Category?.ToDto()
        };

        public static GetPostDetialViewModel ToDetailViewModel(this Post post) => new()
        {
            Id = post.Id,
            Title = post.Title,
            ImageUrl = post.ImageUrl,
            Content = post.Content,
            Category = post.Category?.ToDto()
        };

        public static CategoryDTO ToDto(this Category category) => new()
        {
            Id = category.Id,
            Name = category.Name
        };
    }
}
