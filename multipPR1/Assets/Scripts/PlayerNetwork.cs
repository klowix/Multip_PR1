using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public class PlayerNetwork : NetworkBehaviour
{
    // Никнейм: Читают все, пишет только Сервер.
    // FixedString32Bytes - специальный тип строки для сети (максимум 32 байта).
    public NetworkVariable<FixedString32Bytes> Nickname = new(
        default,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    // Здоровье: Читают все, пишет только Сервер.
    public NetworkVariable<int> HP = new(
        100, // Стартовое здоровье
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    // Этот метод вызывается автоматически, когда объект появляется в сети
    public override void OnNetworkSpawn()
    {
        // IsOwner означает, что этот скрипт выполняется у того, кто управляет этой капсулой
        if (IsOwner)
        {
            // Мы берем ник из нашего ConnectionUI и отправляем на сервер
            SubmitNicknameServerRpc(ConnectionUI.PlayerNickname);
        }
    }

    // [ServerRpc] означает, что этот метод клиент "просит" выполнить на сервере.
    // RequireOwnership = false разрешает вызывать этот метод при старте
    [ServerRpc(RequireOwnership = false)]
    private void SubmitNicknameServerRpc(string nickname, ServerRpcParams rpcParams = default)
    {
        // Проверяем на пустую строку. Если пусто - даем стандартное имя.
        string safeValue = string.IsNullOrWhiteSpace(nickname) ? $"Player_{OwnerClientId}" : nickname.Trim();

        // Записываем ник. Т.к. это NetworkVariable, он АВТОМАТИЧЕСКИ отправится всем клиентам!
        Nickname.Value = safeValue;
    }
}