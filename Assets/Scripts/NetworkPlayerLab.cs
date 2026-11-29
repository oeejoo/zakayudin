using Unity.Netcode;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class NetworkPlayerLab : NetworkBehaviour
{
    public NetworkVariable<Vector3> Position = new(
        Vector3.zero,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    public NetworkVariable<int> Steps = new(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    public NetworkVariable<int> Score = new(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    private double nextAllowedTime;
    private float localNextStepTime;

    // Empat posisi awal (sudut arena)
    private static readonly Vector3[] StartSlots =
    {
        new Vector3(-2f, 1f, -2f),
        new Vector3( 2f, 1f, -2f),
        new Vector3(-2f, 1f,  2f),
        new Vector3( 2f, 1f,  2f),
    };

    private Vector3 GetStartPosition()
    {
        return StartSlots[(int)(OwnerClientId % 4)];
    }

    private static bool IsMatchRunning()
    {
        return GameManagerLab.Instance != null
            && GameManagerLab.Instance.State.Value == GameState.Running;
    }

    public override void OnNetworkSpawn()
    {
        Position.OnValueChanged += ApplyPosition;
        if (IsServer) Position.Value = GetStartPosition();
        transform.position = Position.Value;
    }

    public override void OnNetworkDespawn()
    {
        Position.OnValueChanged -= ApplyPosition;
    }

    private void ApplyPosition(Vector3 before, Vector3 after)
    {
        transform.position = after;
    }

    // Dipanggil server saat pertandingan baru (slot = urutan pemain)
    public void ServerResetForMatch(int slot)
    {
        if (!IsServer) return;
        Position.Value = StartSlots[slot % StartSlots.Length];
        Steps.Value = 0;
        Score.Value = 0;
        nextAllowedTime = 0;
    }

    private void Update()
    {
        if (!IsSpawned || !IsOwner) return;
        if (!IsMatchRunning()) return;
        if (Time.time < localNextStepTime) return;

        int dx = 0;
        int dz = 0;

#if ENABLE_INPUT_SYSTEM
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.upArrowKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame) dz = 1;
            else if (keyboard.downArrowKey.wasPressedThisFrame || keyboard.sKey.wasPressedThisFrame) dz = -1;
            else if (keyboard.leftArrowKey.wasPressedThisFrame || keyboard.aKey.wasPressedThisFrame) dx = -1;
            else if (keyboard.rightArrowKey.wasPressedThisFrame || keyboard.dKey.wasPressedThisFrame) dx = 1;
        }
#else
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) dz = 1;
        else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) dz = -1;
        else if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) dx = -1;
        else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) dx = 1;
#endif

        if (dx != 0 || dz != 0)
        {
            localNextStepTime = Time.time + 0.16f;
            RequestStep(dx, dz);
        }
    }

    public void RequestStep(int dx, int dz)
    {
        if (!IsSpawned || !IsOwner) return;
        StepRpc(dx, dz);
    }

    [Rpc(SendTo.Server)]
    private void StepRpc(int dx, int dz, RpcParams rpcParams = default)
    {
        if (rpcParams.Receive.SenderClientId != OwnerClientId) return;
        if (!IsMatchRunning()) return;
        if (Mathf.Abs(dx) > 1 || Mathf.Abs(dz) > 1) return;
        if (Mathf.Abs(dx) + Mathf.Abs(dz) != 1) return;

        double now = NetworkManager.ServerTime.Time;
        if (now < nextAllowedTime) return;
        nextAllowedTime = now + 0.15;

        Vector3 next = Position.Value + new Vector3(dx, 0f, dz);
        next.x = Mathf.Clamp(next.x, -4f, 4f);
        next.z = Mathf.Clamp(next.z, -4f, 4f);
        if (next == Position.Value) return;

        Position.Value = next;
        Steps.Value++;
        GameManagerLab.Instance.TryCollect(this);
    }

    public void RequestReset()
    {
        if (!IsSpawned || !IsOwner) return;
        ResetRpc();
    }

    [Rpc(SendTo.Server)]
    private void ResetRpc(RpcParams rpcParams = default)
    {
        if (rpcParams.Receive.SenderClientId != OwnerClientId) return;
        if (IsMatchRunning()) return;
        Position.Value = GetStartPosition();
        Steps.Value = 0;
        Score.Value = 0;
    }

    private void OnGUI()
    {
        if (!IsSpawned) return;
        if (Camera.main == null) return;

        Vector3 screen = Camera.main.WorldToScreenPoint(
            transform.position + Vector3.up * 1.5f);
        if (screen.z <= 0f) return;

        string label = $"ID {OwnerClientId} | skor {Score.Value}";
        GUI.Label(new Rect(screen.x - 60f,
            Screen.height - screen.y, 220f, 25f), label);
    }
}