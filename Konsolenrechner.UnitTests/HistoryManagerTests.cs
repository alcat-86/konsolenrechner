using Xunit;
using Konsolenrechner2;
using System;
using System.IO;

namespace Konsolenrechner.UnitTests
{
    public class HistoryManagerTests : IDisposable
    {
        private readonly HistoryManager historyManager;
        private readonly string appDataDir;

        public HistoryManagerTests()
        {
            historyManager = new HistoryManager();
            // Note: HistoryManager uses %APPDATA% path. We won't modify that here; tests focus on API behavior.
            appDataDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        }

        [Fact]
        public void AddAndGetLastEntry_Works()
        {
            string entry = $"TEST {Guid.NewGuid()}";
            historyManager.Add(entry);

            var last = historyManager.GetLetzterEintrag();
            Assert.Equal(entry, last);
        }

        [Fact]
        public void Loeschen_InMemory_Works()
        {
            historyManager.Add("a + b = c");
            historyManager.Loeschen(inMemory: true, inFile: false);
            Assert.True(historyManager.IstLeer());
        }

        public void Dispose()
        {
            // Best effort cleanup: attempt to remove history file if exists
            try
            {
                var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Konsolenrechner2");
                var file = Path.Combine(dir, "history.txt");
                if (File.Exists(file)) File.Delete(file);
            }
            catch { /* ignore cleanup errors */ }
        }
    }
}
