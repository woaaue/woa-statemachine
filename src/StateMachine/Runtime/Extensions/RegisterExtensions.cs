using System;

#if WOA_CONTAINER
using Woa.Container;
#endif

namespace Woa.StateMachine
{
    public static class RegisterExtensions
    {
#if WOA_CONTAINER
        public static void RegisterStateMachine<TTrigger>(this IBaseDIService diService, IDIContainer container)
            where TTrigger : Enum
        {
            diService.RegisterFactory<IState<TTrigger>>(container);
            diService.RegisterTransient<IStateMachine<TTrigger>, StateMachine<TTrigger>>();
        }
#endif
    }
}