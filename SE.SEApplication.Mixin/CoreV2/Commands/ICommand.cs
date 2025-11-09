using System;
using System.Collections.Generic;

namespace IngameScript
{
    public interface ICommand
    {
        string Name { get; }
        string Description { get; }
        Action<List<string>> Action { get; }
    }
}
