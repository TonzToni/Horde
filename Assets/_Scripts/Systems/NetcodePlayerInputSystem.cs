using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using UnityEngine;
using UnityEngine.InputSystem;

[UpdateInGroup(typeof(GhostInputSystemGroup))]
partial struct NetcodePlayerInputSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<NetworkStreamInGame>();
        state.RequireForUpdate<NetcodePlayerInput>();
    }

    public void OnUpdate(ref SystemState state)
    {
        float cameraYaw = 0f;
        if (Camera.main != null)
        {
            cameraYaw = Camera.main.transform.eulerAngles.y;
        }

        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        float2 inputVector = float2.zero;
        bool jump = false;

        // Read WASD keys
        if (keyboard.wKey.isPressed) inputVector.y = +1f;
        if (keyboard.sKey.isPressed) inputVector.y = -1f;
        if (keyboard.aKey.isPressed) inputVector.x = -1f;
        if (keyboard.dKey.isPressed) inputVector.x = +1f;

        // Normalize so walking diagonally isn't twice as fast
        if (math.lengthsq(inputVector) > 0)
        {
            inputVector = math.normalize(inputVector);
        }

        jump = keyboard.spaceKey.IsActuated();

        foreach (RefRW<NetcodePlayerInput> netcodePlayerInput 
        in SystemAPI.Query<RefRW<NetcodePlayerInput>>().WithAll<GhostOwnerIsLocal>())
        {
            netcodePlayerInput.ValueRW.inputVector = inputVector;
            netcodePlayerInput.ValueRW.lookYaw = cameraYaw;
            netcodePlayerInput.ValueRW.jump = jump;
        }
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }
}
