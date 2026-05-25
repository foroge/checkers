using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Json;
using CheckersGame.Models.Enums;

namespace CheckersGame.Persistence
{
    public class GameStatistics
    {
        public DateTime PlayedAt { get; set; } = DateTime.Now;
        public GameMode Mode { get; set; }
        public string WhitePlayerName { get; set; }
        public string BlackPlayerName { get; set; }
        public GameStatus FinalStatus { get; set; }
        public PlayerColor? Winner { get; set; }
        public WinReason WinReason { get; set; }
        public int TotalMoves { get; set; }
    }

    public class StatisticsService
    {
        private static readonly string Path_ = System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "CheckersGame", "stats.json");

        public void Save(GameStatistics s)
        {
            var all = LoadAll(); all.Add(s);
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path_));
            var ser = new DataContractJsonSerializer(typeof(List<GameStatistics>));
            using var f = File.Create(Path_);
            ser.WriteObject(f, all);
        }

        public List<GameStatistics> LoadAll()
        {
            if (!File.Exists(Path_)) return new List<GameStatistics>();
            try
            {
                var ser = new DataContractJsonSerializer(typeof(List<GameStatistics>));
                using var f = File.OpenRead(Path_);
                return (List<GameStatistics>)ser.ReadObject(f);
            }
            catch { return new List<GameStatistics>(); }
        }
    }
}
