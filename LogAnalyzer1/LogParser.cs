using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using LogAnalyzer.Models;

namespace LogAnalyzer.Services
{
    public class LogParser
    {
        public List<LogEntry> Parse(string content, string fileName = "")
        {
            var logs = new List<LogEntry>();
            int id = 1;

            // Основной формат
            var regex1 = new Regex(@"(\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2})\s*\[?(\w+)\]?\s*(.+)", RegexOptions.Multiline);
            foreach (Match m in regex1.Matches(content))
            {
                if (DateTime.TryParse(m.Groups[1].Value, out DateTime dt))
                {
                    logs.Add(new LogEntry
                    {
                        Id = id++,
                        Timestamp = dt,
                        Level = m.Groups[2].Value.ToUpper(),
                        Message = m.Groups[3].Value.Trim(),
                        Source = fileName
                    });
                }
            }

            // Альтернативный формат
            if (logs.Count == 0)
            {
                var regex2 = new Regex(@"(\d{4}-\d{2}-\d{2}[ T]\d{2}:\d{2}:\d{2}).*?(ERROR|WARNING|INFO)[:\s-]*(.+)", RegexOptions.IgnoreCase);
                foreach (Match m in regex2.Matches(content))
                {
                    if (DateTime.TryParse(m.Groups[1].Value.Replace("T", " "), out DateTime dt))
                    {
                        logs.Add(new LogEntry
                        {
                            Id = id++,
                            Timestamp = dt,
                            Level = m.Groups[2].Value.ToUpper(),
                            Message = m.Groups[3].Value.Trim(),
                            Source = fileName
                        });
                    }
                }
            }

            return logs;
        }
    }
}