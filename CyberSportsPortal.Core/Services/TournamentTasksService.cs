using CyberSportsPortal.Data.Entities;
using CyberSportsPortal.Data.Model.Enums;
using CyberSportsPortal.Data.Model.Views;
using System;
using System.Collections.Generic;

namespace CyberSportsPortal.Core.Services;

public class TournamentTasksService
{
    public string GetTournamentStatus(Tournament tournament)
    {
        if (tournament == null)
        {
            return string.Empty;
        }

        DateTimeOffset currentDate = DateTimeOffset.UtcNow;

        if (currentDate < tournament.StartDate)
        {
            return "Не начался";
        }

        if (currentDate > tournament.EndDate)
        {
            return "Окончен";
        }

        return "В процессе";
    }

    public int GetPlayersFromCountryCount(List<Player> players, Country country)
    {
        if (players == null)
        {
            return 0;
        }

        int count = 0;

        foreach(var player in players)
        {
            if (player.Country == country)
            {
                count++;
            }
        }

        return count;
    }

    public string GetTeamParticipantsNameString(List<string> teamNames)
    {
        if (teamNames == null || teamNames.Count == 0)
        {
            return string.Empty;
        }

        return string.Join(", ", teamNames);
    }

    public int ComparePrizes(string prizeA, string prizeB)
    {
        string cleanA = prizeA.Replace(" ", "").Replace("₽", "");
        string cleanB = prizeB.Replace(" ", "").Replace("₽", "");

        decimal.TryParse(cleanA, out decimal valA);
        decimal.TryParse(cleanB, out decimal valB);

        if (valA > valB)
        {
            return 1;
        }
        else if (valA < valB)
        {
            return -1;
        }
        else
        {
            return 0;
        }
    }

    public Dictionary<int, decimal> GetTournamentVictoryProbabilities(List<TeamWithVictoryProbabilities> teams, Dictionary<int, int> standings)
    {
        return new Dictionary<int, decimal>();
    }
}