namespace Comments.Models;

public class Comment {
    public Guid Id { get; } = new Guid();
    public DateTime Added { get; } = DateTime.UtcNow;
    public Guid AuthorId { get; set; }
    public string Text { get; set; }
    public Guid? ThreadId { get; set; }
    public IList<Guid> Replies { get; } = new();
    public bool IsDeleted { get; set; } = false;

    public Comment(Guid authorId, string text, Guid? threadId = null)
    {
        AuthorId = authorId;
        ThreadId = threadId;
        Text = text;
    }
}