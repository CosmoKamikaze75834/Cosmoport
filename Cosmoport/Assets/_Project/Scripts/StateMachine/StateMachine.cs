using System;
using System.Collections.Generic;

public class StateMachine<TStateType> where TStateType : struct, Enum
{
    private readonly Dictionary<TStateType, IState> _states = new Dictionary<TStateType, IState>();

    private IState _currentState;

    public void AddState(TStateType stateType, IState state)
    {
        if (state == null)
            throw new ArgumentNullException(nameof(state));

        _states.Add(stateType, state);
    }

    public void ChangeState(TStateType stateType)
    {
        IState nextState = _states[stateType];

        _currentState?.Exit();

        _currentState = nextState;

        _currentState.Enter();
    }

    public void Update()
    {
        _currentState?.Update();
    }

    public bool IsCurrentState(TStateType stateType)
    {
        return _states.TryGetValue(stateType, out IState state) && _currentState == state;
    }
}