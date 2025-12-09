using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3.Observers
{
    public class SourceChange
    {
        protected event EventHandler<ChangesEventArgs> OnChange = null!;

        public void Notify(object sender, ChangesEventArgs args)
        {
            OnChange?.Invoke(sender, args);
        }
        public void Attach(IUpdate e)
        {
            OnChange += e.OnNotified;
        }
        public void Detach(IUpdate e)
        {
            OnChange -= e.OnNotified;
        }
    }
}
