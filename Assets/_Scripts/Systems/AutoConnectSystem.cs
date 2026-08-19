using Unity.Entities;
using Unity.NetCode;
using Unity.Networking.Transport;

[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
public partial struct AutoConnectSystem : ISystem
{
    private bool hasConnected;

    public void OnUpdate(ref SystemState state)
    {
        if (hasConnected) return;
        hasConnected = true;

        var ep = NetworkEndpoint.LoopbackIpv4.WithPort(7979);
        var connectEntity = state.EntityManager.CreateEntity(typeof(NetworkStreamRequestConnect));
        state.EntityManager.SetComponentData(connectEntity, new NetworkStreamRequestConnect { Endpoint = ep });
    }
}