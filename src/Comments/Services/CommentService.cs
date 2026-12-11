using System.Net.NetworkInformation;

namespace Comments.Services;

public class CommentService : ICommentService
{
    private readonly Dictionary<Guid, Comments> _comments = new();
    private readonly Dictionary<Guid, Guid> _threads = new();

    public Comment AddComment(Guid threadId, Guid authorId, string text)
    {
        if (_threads.Contains(threadId))
        {
            throw;
        }

        return new Comment(authorId, text, threadId);
    }

    public Comment Reply(Guid commentId, Guid authorId, string text)
    {
        if (!_comments.Contains(commentId))
        {
          throw;  
        }

        var reply = new Comment(authorId, text);
        _comments[commentId].Replies.Add(reply);
        return reply;
    }

    public Comment Edit(Guid commentId, Guid authorId, string text)
    {
        if (!_comments.Contains(commentId))
        {
          throw;  
        }

        var comment = _comments[commentId];
        if (comment.AuthorId != authorId)
        {
            throw;
        }

        comment.Text = text;
        return comment;
        
    }

    public Comment Delete(Guid commentId, Guid authorId)
    {
        if (!_comments.Contains(commentId))
        {
          throw;  
        }

        var comment = _comments[commentId];
        if (comment.AuthorId != authorId)
        {
            throw;
        }

        comment.IsDeleted = true;
        return comment;
    }

    public Comment GetThread(Guid threadId)
    {
        if (_threads.Contains(threadId))
        {
            throw;
        }

        return _threads[threadId];
    }
}