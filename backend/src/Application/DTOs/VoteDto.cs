namespace StackOverflowClone.Application.DTOs;

public class VoteDto
{
    public int VoteType { get; set; } // 1 for upvote, -1 for downvote
}

public class VoteResultDto
{
    public int TotalVotes { get; set; }
    public string Message { get; set; } = string.Empty;
}
