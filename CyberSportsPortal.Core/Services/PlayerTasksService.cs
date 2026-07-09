using CyberSportsPortal.Data.Model.Views;
using System.Collections.Generic;

namespace CyberSportsPortal.Core.Services;

public class PlayerTasksService
{
    public List<PlayerView> FilterPlayers(List<PlayerView> players, string filter)
    {
        if (players == null || string.IsNullOrWhiteSpace(filter))
        {
            return players;
        }

        List<PlayerView> filteredPlayers = new List<PlayerView>();
        string lowerFilter = filter.ToLower();

        foreach (var player in players)
        {
            if (player.NickName != null && player.NickName.ToLower().Contains(lowerFilter))
            {
                filteredPlayers.Add(player);
            }
            else if (player.CombinedName != null && player.CombinedName.ToLower().Contains(lowerFilter))
            {
                filteredPlayers.Add(player);
            }
        }

        return filteredPlayers;
    }
}