using System;
using System.Collections.Generic;
using movecard.Application.Ports;

namespace MoveCard.Tests.Fakes
{
    internal sealed class ListLog : ILog
    {
        public List<string> Entries { get; } = new List<string>();

        public void Info(string message)
        {
            Entries.Add("INFO:" + message);
        }

        public void Warn(string message, Exception exception = null)
        {
            Entries.Add("WARN:" + message);
        }

        public void Error(string message, Exception exception = null)
        {
            Entries.Add("ERROR:" + message);
        }
    }
}
