using Unity.Entities;
using Unity.NetCode;
using Unity.Networking.Transport;
using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    void Start()
    {
        // Server: start listening
        var serverWorld = ClientServerBootstrap.ServerWorld;
        if (serverWorld != null)
        {
            var ep = NetworkEndpoint.AnyIpv4.WithPort(7979);
            var listenEntity = serverWorld.EntityManager.CreateEntity(typeof(NetworkStreamRequestListen));
            serverWorld.EntityManager.SetComponentData(listenEntity, new NetworkStreamRequestListen { Endpoint = ep });
        }

        // Client: connect
        var clientWorld = ClientServerBootstrap.ClientWorld;
        if (clientWorld != null)
        {
            var ep = NetworkEndpoint.LoopbackIpv4.WithPort(7979);
            var connectEntity = clientWorld.EntityManager.CreateEntity(typeof(NetworkStreamRequestConnect));
            clientWorld.EntityManager.SetComponentData(connectEntity, new NetworkStreamRequestConnect { Endpoint = ep });
        }
    }
}