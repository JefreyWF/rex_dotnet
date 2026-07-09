using CyberSportsPortal.Data;
using CyberSportsPortal.Data.Model.Views;
using System.Collections.Generic;
using System.Linq;

namespace CyberSportsPortal.Core.Services;

public class TeamTasksService(CyberSportsContext context)
{
    private readonly CyberSportsContext _context = context;
    public int GetTeamIncomeForYear(int teamId, int year)
    {
        var team = _context.Teams.First(x => x.Id == teamId);
        int totalIncome = 0;

        if (team.TeamTournamentResults != null)
        {
            foreach (var result in team.TeamTournamentResults)
            {
                if (result.Tournament != null && result.Tournament.EndDate.Year == year)
                {
                    if (result.Tournament.TournamentPrizes != null)
                    {
                        foreach (var prize in result.Tournament.TournamentPrizes)
                        {
                            if (prize.Place == result.Place)
                            {
                                totalIncome += prize.Prize;
                                break;
                            }
                        }
                    }
                }
            }
        }
        return totalIncome;
    }
    public List<RatingView> GetNewRatings(List<MatchHistoryView> matches, List<RatingView> oldRatings)
    {
        return oldRatings;
    }
}