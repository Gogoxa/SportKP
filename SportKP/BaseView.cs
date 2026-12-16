using SportKP.Models;
using System.Windows.Controls;

namespace SportKP
{
    public abstract class BaseView
    {
        protected User User { get; }
        protected BaseView(User user) => User = user;
    }
}