using System;
using System.Collections.Generic;

namespace IngameScript
{
    public interface IServiceProvider
    {
        T GetService<T>() where T : class;
    }
}