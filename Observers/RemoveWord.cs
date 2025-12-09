using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3.Observers
{
    public class RemoveWord
    {
        public event EventHandler<RemoveWordEventArgs> OnRemoveWord = null!;

        public void OnRemove(int count)
        {
            OnRemoveWord?.Invoke(this, new RemoveWordEventArgs { Count = count });
        }
        public void Attach(IRemoveWord wordCounter)
        {
            OnRemoveWord += wordCounter.OnRemoveWord;
        }
        public void Detach(IRemoveWord wordCounter)
        {
            OnRemoveWord -= wordCounter.OnRemoveWord;
        }
    }
}
