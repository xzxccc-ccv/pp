using System;
using System.Collections.Generic;
using System.Linq;
using LogAnalyzer.Models;

namespace LogAnalyzer.Services
{
    public class LogAnalyzerService
    {
        private readonly List<LogEntry> _logs = new List<LogEntry>();
        private readonly Dictionary<string, int> _levelStats = new Dictionary<string, int>();

        public void AddLogs(List<LogEntry> newLogs)
        {
            _logs.AddRange(newLogs);
            RefreshStats();
        }

        private void RefreshStats()
        {
            _levelStats.Clear();
            foreach (var log in _logs)
            {
                string level = string.IsNullOrEmpty(log.Level) ? "UNKNOWN" : log.Level;
                if (_levelStats.ContainsKey(level))
                    _levelStats[level]++;
                else
                    _levelStats[level] = 1;
            }
        }

        public List<LogEntry> GetAll() => new List<LogEntry>(_logs);

        public Dictionary<string, int> GetLevelStats() => new Dictionary<string, int>(_levelStats);

        public double GetAvgPerHour()
        {
            if (_logs.Count < 2) return 0;

            DateTime min = _logs.Min(l => l.Timestamp);
            DateTime max = _logs.Max(l => l.Timestamp);
            double hours = (max - min).TotalHours;

            return hours > 0 ? Math.Round(_logs.Count / hours, 2) : 0;
        }

        public List<Tuple<string, int>> GetGrouped(string interval)
        {
            var grouped = _logs.GroupBy(l =>
            {
                if (interval == "Hour")
                    return l.Timestamp.ToString("yyyy-MM-dd HH:00");
                else
                    return l.Timestamp.ToString("yyyy-MM-dd");
            });

            var result = new List<Tuple<string, int>>();
            foreach (var g in grouped.OrderBy(g => g.Key))
            {
                result.Add(Tuple.Create(g.Key, g.Count()));
            }
            return result;
        }

        public void Clear()
        {
            _logs.Clear();
            _levelStats.Clear();
        }
    }
}