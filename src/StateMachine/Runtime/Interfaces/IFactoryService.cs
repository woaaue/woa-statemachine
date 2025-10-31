using System;

namespace Woa.StateMachine
{
    public interface IStatesFactoryService<TService>
    {
        TService GetService(Type serviceType);
    }
}