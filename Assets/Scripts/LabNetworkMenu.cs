using Unity.Netcode;
using UnityEngine;

public class LabNetworkMenu : MonoBehaviour
{
    private string message = "";

    private void OnGUI()
    {
        var nm = NetworkManager.Singleton;
        if (nm == null) return;

        GUILayout.BeginArea(new Rect(10, 10, 320, 640), GUI.skin.box);

        if (!nm.IsListening)
        {
            GUILayout.Label("Game Kumpulkan Sphere");

            if (GUILayout.Button("Mulai Host"))
                message = nm.StartHost()
                    ? "Host aktif" : "Host gagal dimulai";
            if (GUILayout.Button("Gabung sebagai Client"))
                message = nm.StartClient()
                    ? "Mencoba terhubung..." : "Client gagal dimulai";

            if (!string.IsNullOrEmpty(nm.DisconnectReason))
                GUILayout.Label("Ditolak: " + nm.DisconnectReason);
        }
        else
        {
            GUILayout.Label("Mode: " + (nm.IsHost ? "Host" : "Client"));

            if (nm.IsClient && !nm.IsConnectedClient)
                GUILayout.Label("Menunggu koneksi ke server...");

            GameInfoPanelLab.Draw(nm);

            NetworkPlayerLab player = null;
            if (nm.IsClient && nm.IsConnectedClient)
            {
                var obj = nm.SpawnManager.GetLocalPlayerObject();
                if (obj != null)
                    player = obj.GetComponent<NetworkPlayerLab>();
            }

            if (player != null)
            {
                GUILayout.Label("Gerakkan pemain milik Anda");
                if (GUILayout.Button("Maju (+Z)")) player.RequestStep(0, 1);
                if (GUILayout.Button("Mundur (-Z)")) player.RequestStep(0, -1);
                if (GUILayout.Button("Kiri (-X)")) player.RequestStep(-1, 0);
                if (GUILayout.Button("Kanan (+X)")) player.RequestStep(1, 0);
            }

            var gm = GameManagerLab.Instance;
            if (nm.IsServer && gm != null && gm.State.Value != GameState.Running)
            {
                string label = gm.State.Value == GameState.Finished
                    ? "Mulai Ulang Pertandingan" : "Mulai Pertandingan";
                if (GUILayout.Button(label))
                    message = gm.StartMatch()
                        ? "Pertandingan dimulai"
                        : "Butuh minimal 2 pemain terhubung";
            }

            if (GUILayout.Button("Putuskan / Hentikan"))
            {
                nm.Shutdown();
                message = "Sesi dihentikan";
            }
        }

        GUILayout.Label(message);
        GUILayout.EndArea();
    }
}