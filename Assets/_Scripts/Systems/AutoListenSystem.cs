using Unity.Entities;
using Unity.NetCode;
using Unity.Networking.Transport;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
public partial struct AutoListenSystem : ISystem
{
    private bool hasListened;

    public void OnUpdate(ref SystemState state)
    {
        if (hasListened) return;
        hasListened = true;

        var ep = NetworkEndpoint.AnyIpv4.WithPort(7979);
        var listenEntity = state.EntityManager.CreateEntity(typeof(NetworkStreamRequestListen));
        state.EntityManager.SetComponentData(listenEntity, new NetworkStreamRequestListen { Endpoint = ep });
    }
}