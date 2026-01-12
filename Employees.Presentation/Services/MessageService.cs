using Employees.Presentation.Interfaces;
using System.Windows;

namespace Employees.Presentation.Services
{
    public class MessageService : IMessageService
    {
        public Task ShowMessageAsync(string message, string title = "", MessageType type = MessageType.Info)
        {
            MessageBoxImage icon = type switch
            {
                MessageType.Info => MessageBoxImage.Information,
                MessageType.Warning => MessageBoxImage.Warning,
                MessageType.Error => MessageBoxImage.Error,
                _ => MessageBoxImage.None
            };

            MessageBox.Show(message, title, MessageBoxButton.OK, icon);
            return Task.CompletedTask;
        }
    }
}
