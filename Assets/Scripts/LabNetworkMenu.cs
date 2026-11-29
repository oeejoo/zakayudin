using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.UI;

public class LabNetworkMenu : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private TMP_InputField ipInputField;
    [SerializeField] private TMP_InputField portInputField;
    [SerializeField] private Button hostButton;
    [SerializeField] private Button clientButton;
    [SerializeField] private TMP_Text statusText;

    private string message = "";

    private void Start()
    {
        if (ipInputField != null && string.IsNullOrEmpty(ipInputField.text))
            ipInputField.text = "192.168.1.18";
        if (portInputField != null && string.IsNullOrEmpty(portInputField.text))
            portInputField.text = "7777";

        if (hostButton != null)
            hostButton.onClick.AddListener(OnStartHost);
        if (clientButton != null)
            clientButton.onClick.AddListener(OnStartClient);
    }

    private void Update()
    {
        var nm = NetworkManager.Singleton;
        if (nm == null) return;

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(!nm.IsListening);

        if (!nm.IsListening && !string.IsNullOrEmpty(nm.DisconnectReason))
        {
            string reasonMsg = "Ditolak: " + nm.DisconnectReason;
            if (statusText != null) statusText.text = reasonMsg;
            message = reasonMsg;
        }
    }

    private void OnStartHost()
    {
        var nm = NetworkManager.Singleton;
        if (nm == null) return;

        string ip = ipInputField != null ? ipInputField.text : "192.168.1.18";
        string portStr = portInputField != null ? portInputField.text : "7777";

        if (!ushort.TryParse(portStr, out ushort port))
        {
            string err = "Port tidak valid";
            if (statusText != null) statusText.text = err;
            message = err;
            return;
        }

        var transport = nm.GetComponent<UnityTransport>();
        if (transport != null)
        {
            transport.SetConnectionData(ip, port, "0.0.0.0");
        }

        bool success = nm.StartHost();
        string res = success ? "Host aktif" : "Host gagal dimulai";
        if (statusText != null) statusText.text = res;
        message = res;
    }

    private void OnStartClient()
    {
        var nm = NetworkManager.Singleton;
        if (nm == null) return;

        string ip = ipInputField != null ? ipInputField.text : "192.168.1.18";
        string portStr = portInputField != null ? portInputField.text : "7777";

        if (string.IsNullOrEmpty(ip))
        {
            string err = "IP tidak boleh kosong";
            if (statusText != null) statusText.text = err;
            message = err;
            return;
        }

        if (!ushort.TryParse(portStr, out ushort port))
        {
            string err = "Port tidak valid";
            if (statusText != null) statusText.text = err;
            message = err;
            return;
        }

        var transport = nm.GetComponent<UnityTransport>();
        if (transport != null)
        {
            transport.SetConnectionData(ip, port);
        }

        bool success = nm.StartClient();
        string res = success ? "Mencoba terhubung..." : "Client gagal dimulai";
        if (statusText != null) statusText.text = res;
        message = res;
    }

    private void OnGUI()
    {
        var nm = NetworkManager.Singleton;
        if (nm == null || !nm.IsListening) return;

        GUILayout.BeginArea(new Rect(10, 10, 320, 640), GUI.skin.box);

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

        GUILayout.Label(message);
        GUILayout.EndArea();
    }
}