using LabApi.Events.Handlers;
using LabApi.Loader;
using LabApi.Loader.Features.Plugins;
using MySql.Data.MySqlClient;
using System;
/*
                  _ooOoo_
                 o8888888o
                 88" . "88
                 (| -_- |)
                 O\ = /O
              ____/`---'\____
            .' \\| |// `
           / \\||| : |||// \
          / _||||| -:- |||||- \
          | | \\\ - /// | |
          | \_| ''\---/'' | |
          \ .-\__ `-` ___/-. /
        ___`. .' /--.--\ `. . __
     ."" '< `.___\_<|>_/___.' >'""
    | | : `- \`.;`\ _ /`;.`/ - ` : | |
    \ \ `-. \_ __\ /__ _/ .-` / /
======`-.____`-.___\_____/___.-`____.-'======
                  `=---='
^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
           佛祖保佑 永无BUG
*/
namespace EPT
{
    public class EPTP : Plugin
    {
        //配置项
            public override string Name => "EPT MYSQL经验";
            public override string Description => "电AT";
            public override string Author => "电AT";
            public override Version RequiredApiVersion => new System.Version(1, 0, 0);
            public static TConfig _config = null;
        public override void LoadConfigs()
        {
            base.LoadConfigs();
            _config = this.LoadConfig<TConfig>("EPT.yml");
        }
        public override void Enable()
        {
            {
                //配置加载
                LoadConfigs();
                //链接数据库
                try
                {
                    var sqlt = new MySqlConnectionStringBuilder
                    {
                        Server = _config.SQLip,
                        Port = uint.Parse(_config.SQLport),
                        Database = _config.SQLname,
                        UserID = _config.SQLuser,
                        Password = _config.SQLpass,
                    };
                    string connStr = sqlt.ConnectionString;
                    using (var connection = new MySqlConnection(connStr))
                    {
                        connection.Open();
                        LabApi.Features.Console.Logger.Info($" 数据库连接成功！主机: {_config.SQLip}:{_config.SQLport}");
                    }
                }
                catch
                {
                    LabApi.Features.Console.Logger.Error("未连接到数据库!!!");
                }
            }
            //注册
            {
                PlayerEvents.Joined += EPT.joined;
                PlayerEvents.Death += EPT.killed;
                PlayerEvents.Escaped += EPT.espace;
                PlayerEvents.Left += EPT.leaf;
            }
            LabApi.Features.Console.Logger.Info("EPT 启动成功");
        }
        public override void Disable()
        {
            sql.Eptplayer.ClearCache();
            PlayerEvents.Joined -= EPT.joined;
            PlayerEvents.Death -= EPT.killed;
            PlayerEvents.Escaped -= EPT.espace;
            PlayerEvents.Left -= EPT.leaf;
            LabApi.Features.Console.Logger.Info("EPT 注销成功");
        }
    }
}