using EPT.sql;
using HintServiceMeow.Core.Enum;
using HintServiceMeow.Core.Models.Hints;
using HintServiceMeow.Core.Utilities;
using LabApi.Features.Wrappers;
using PlayerRoles;
using System;
using System.Collections.Generic;

namespace EPT.tool
{
    class EPTtool
    {
        //共用
        public static Dictionary<Player, Hint> Tlist = new();
        //工具函数
        //段位映射
        public static string Levelname(int i)
        {
            if (i > 100) return "元老级";
            if (i > 50) return "老资历";
            if (i > 30) return "老手";
            if (i > 20) return "入门";
            if (i > 10) return "初出茅庐";
            return "萌新";
        }
        //判断阵营(SCP)
        public static readonly HashSet<RoleTypeId> ScpRoles = new()
        {
            RoleTypeId.Scp049,
            RoleTypeId.Scp079,
            RoleTypeId.Scp096,
            RoleTypeId.Scp106,
            RoleTypeId.Scp173,
            RoleTypeId.Scp3114,
            RoleTypeId.Scp939
        };
        public static bool IsScp(RoleTypeId role) => ScpRoles.Contains(role);
        //等级经验外包
        public static int needxp(int i)
        {
            if (i > 90) return EPTP._config.nexp;
            if (i > 60) return EPTP._config.xnexp;
            if (i > 30) return EPTP._config.tsexp;
            return EPTP._config.otexp;
        }
        //等级/经验映射表
        public static int lx(int i)
        {
            if (i <= 0) return 0;

            if (i > 90)
                return (i - 90) * needxp(91) + 30 * EPTP._config.otexp + 30 * EPTP._config.tsexp + 30 * EPTP._config.xnexp;
            if (i > 60)
                return (i - 60) * needxp(61) + 30 * EPTP._config.otexp + 30 * EPTP._config.tsexp;
            if (i > 30)
                return (i - 30) * needxp(31) + 30 * EPTP._config.otexp;
            return i * needxp(i);
        }
        //逆向映射（等级/经验）
        public static int xl(long exp)
        {
            int low = 1, high = 200;
            while (low < high)
            {
                int mid = (low + high) / 2;
                if (lx(mid) >= exp)
                    high = mid;
                else
                    low = mid + 1;
            }
            return low;
        }
        //个人信息T显
        public static void tshow(Player ev)
        {
            var dis = PlayerDisplay.Get(ev);
            if (Tlist.TryGetValue(ev, out var oldHint))
            {
                PlayerDisplay.Get(ev)?.RemoveHint(oldHint);
                Tlist.Remove(ev);
            }
            var infoHint = new Hint
            {
                YCoordinate = 1050,
                Alignment = HintAlignment.Center,
                FontSize = 18,
                AutoText = e =>
                {
                    try
                    {
                        e.NextUpdateDelay = TimeSpan.FromSeconds(2);
                        var playerData = sql.Eptplayer.GetPlayer(ev.UserId);
                        if (playerData == null) return "";
                        int currentLevelExp = lx(playerData.level);
                        int nextLevelExp = lx(playerData.level + 1);
                        int levelProgress = (int)(playerData.exp - currentLevelExp);
                        int levelNeed = nextLevelExp - currentLevelExp;
                        playerData.time += 2;
                        sql.Eptplayer.WrtPlayer(playerData);
                        TimeSpan onlineTime = TimeSpan.FromSeconds(playerData.time);
                        string timeStr = $"{(int)onlineTime.TotalHours}:{onlineTime.Minutes:D2}:{onlineTime.Seconds:D2}";
                        return $"<b>|<color=#FFD700>个人信息</color>|</b>" +
                               $"<color=#FFD700>名称：</color>{playerData.playername}<b>|</b>" +
                               $"<color={lc(playerData.level)}>等级：LV.{playerData.level} {Levelname(playerData.level)}</color><b>|</b>" +
                               $"<color=#FF4444>称号：</color>{(string.IsNullOrEmpty(playerData.title) ? "无" : playerData.title)}<b>|</b>" +
                               $"<color=#00FFFF>经验：</color>{playerData.exp}<b>|</b>" +
                               $"<color=#CC44FF>升级进度：</color>{levelProgress}/{levelNeed}<b>|</b>" +
                               $"<color=#FFBF00>在线时长：</color>{timeStr}<b>|</b>" +
                               $"<color=#FF88CC>TPS：</color>{Server.Tps}/{Server.MaxTps}<b>|</b>";

                    }
                    catch (Exception ex)
                    {
                        LabApi.Features.Console.Logger.Error($"tshow 更新失败: {ex.Message}");
                        return "ERROR";
                    }
                }

            };
            Tlist[ev] = infoHint;
            dis.AddHint(infoHint);
        }

        //段位颜色映射
        public static string lc(int i)
        {
            if (i > 100) return "#FFD700";
            if (i > 50) return "#88FF88";
            if (i > 30) return "#4488FF";
            if (i > 20) return "#CC44FF";
            if (i > 10) return "#FF88CC";
            return "#CCCCCC";
        }
        //增加经验
        public static void addxp(Player ev, int xp, string reson)
        {
            //增加
            if (ev == null) return;
            var aD = Eptplayer.GetPlayer(ev.UserId);
            aD.exp += xp;
            var display = PlayerDisplay.Get(ev);
            var hint = new Hint
            {
                Text = $"<color=#FF4444>你{reson},获得了{xp}经验!</color>",
                YCoordinate = 700,
                FontSize = 35,
                Alignment = HintAlignment.Left,
            };
            //升级
            {
                int count = 0;
                while (aD.exp >= tool.EPTtool.lx(aD.level + 1))
                {
                    aD.level++;
                    count++;
                    var up = new Hint
                    {
                        Text = $"<color=#FFD700>你升到{aD.level}级了!</color>",
                        YCoordinate = 700 + (count * 50),
                        FontSize = 40,
                        Alignment = HintAlignment.Left,
                    };
                    ev.DisplayName = $"[LV.{aD.level} {tool.EPTtool.Levelname(aD.level)}] {ev.Nickname}";
                    display.ShowHint(up, 2.5f);
                }
            }
            display.ShowHint(hint, 2.5f);
            sql.Eptplayer.WrtPlayer(aD);
        }
        //设置经验
        public static void setxp(Player ev, int xp, string reson)
        {
            if (ev == null) return;
            var aD = Eptplayer.GetPlayer(ev.UserId);
            long old = aD.exp;
            aD.exp = xp;
            var display = PlayerDisplay.Get(ev);
            //设置等级
            {
                aD.level = xl(aD.exp);
            }

            var hint = new Hint
            {
                Text = $"<color=#FF4444>你{reson},变为了{xp}经验,</color><color={lc(aD.level)}>{aD.level}级!</color>",
                YCoordinate = 700,
                FontSize = 35,
                Alignment = HintAlignment.Left,
            };
            display.ShowHint(hint, 2.5f);
            sql.Eptplayer.WrtPlayer(aD);
        }
        //设置称号
        public static void setrank(Player ev, string rank, string color)
        {
            if (ev == null) return;
            var aD = Eptplayer.GetPlayer(ev.UserId);
            if (color == string.Empty)
                color = "#FFFFFF";
            if (!(rank == string.Empty))
                aD.title = rank;
            if (rank == "rem")
                aD.title = string.Empty;
            aD.titleC = color;
            var hint = new Hint
            {
                Text = $"<color={color}>你获得了{(string.IsNullOrEmpty(rank) ? "无" : rank)}称号！</color>",
                YCoordinate = 700,
                FontSize = 35,
                Alignment = HintAlignment.Left,
            };
            var display = PlayerDisplay.Get(ev);
            display.ShowHint(hint, 2.5f);
            ev.ReferenceHub.serverRoles.SetText(aD.title);
            ev.ReferenceHub.serverRoles.SetColor(aD.titleC);
            sql.Eptplayer.WrtPlayer(aD);
        }
    }
}