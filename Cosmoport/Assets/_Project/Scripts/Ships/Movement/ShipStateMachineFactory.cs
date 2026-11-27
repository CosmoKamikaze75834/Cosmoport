using UnityEngine;

public class ShipStateMachineFactory
{
    public StateMachine<ShipStateType> Create(Transform transform, float movementSpeed, float rotationSpeed, 
        out ShipRotationState rotationState, out ShipMovingState movingState, out ShipLandingState landingState)
    {
        ShipRotator shipRotator = new ShipRotator(transform, rotationSpeed);

        rotationState = new ShipRotationState(transform, shipRotator);
        movingState = new ShipMovingState(transform, movementSpeed, shipRotator);
        landingState = new ShipLandingState(transform, movementSpeed, shipRotator);

        StateMachine<ShipStateType> stateMachine = new StateMachine<ShipStateType>();

        stateMachine.AddState(ShipStateType.Idle, new ShipIdleState());
        stateMachine.AddState(ShipStateType.Rotation, rotationState);
        stateMachine.AddState(ShipStateType.Moving, movingState);
        stateMachine.AddState(ShipStateType.Landing, landingState);
        stateMachine.AddState(ShipStateType.Landed, new ShipLandedState());

        return stateMachine;
    }
}