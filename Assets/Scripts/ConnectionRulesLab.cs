using Unity.Netcode;
using UnityEngine;

public class ConnectionRulesLab : MonoBehaviour
{
    public int maxPlayers = 4;

    private void Start()
    {
        var nm = NetworkManager.Singleton;
        if (nm == null) return;
        nm.NetworkConfig.ConnectionApproval = true;
        nm.ConnectionApprovalCallback = Approve;
    }

    private void Approve(
        NetworkManager.ConnectionApprovalRequest request,
        NetworkManager.ConnectionApprovalResponse response)
    {
        var nm = NetworkManager.Singleton;
        bool full = nm.ConnectedClientsIds.Count >= maxPlayers;
        bool running = GameManagerLab.Instance != null
            && GameManagerLab.Instance.State.Value == GameState.Running;

        response.Approved = !full && !running;
        response.CreatePlayerObject = response.Approved;
        response.Pending = false;

        if (!response.Approved)
            response.Reason = full ? "Room penuh" : "Pertandingan sedang berjalan";
    }
}