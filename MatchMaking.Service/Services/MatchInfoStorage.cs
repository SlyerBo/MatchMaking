namespace MatchMaking.Service.Services;

public record MatchInfo(string MatchId, List<string> UserIds);

public class MatchInfoStorage
{
    private readonly Dictionary<string, MatchInfo> _userMatches = new();

    public void AddMatch(MatchInfo matchInfo)
    {
        foreach (var userId in matchInfo.UserIds)
        {
            _userMatches[userId] = matchInfo;
        }
    }

    public MatchInfo? GetMatchByUserId(string userId)
    {
        return _userMatches.TryGetValue(userId, out var matchInfo) ? matchInfo : null;
    }
}