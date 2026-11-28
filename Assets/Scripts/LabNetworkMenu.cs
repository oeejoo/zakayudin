using Unity.Netcode;
using UnityEngine;

public class LabNetworkMenu : MonoBehaviour
{
    private string message = "";

    private void OnGUI()
    {
        var nm = NetworkManager.Singleton;
        if (nm == null) return;

        GUILayout.BeginArea(new Rect(10, 10, 310, 390),
                            GUI.skin.box);

        if (!nm.IsListening)
        {
            GUILayout.Label("Praktikum Multiplayer");
            if (GUILayout.Button("Mulai Host"))
                message = nm.StartHost()
                    ? "Host aktif" : "Host gagal dimulai";

            if (GUILayout.Button("Gabung sebagai Client"))
                message = nm.StartClient()
                    ? "Mencoba terhubung..." : "Client gagal dimulai";

            if (GUILayout.Button("Mulai Server"))
                message = nm.StartServer()
                    ? "Server aktif" : "Server gagal dimulai";
        }
        else
        {
            string mode = nm.IsHost ? "Host" :
                        nm.IsServer ? "Server" : "Client";
            GUILayout.Label("Mode: " + mode);

            if (nm.IsClient && !nm.IsConnectedClient)
                GUILayout.Label("Menunggu koneksi ke server...");
            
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
                if (GUILayout.Button("Maju (+Z)"))
                    player.RequestStep(0, 1);
                if (GUILayout.Button("Mundur (-Z)"))
                    player.RequestStep(0, -1);
                if (GUILayout.Button("Kiri (-X)"))
                    player.RequestStep(-1, 0);
                if (GUILayout.Button("Kanan (+X)"))
                    player.RequestStep(1, 0);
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