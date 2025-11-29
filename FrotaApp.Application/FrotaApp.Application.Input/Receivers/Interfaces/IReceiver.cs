
using FrotaApp.Application.Shared.Interfaces;

namespace FrotaApp.Application.Input.Receivers.Interfaces
{
    public interface IReceiver<in T, out W> 
    where T : ICommand 
    where W : IApiResponse
    {
        W Action(T command);
    }
}