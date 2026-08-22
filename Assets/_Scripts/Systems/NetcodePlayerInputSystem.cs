using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using UnityEngine;

[UpdateInGroup(typeof(GhostInputSystemGroup))]
public partial class NetcodePlayerInputSystem : SystemBase
{
    private PlayerInputActions _inputActions;

    protected override void OnCreate()
    {
        _inputActions = new PlayerInputActions();
        _inputActions.Enable();
    }

    protected override void OnDestroy()
    {
        _inputActions?.Disable();
    }

    protected override void OnUpdate()
    {
        float cameraYaw = 0f;
        if (Camera.main != null)
        {
            cameraYaw = Camera.main.transform.eulerAngles.y;
        }

        Vector2 moveVector = _inputActions.Player.Move.ReadValue<Vector2>();
        bool jumpPressed = _inputActions.Player.Jump.WasPressedThisFrame();

        foreach (RefRW<NetcodePlayerInput> netcodePlayerInput 
        in SystemAPI.Query<RefRW<NetcodePlayerInput>>().WithAll<GhostOwnerIsLocal>())
        {
            float2 dotsMoveInput = new float2(moveVector.x, moveVector.y);
            
            netcodePlayerInput.ValueRW.inputVector = dotsMoveInput;

            if (jumpPressed)
            {
                netcodePlayerInput.ValueRW.jump.Set();
            }
            
            netcodePlayerInput.ValueRW.lookYaw = cameraYaw;
        }
    }
}
