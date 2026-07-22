//数据，这里写完上面就容易调用了
using InventorySystem.Items.Coin;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
/**
 * 亲爱的维护者：
 * 
 * 如果你尝试了对这段程序进行'优化'
 * 下面这个计数器的个数用来对后来人进行警告
 * 
 * 浪费在这里的总时间 = 5h
 */
namespace EPT.sql
{
    public class Eptplayer
    {
        public string playerid { get; set; }
        public string playername { get; set; }
        public string title { get; set; }
        public string titleC { get; set; }
        public long exp { get; set; }
        public int level { get; set; }
        public int coin { get; set; }
        public int time { get; set; } 

        private static readonly Dictionary<string, Eptplayer> _cache = new();

        public Eptplayer() { }
        public Eptplayer(string cid, string cname, string ctitle, string ctitleC,
                         long cexp, int clevel, int ccoin, int ctime)
        {
            playerid = cid;
            playername = cname;
            title = ctitle;
            titleC = ctitleC;
            exp = cexp;
            level = clevel;
            coin = ccoin;
            time = ctime;
        }

        private static string ParseSteamId(string userId)
        {
            if (string.IsNullOrEmpty(userId)) return userId;
            int atIndex = userId.IndexOf('@');
            return atIndex > 0 ? userId.Substring(0, atIndex) : userId;
        }

        // 读
        public static Eptplayer GetPlayer(string playerId)
        {
            if (_cache.TryGetValue(ParseSteamId(playerId), out var cached))
                return cached;

            var builder = new MySqlConnectionStringBuilder
            {
                Server = EPTP._config.SQLip,
                Port = uint.Parse(EPTP._config.SQLport),
                Database = EPTP._config.SQLname,
                UserID = EPTP._config.SQLuser,
                Password = EPTP._config.SQLpass,
            };
            string query = "SELECT player_name, title, title_color, experience, level, coin, `time` FROM players WHERE player_id = @pid";
            using (var connection = new MySqlConnection(builder.ConnectionString))
            using (var cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@pid", ParseSteamId(playerId));
                connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        var pl = new Eptplayer(
                            ParseSteamId(playerId),
                            reader.GetString("player_name"),
                            reader.GetString("title"),
                            reader.GetString("title_color"),
                            reader.GetInt64("experience"),
                            reader.GetInt32("level"),
                            reader.GetInt32("coin"),
                            reader.GetInt32("time")    
                        );
                        _cache[ParseSteamId(playerId)] = pl;
                        return pl;
                    }
                    else
                    {
                        return null;
                    }
                }
            }
        }

        // 写
        public static bool WrtPlayer(Eptplayer player)
        {
            if (player == null) return false;
            try
            {
                string query = @"
            INSERT INTO players (player_id, player_name, title, title_color, experience, level, coin, `time`)
            VALUES (@pid, @pname, @title, @color, @exp, @lvl, @coin, @time)
            ON DUPLICATE KEY UPDATE
                player_name = VALUES(player_name),
                title = VALUES(title),
                title_color = VALUES(title_color),
                experience = VALUES(experience),
                level = VALUES(level),
                coin = VALUES(coin),
                `time` = VALUES(`time`)";

                var builder = new MySqlConnectionStringBuilder
                {
                    Server = EPTP._config.SQLip,
                    Port = uint.Parse(EPTP._config.SQLport),
                    Database = EPTP._config.SQLname,
                    UserID = EPTP._config.SQLuser,
                    Password = EPTP._config.SQLpass,
                };
                using var connection = new MySqlConnection(builder.ConnectionString);
                using var cmd = new MySqlCommand(query, connection);

                string parsedId = ParseSteamId(player.playerid);
                cmd.Parameters.AddWithValue("@pid", parsedId);
                cmd.Parameters.AddWithValue("@pname", player.playername);
                cmd.Parameters.AddWithValue("@title", player.title);
                cmd.Parameters.AddWithValue("@color", player.titleC);
                cmd.Parameters.AddWithValue("@exp", player.exp);
                cmd.Parameters.AddWithValue("@lvl", player.level);
                cmd.Parameters.AddWithValue("@coin", player.coin);
                cmd.Parameters.AddWithValue("@time", player.time);   

                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                    _cache[parsedId] = player;

                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                LabApi.Features.Console.Logger.Error($"写入玩家 {player.playerid} 失败: {ex.Message}");
                return false;
            }
        }
        //重载
        public static bool WrtPlayer(string cid, string cname, string ctitle, string ctitleC,
                                     long cexp, int clevel, int coin, int time)
        {
            var player = new Eptplayer(ParseSteamId(cid), cname, ctitle, ctitleC, cexp, clevel, coin, time);
            return WrtPlayer(player);
        }

        // 获取coin
        public static int GetCoin(string playerId)
        {
            var player = GetPlayer(playerId);
            return player?.coin ?? 0;
        }

        // 获取time
        public static int GetTime(string playerId)
        {
            var player = GetPlayer(playerId);
            return player?.time ?? 0;
        }

        public static void ClearCache() => _cache.Clear();
    }
}