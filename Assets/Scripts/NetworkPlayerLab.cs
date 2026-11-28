using Unity.Netcode;
using UnityEngine;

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

    private double nextAllowedTime;

    public override void OnNetworkSpawn()
    {
        Position.OnValueChanged += ApplyPosition;
        if (IsServer)
        {
            float x = (OwnerClientId % 2 == 0) ? -2f : 2f;
            Position.Value = new Vector3(x, 1f, 0f);
        }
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

    public void RequestStep(int dx, int dz)
    {
        if (!IsSpawned || !IsOwner) return;
        StepRpc(dx, dz);
    }

    [Rpc(SendTo.Server)]

    private void StepRpc(int dx, int dz,

    RpcParams rpcParams = default)
    {
        if (rpcParams.Receive.SenderClientId != OwnerClientId)
            return;
        if (Mathf.Abs(dx) > 1 || Mathf.Abs(dz) > 1)
            return;
        if (Mathf.Abs(dx) + Mathf.Abs(dz) != 1)
            return;

        double now = NetworkManager.ServerTime.Time;
        if (now < nextAllowedTime) return;
        nextAllowedTime = now + 0.15;

        Vector3 next = Position.Value + new Vector3(dx, 0f, dz);
        next.x = Mathf.Clamp(next.x, -4f, 4f);
        next.z = Mathf.Clamp(next.z, -4f, 4f);
        if (next == Position.Value) return;

        Position.Value = next;
        Steps.Value++;
        Debug.Log($"Server: pemain {OwnerClientId}, " +
        $"posisi {next}, langkah {Steps.Value}");
    }

    private void OnGUI()
    {
        if (!IsSpawned) return;
        if (Camera.main == null) return;

        Vector3 screen = Camera.main.WorldToScreenPoint(
        transform.position + Vector3.up * 1.5f);
        if (screen.z <= 0f) return;

        string label = $"ID {OwnerClientId} | langkah {Steps.Value}";
        GUI.Label(new Rect(screen.x - 80f,
        Screen.height - screen.y, 220f, 25f), label);
    }
}