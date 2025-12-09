using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3.Observers
{
    public interface IRemoveWord
    {
        void OnRemoveWord(object? sender, RemoveWordEventArgs e);
    }
}
