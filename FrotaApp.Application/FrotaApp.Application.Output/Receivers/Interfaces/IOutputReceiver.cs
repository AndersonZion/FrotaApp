using FrotaApp.Application.Shared.Interfaces;

namespace FrotaApp.Application.Output.Receivers.Interfaces
{
    public interface IOutputReceiver<in T, out W>
       where W : IApiResponse
    {
        W Action(T query);
    }
}
