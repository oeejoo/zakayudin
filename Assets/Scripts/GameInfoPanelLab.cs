using Unity.Netcode;
using UnityEngine;

public static class GameInfoPanelLab
{
    public static void Draw(NetworkManager nm)
    {
        var gm = GameManagerLab.Instance;
        if (gm == null)
        {
            GUILayout.Label("Menunggu data permainan...");
            return;
        }

        string status = gm.State.Value switch
        {
            GameState.Waiting => "Menunggu dimulai",
            GameState.Running => "Berjalan",
            _ => "Selesai"
        };
        GUILayout.Label("Status: " + status);
        GUILayout.Label("Waktu: " + gm.RemainingSeconds.Value + " detik");

        GUILayout.Label("--- Papan Skor ---");
        var players = UnityEngine.Object.FindObjectsByType<NetworkPlayerLab>(
            FindObjectsSortMode.None);
        System.Array.Sort(players,
            (a, b) => b.Score.Value.CompareTo(a.Score.Value));

        foreach (var p in players)
            GUILayout.Label($"Pemain ID {p.OwnerClientId}"
                + (p.IsOwner ? " (Anda)" : "") + " : " + p.Score.Value);

        if (gm.State.Value == GameState.Finished)
        {
            GUILayout.Label("=== HASIL AKHIR ===");
            foreach (var line in gm.Ranking.Value.ToString().Split('|'))
                GUILayout.Label(line);

            if (gm.IsDraw.Value)
                GUILayout.Label("Juara 1 seri");
            else if (gm.WinnerId.Value == (int)nm.LocalClientId)
                GUILayout.Label("ANDA JUARA 1");
            else
                GUILayout.Label("Juara 1: Pemain ID " + gm.WinnerId.Value);
        }
    }
}