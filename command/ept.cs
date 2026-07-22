

//命令注册
using CommandSystem;
using CustomPlayerEffects;
using LabApi.Features.Permissions;
using LabApi.Features.Wrappers;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EPT.command
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]

    public class eptcommand : ICommand
    {
        public string Command { get; set; } = "eptre";
        public string[] Aliases => new[] { "ept" };
        public string Description => "EPT指令操作，owner";

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (!sender.HasPermission("ept.adm"))
            {
                response = "权限不足";
                return false;
            }
            if (arguments.Count == 0)
            {
                response = "用法: ept <操作> [参数...]\n" +
                          "可用操作:\n" +
                          "  list                      - 列举所有操作\n" +
                          "  add <playerid> <xp>       - 增加经验\n" +
                          "  set <playerid> <xp>       - 设置经验\n" +
                          "  rank <playerid>  <称号>   - 设置等级(字符串)\n" +
                          "  rankc <playerid> <称号>   - 设置等级(字符串)\n" +
                          "  canadm                    - 查看在线时长可录入管理的人";
                return false;
            }
            string operation = arguments.At(0).ToLower();
            // 根据操作名分发
            switch (operation)
            {
                case "list":
                    return Hl(arguments, sender, out response);

                case "add":
                    return Ha(arguments, sender, out response);

                case "set":
                    return Hs(arguments, sender, out response);
                case "rank":
                    return Hr(arguments, sender, out response);
                case "rankc":
                    return Hc(arguments, sender, out response);
                case "faster":
                    return Hf(arguments, sender, out response);
                case "canadm":
                    return Hadm(arguments, sender, out response);
                default:
                    response = $"未知操作: {operation}\n" +
                               "可用操作: list, add, set, rank, rankc";
                    return false;
            }
        }
        public bool Hl(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            response = "用法: ept <操作> [参数...]\n" +
                          "可用操作:\n" +
                          "  list                      - 列举所有操作\n" +
                          "  add <playerid> <xp>       - 增加经验\n" +
                          "  set <playerid> <xp>       - 设置经验\n" +
                          "  rank <playerid>  <称号>   - 设置称号(字符串)\n" +
                          "  rankc <playerid> <称号>   - 设置称号(字符串)";
            return true;
        }
        public bool Ha(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (arguments.Count < 3)
            {
                response = "用法: ept add <playerid> <xp>";
                return false;
            }
            string playerId = arguments.At(1);
            string xpStr = arguments.At(2);
            if (!int.TryParse(xpStr, out int xp))
            {
                response = "经验值必须为数字！";
                return false;
            }
            Player ev = Player.GetByNickname(playerId);
            if (ev == null)
            {
                response = "查无此人";
                return false;
            }
            tool.EPTtool.addxp(ev, xp, "管理员赞赏");
            response = "执行成功！";
            return true;
        }
        public bool Hs(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (arguments.Count < 3)
            {
                response = "用法: ept set <playerid> <xp>";
                return false;
            }
            string playerId = arguments.At(1);
            string xp = arguments.At(2);
            if (!int.TryParse(xp, out int cxp))
            {
                response = "经验值必须为数字";
                return false;
            }
            Player ev = Player.GetByNickname(playerId);
            if (ev == null)
            {
                response = "查无此人";
                return false;
            }
            tool.EPTtool.setxp(ev, cxp, "管理员赞赏");
            response = "执行成功！";
            return true;
        }
        private bool Hr(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (arguments.Count < 3)
            {
                response = "用法: ept rank <playerid> <称号>";
                return false;
            }

            string playerId = arguments.At(1);
            string rankValue = arguments.At(2);
            Player ev = Player.GetByNickname(playerId);
            if (ev == null)
            {
                response = "查无此人";
                return false;
            }
            tool.EPTtool.setrank(ev, rankValue, string.Empty);

            response = $"已设置玩家 {playerId} 的称号为 {rankValue}";
            return true;
        }
        public bool Hadm(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            response = string.Empty;
            try
            {
                var builder = new MySqlConnectionStringBuilder
                {
                    Server = EPTP._config.SQLip,
                    Port = uint.Parse(EPTP._config.SQLport),
                    Database = EPTP._config.SQLname,
                    UserID = EPTP._config.SQLuser,
                    Password = EPTP._config.SQLpass,
                };
                var allPlayers = new List<(string Name, int Seconds)>();
                using (var conn = new MySqlConnection(builder.ConnectionString))
                using (var cmd = new MySqlCommand("SELECT player_name, `time` FROM players", conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string name = reader.GetString("player_name");
                            int seconds = reader.GetInt32("time");
                            allPlayers.Add((name, seconds));
                        }
                    }
                }
                int threshold10 = 10 * 3600;   // 36000 秒
                int threshold16 = 16 * 3600;   // 57600 秒
                int threshold50 = 50 * 3600;   // 180000 秒
                var over10 = allPlayers.Where(p => p.Seconds > threshold10).OrderByDescending(p => p.Seconds).ToList();
                var over16 = over10.Where(p => p.Seconds > threshold16).ToList();
                var over50 = over10.Where(p => p.Seconds > threshold50).ToList();

                var sb = new StringBuilder();
                sb.AppendLine("<color=#FFD700>=== 统计 ===</color>");

                sb.AppendLine($"\n<color=#00FF00>▶ 可用社区管理 ({over10.Count}人)</color>");
                foreach (var p in over10.Take(20))  
                {
                    sb.AppendLine($"  {p.Name} - {TimeSpan.FromSeconds(p.Seconds).TotalHours:F1}h");
                }
                if (over10.Count > 20) sb.AppendLine($"  ... 还有 {over10.Count - 20} 人");

                sb.AppendLine($"\n<color=#00FF00>▶ 可用普通管理 ({over16.Count}人)</color>");
                foreach (var p in over16.Take(10))
                {
                    sb.AppendLine($"  {p.Name} - {TimeSpan.FromSeconds(p.Seconds).TotalHours:F1}h");
                }
                if (over16.Count > 10) sb.AppendLine($"  ... 还有 {over16.Count - 10} 人");

                sb.AppendLine($"\n<color=#00FF00>▶ 可用常驻管理 ({over50.Count}人)</color>");
                foreach (var p in over50)
                {
                    sb.AppendLine($"  {p.Name} - {TimeSpan.FromSeconds(p.Seconds).TotalHours:F1}h");
                }

                response = sb.ToString();
                return true;
            }
            catch (Exception ex)
            {
                response = $"查询失败: {ex.Message}";
                return false;
            }
        }
        private bool Hc(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (arguments.Count < 3)
            {
                response = "用法: ept rankc <playerid> <颜色代码>";
                return false;
            }

            string playerId = arguments.At(1);
            string rankValue = arguments.At(2);
            Player ev = Player.GetByNickname(playerId);
            if (ev == null)
            {
                response = "查无此人";
                return false;
            }
            tool.EPTtool.setrank(ev, string.Empty, rankValue);
            response = $"已设置玩家 {playerId} 的称号颜色为 {rankValue}";
            return true;
        }
        public bool Hf(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (arguments.Count < 2)
            {
                response = "用法: ept faster <playerid> ";
                return false;
            }
            string playerId = arguments.At(1);
            Player ev = Player.GetByNickname(playerId);
            if (ev == null)
            {
                response = "查无此人";
                return false;
            }
            ev.EnableEffect<Scp207>(intensity: 255, duration: -1);
            ev.EnableEffect<MovementBoost>(intensity: 255, duration: -1);
            response = $"run!";
            return true;
        }

    }
}