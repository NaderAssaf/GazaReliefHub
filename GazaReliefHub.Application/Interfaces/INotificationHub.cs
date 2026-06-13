namespace GazaReliefHub.Application.Interfaces
{
    public interface INotificationHub
    {
        Task ReceiveNotification(object message);
    }
}