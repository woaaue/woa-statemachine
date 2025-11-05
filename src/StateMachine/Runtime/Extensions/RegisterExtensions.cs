#if WOA_CONTAINER
using Woa.Container;
using System;

namespace Woa.StateMachine
{
    public static class RegisterExtensions
    {
        public static void RegisterStateMachine<TTrigger>(this IBaseDIService diService, IDIContainer container)
            where TTrigger : Enum
        {
            diService.RegisterFactory<IState<TTrigger>>(container);
            diService.RegisterTransient<IStateMachine<TTrigger>, ContainerStateMachine<TTrigger>>();
        }
    }
}
#endif