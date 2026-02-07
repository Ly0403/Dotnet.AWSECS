using Refit;

namespace Dotnet.AWSECS;

public interface IBaseApi
{
    [Get("/posts")]
    Task<List<Post>> GetPostsAsync();

    [Get("/posts/{id}")]
    Task<Post> GetPostByIdAsync(int id);
}
