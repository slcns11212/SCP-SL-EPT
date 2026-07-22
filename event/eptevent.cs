using EPT.tool;
using HintServiceMeow.Core.Utilities;
using LabApi.Events.Arguments.PlayerEvents;

//事件
namespace EPT
{
    public class EPT
    {
        public static void joined(PlayerJoinedEventArgs ev)
        {
            //加入事件,任务:注册玩家(√)
            var evs = sql.Eptplayer.GetPlayer(ev.Player.UserId);
            if (evs == null)
            {
                sql.Eptplayer.WrtPlayer(ev.Player.UserId, ev.Player.Nickname, string.Empty, string.Empty, 1, 1, 1,0);
                evs = sql.Eptplayer.GetPlayer(ev.Player.UserId);
            }
            ev.Player.DisplayName = $"[LV.{evs.level} {tool.EPTtool.Levelname(evs.level)}] {ev.Player.Nickname}";
            ev.Player.ReferenceHub.serverRoles.SetText(evs.title);
            ev.Player.ReferenceHub.serverRoles.SetColor(evs.titleC);
            tool.EPTtool.tshow(ev.Player);
        }
        public static void killed(PlayerDeathEventArgs ev)
        {
            //死亡事件，任务：给玩家增加经验(√)和升级（√）
            if (ev.Player == null) return;
            if (ev.Attacker != null)
            {
                int add = EPTP._config.killexp;
                if (tool.EPTtool.IsScp(ev.OldRole))
                {
                    add = EPTP._config.killscpexp;
                }
                if (add != 0)
                    tool.EPTtool.addxp(ev.Attacker, add, $"击败了{ev.Player.Nickname}");
            }
        }
        public static void espace(PlayerEscapedEventArgs ev)
        {
            //逃脱事件，任务：加分（√）
            if (ev != null)
            {
                if (EPTP._config.espacae < 1) return;
                tool.EPTtool.addxp(ev.Player, EPTP._config.espacae, $"逃离了设施");
            }
        }

        public static void leaf(PlayerLeftEventArgs ev)
        {
            //注销面板

            if (EPTtool.Tlist.TryGetValue(ev.Player, out var hint))
            {
                PlayerDisplay.Get(ev.Player)?.RemoveHint(hint);
                EPTtool.Tlist.Remove(ev.Player);
            }
        }
    }
}

