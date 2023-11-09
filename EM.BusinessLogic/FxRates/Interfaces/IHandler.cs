namespace EM.BusinessLogic.FxRates.Interfaces
{
    public interface IHandler<T> where T : class
    {
        IHandler<T> SetSuccessor(IHandler<T> successor);
        void Handle(T request);
    }
}
