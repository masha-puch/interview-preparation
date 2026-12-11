using Comment = Comments.Models;

namespace Comments.Services;

public interface ICommentService
{
    Comment AddComment(Guid threadId, Guid authorId, string text);
    Comment Reply(Guid commentId, Guid authorId, string text);
    Comment Edit(Guid commentId, Guid authorId, string text);
    Comment Delete(Guid commentId, Guid authorId);
    Comment GetThread(Guid threadId);
}