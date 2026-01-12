namespace Employees.Presentation.Interfaces
{
    public enum MessageType
    {
        Info,
        Warning,
        Error
    }

    public interface IMessageService
    {
        Task ShowMessageAsync(string message, string title = "", MessageType type = MessageType.Info);
    }
}


